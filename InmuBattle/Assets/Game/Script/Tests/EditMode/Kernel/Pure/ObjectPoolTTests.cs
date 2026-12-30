#nullable enable
using System;
using System.Collections.Generic;
using FluentAssertions;
using Game.Kernel;
using NSubstitute;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    [TestFixture]
    public class ObjectPoolTests
    {
        // -------------------------------------------------------
        // ヘルパー型
        // -------------------------------------------------------

        /// <summary>プール管理対象の参照型スタブ。</summary>
        private sealed class Item
        {
            public bool IsActive { get; set; }
            public bool IsDestroyed { get; set; }
        }

        /// <summary>Dispose 呼び出しを記録する IDisposable な Item。</summary>
        private sealed class DisposableItem : IDisposable
        {
            public bool Disposed { get; private set; }
            public void Dispose() => Disposed = true;
        }

        /// <summary>指定回数成功したあとに例外を投げるファクトリ。</summary>
        private static Func<Item> FailingFactoryAfter(int successCount)
        {
            var count = 0;
            return () =>
            {
                if (count++ >= successCount)
                    throw new InvalidOperationException("factory error");
                return new Item();
            };
        }

        // -------------------------------------------------------
        // ファクトリ / ロガー
        // -------------------------------------------------------

        private ILogger _logger = default!;
        private int     _factoryCallCount;

        private Item DefaultFactory()
        {
            _factoryCallCount++;
            return new Item();
        }

        [SetUp]
        public void SetUp()
        {
            _logger           = Substitute.For<ILogger>();
            _factoryCallCount = 0;
        }

        private ObjectPool<Item> MakePool(
            Action<Item>? onGet     = null,
            Action<Item>? onReturn  = null,
            Action<Item>? onDestroy = null,
            int capacity            = 4)
            => new ObjectPool<Item>(DefaultFactory, onGet, onReturn, onDestroy, capacity, _logger);

        // ================================================================
        // コンストラクタ
        // ================================================================

        [Test]
        public void Constructor_factoryがnullでArgumentNullException()
        {
            Action act = () => new ObjectPool<Item>(null!);
            act.Should().Throw<ArgumentNullException>().WithParameterName("factory");
        }

        [Test]
        public void Constructor_initialCapacityが負でArgumentException()
        {
            Action act = () => new ObjectPool<Item>(() => new Item(), initialCapacity: -1);
            act.Should().Throw<ArgumentException>().WithParameterName("initialCapacity");
        }

        [Test]
        public void Constructor_initialCapacity_0は許容される()
        {
            Action act = () => new ObjectPool<Item>(() => new Item(), initialCapacity: 0);
            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_初期状態_全カウントが0()
        {
            using var pool = MakePool();
            pool.AvailableCount.Should().Be(0);
            pool.ActiveCount.Should().Be(0);
            pool.TotalCount.Should().Be(0);
        }

        // ================================================================
        // Preload
        // ================================================================

        [Test]
        public void Preload_指定数だけAvailableCountが増える()
        {
            using var pool = MakePool();
            pool.Preload(5);
            pool.AvailableCount.Should().Be(5);
            pool.ActiveCount.Should().Be(0);
            pool.TotalCount.Should().Be(5);
        }

        [Test]
        public void Preload_0は許容される()
        {
            using var pool = MakePool();
            pool.Preload(0);
            pool.AvailableCount.Should().Be(0);
        }

        [Test]
        public void Preload_負の値でArgumentException()
        {
            using var pool = MakePool();
            Action act = () => pool.Preload(-1);
            act.Should().Throw<ArgumentException>().WithParameterName("count");
        }

        [Test]
        public void Preload_複数回呼ぶと累積される()
        {
            using var pool = MakePool();
            pool.Preload(3);
            pool.Preload(2);
            pool.AvailableCount.Should().Be(5);
        }

        [Test]
        public void Preload_factoryが途中で例外を投げると生成済みオブジェクトをDisposeしてリスロー()
        {
            var disposedItems = new List<DisposableItem>();
            var callCount     = 0;

            var pool = new ObjectPool<DisposableItem>(
                factory: () =>
                {
                    if (callCount++ >= 2)
                        throw new InvalidOperationException("factory error");
                    var item = new DisposableItem();
                    disposedItems.Add(item);
                    return item;
                },
                logger: _logger);

            Action act = () => pool.Preload(5);
            act.Should().Throw<InvalidOperationException>();

            // 生成済みの 2 件は Dispose されている
            disposedItems.Should().HaveCount(2);
            disposedItems.Should().AllSatisfy(d => d.Disposed.Should().BeTrue());

            // プールには追加されていない
            pool.AvailableCount.Should().Be(0);
        }

        [Test]
        public void Preload_factoryがnullを返すとInvalidOperationException()
        {
            var pool = new ObjectPool<Item>(factory: () => null!, logger: _logger);
            Action act = () => pool.Preload(1);
            act.Should().Throw<InvalidOperationException>();
        }

        [Test]
        public void Preload_Dispose済みのプールでObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.Preload(1);
            act.Should().Throw<ObjectDisposedException>();
        }

        // ================================================================
        // Get
        // ================================================================

        [Test]
        public void Get_Availableがあれば再利用する()
        {
            using var pool = MakePool();
            pool.Preload(2);

            var beforeFactoryCallCount = _factoryCallCount;

            var obj = pool.Get();

            obj.Should().NotBeNull();
            pool.AvailableCount.Should().Be(1);
            pool.ActiveCount.Should().Be(1);
            _factoryCallCount.Should().Be(beforeFactoryCallCount);
        }

        [Test]
        public void Get_Availableが空のときfactoryで新規生成する()
        {
            using var pool = MakePool();

            var obj = pool.Get();

            obj.Should().NotBeNull();
            pool.AvailableCount.Should().Be(0);
            pool.ActiveCount.Should().Be(1);
            _factoryCallCount.Should().Be(1);
        }

        [Test]
        public void Get_onGetが呼ばれる()
        {
            var called = false;
            using var pool = MakePool(onGet: _ => called = true);

            pool.Get();

            called.Should().BeTrue();
        }

        [Test]
        public void Get_onGetの引数が取得したオブジェクトと同一()
        {
            Item? received = null;
            using var pool = MakePool(onGet: obj => received = obj);

            var got = pool.Get();

            received.Should().BeSameAs(got);
        }

        [Test]
        public void Get_onGetが例外を投げるとAvailableにロールバックされる()
        {
            using var pool = MakePool(onGet: _ => throw new InvalidOperationException("onGet error"));
            pool.Preload(1);

            Action act = () => pool.Get();
            act.Should().Throw<InvalidOperationException>();

            // ロールバックで Available に戻っている
            pool.AvailableCount.Should().Be(1);
            pool.ActiveCount.Should().Be(0);
        }

        [Test]
        public void Get_factoryがnullを返すとInvalidOperationException()
        {
            var pool = new ObjectPool<Item>(factory: () => null!, logger: _logger);
            Action act = () => pool.Get();
            act.Should().Throw<InvalidOperationException>();
        }

        [Test]
        public void Get_factoryが例外を投げるとLogErrorが呼ばれてリスロー()
        {
            var pool = new ObjectPool<Item>(
                factory: () => throw new InvalidOperationException("factory error"),
                logger: _logger);

            Action act = () => pool.Get();
            act.Should().Throw<InvalidOperationException>();

            _logger.Received(1).LogError(Arg.Any<string>());
        }

        [Test]
        public void Get_Dispose済みのプールでObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.Get();
            act.Should().Throw<ObjectDisposedException>();
        }

        [Test]
        public void Get_複数回GetするとActiveCountが増える()
        {
            using var pool = MakePool();

            pool.Get();
            pool.Get();
            pool.Get();

            pool.ActiveCount.Should().Be(3);
            pool.TotalCount.Should().Be(3);
        }

        // ================================================================
        // Return
        // ================================================================

        [Test]
        public void Return_nullでArgumentNullException()
        {
            using var pool = MakePool();
            Action act = () => pool.Return(null!);
            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Return_プールから取得していないオブジェクトはInvalidOperationException()
        {
            using var pool = MakePool();
            var foreign = new Item();
            Action act = () => pool.Return(foreign);
            act.Should().Throw<InvalidOperationException>();
        }

        [Test]
        public void Return_正常に戻るとActiveがDecreaseしAvailableがIncrease()
        {
            using var pool = MakePool();
            var obj = pool.Get();

            pool.Return(obj);

            pool.ActiveCount.Should().Be(0);
            pool.AvailableCount.Should().Be(1);
        }

        [Test]
        public void Return_onReturnが呼ばれる()
        {
            var called = false;
            using var pool = MakePool(onReturn: _ => called = true);

            var obj = pool.Get();
            pool.Return(obj);

            called.Should().BeTrue();
        }

        [Test]
        public void Return_onReturnの引数が戻したオブジェクトと同一()
        {
            Item? received = null;
            using var pool = MakePool(onReturn: obj => received = obj);

            var got = pool.Get();
            pool.Return(got);

            received.Should().BeSameAs(got);
        }

        [Test]
        public void Return_onReturnが例外を投げるとAvailableに追加されない()
        {
            // 壊れたオブジェクトの再利用防止：onReturn 例外時は Available に追加しない
            using var pool = MakePool(onReturn: _ => throw new InvalidOperationException("onReturn error"));

            var obj = pool.Get();
            Action act = () => pool.Return(obj);
            act.Should().Throw<InvalidOperationException>();

            pool.ActiveCount.Should().Be(0);
            pool.AvailableCount.Should().Be(0); // Available に追加されていない
            pool.TotalCount.Should().Be(0);     // TotalCount が 1 減少
        }

        [Test]
        public void Return_戻したオブジェクトを再Getすると同一インスタンス()
        {
            using var pool = MakePool();
            var obj = pool.Get();
            pool.Return(obj);

            var reused = pool.Get();

            reused.Should().BeSameAs(obj);
        }

        [Test]
        public void Return_Dispose済みのプールでObjectDisposedException()
        {
            var pool = MakePool();
            var obj  = pool.Get();
            pool.Dispose();
            Action act = () => pool.Return(obj);
            act.Should().Throw<ObjectDisposedException>();
        }

        // ================================================================
        // ReturnAll
        // ================================================================

        [Test]
        public void ReturnAll_Activeが0のとき何もしない()
        {
            using var pool = MakePool();
            pool.Preload(3);

            pool.ReturnAll(); // 例外なし

            pool.AvailableCount.Should().Be(3);
            pool.ActiveCount.Should().Be(0);
        }

        [Test]
        public void ReturnAll_全ActiveがAvailableに戻る()
        {
            using var pool = MakePool();
            pool.Get();
            pool.Get();
            pool.Get();

            pool.ReturnAll();

            pool.ActiveCount.Should().Be(0);
            pool.AvailableCount.Should().Be(3);
        }

        [Test]
        public void ReturnAll_onReturnが例外を投げてもLogWarningが呼ばれて続行()
        {
            var returnCount = 0;
            using var pool  = MakePool(onReturn: _ =>
            {
                returnCount++;
                throw new InvalidOperationException("onReturn error");
            });

            pool.Get();
            pool.Get();

            pool.ReturnAll();

            _logger.Received(2).LogError(Arg.Any<string>());
            _logger.Received(1).LogWarning(Arg.Any<string>());
        }

        [Test]
        public void ReturnAll_Dispose済みのプールでObjectDisposedException()
        {
            var pool = MakePool();
            pool.Get();
            pool.Dispose();
            Action act = () => pool.ReturnAll();
            act.Should().Throw<ObjectDisposedException>();
        }

        // ================================================================
        // Clear
        // ================================================================

        [Test]
        public void Clear_Available_ActiveともにonDestroyが呼ばれる()
        {
            var destroyed = new List<Item>();
            using var pool = MakePool(onDestroy: obj => destroyed.Add(obj));

            pool.Preload(2);
            pool.Get();

            pool.Clear();

            // Available=1, Active=1 → 合計2件
            destroyed.Should().HaveCount(2);
        }

        [Test]
        public void Clear_ActiveにonReturnは呼ばれない()
        {
            var returnCalled = false;
            using var pool   = MakePool(onReturn: _ => returnCalled = true);

            pool.Get();
            pool.Clear();

            returnCalled.Should().BeFalse();
        }

        [Test]
        public void Clear_後にAvailableとActiveが0になる()
        {
            using var pool = MakePool();
            pool.Preload(3);
            pool.Get();

            pool.Clear();

            pool.AvailableCount.Should().Be(0);
            pool.ActiveCount.Should().Be(0);
            pool.TotalCount.Should().Be(0);
        }

        [Test]
        public void Clear_後にGetができる()
        {
            using var pool = MakePool();
            pool.Preload(2);
            pool.Clear();

            // Clear 後もプールは再利用可能
            Action act = () => pool.Get();
            act.Should().NotThrow();
        }

        [Test]
        public void Clear_onDestroyが例外を投げてもLogErrorが呼ばれて継続する()
        {
            var destroyCount = 0;
            using var pool   = MakePool(onDestroy: _ =>
            {
                destroyCount++;
                throw new InvalidOperationException("destroy error");
            });

            pool.Preload(3);
            pool.Clear(); // 例外を外に投げない

            destroyCount.Should().Be(3);
            _logger.Received(3).LogError(Arg.Any<string>());
        }

        [Test]
        public void Clear_Clear中にClearを呼ぶとLogErrorされて継続する()
        {
            ObjectPool<Item>? pool = null;

            pool = MakePool(onDestroy: _ =>
            {
                pool!.Clear();
            });

            pool.Preload(1);

            Action act = () => pool.Clear();

            act.Should().NotThrow();

            _logger.Received(1).LogError(Arg.Any<string>());

            pool.Dispose();
        }

        [Test]
        public void Clear_Clear中にGetを呼ぶとInvalidOperationException()
        {
            ObjectPool<Item>? pool = null;
            pool = MakePool(onDestroy: _ => pool!.Get());

            pool.Preload(1);
            Action act = () => pool.Clear();
            // onDestroy 内の Get は ThrowIfClearing で InvalidOperationException
            // Clear の実装は InvokeOnDestroy で例外をキャッチして LogError するため外には投げない
            act.Should().NotThrow();
            _logger.Received().LogError(Arg.Any<string>());

            pool.Dispose();
        }

        [Test]
        public void Clear_Dispose済みのプールでObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.Clear();
            act.Should().Throw<ObjectDisposedException>();
        }

        // ================================================================
        // Dispose
        // ================================================================

        [Test]
        public void Dispose_onDestroyが全件呼ばれる()
        {
            var destroyed = new List<Item>();
            var pool = MakePool(onDestroy: obj => destroyed.Add(obj));

            pool.Preload(2);
            pool.Get();

            pool.Dispose();

            // Available=1, Active=1 → 合計2件
            destroyed.Should().HaveCount(2);
        }

        [Test]
        public void Dispose_2回呼んでも例外を投げない()
        {
            var pool = MakePool();
            pool.Dispose();

            Action act = () => pool.Dispose();
            act.Should().NotThrow();
        }

        [Test]
        public void Dispose_2回目はonDestroyを再呼び出ししない()
        {
            var count = 0;
            var pool  = MakePool(onDestroy: _ => count++);
            pool.Preload(2);

            pool.Dispose();
            pool.Dispose();

            count.Should().Be(2); // 1回目だけ
        }

        [Test]
        public void Dispose_後にGetするとObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.Get();
            act.Should().Throw<ObjectDisposedException>();
        }

        [Test]
        public void Dispose_後にPreloadするとObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.Preload(1);
            act.Should().Throw<ObjectDisposedException>();
        }

        [Test]
        public void Dispose_後にReturnAllするとObjectDisposedException()
        {
            var pool = MakePool();
            pool.Dispose();
            Action act = () => pool.ReturnAll();
            act.Should().Throw<ObjectDisposedException>();
        }

        // ================================================================
        // カウントプロパティの一貫性
        // ================================================================

        [Test]
        public void TotalCount_AvailablePlusActive()
        {
            using var pool = MakePool();
            pool.Preload(3);
            pool.Get();
            pool.Get();

            // Available=1, Active=2
            pool.TotalCount.Should().Be(pool.AvailableCount + pool.ActiveCount);
        }

        [Test]
        public void TotalCount_GetとReturnの繰り返しで不変()
        {
            using var pool = MakePool();
            pool.Preload(3);

            var obj = pool.Get();
            pool.Return(obj);

            pool.TotalCount.Should().Be(3);
        }

        // ================================================================
        // 複合シナリオ
        // ================================================================

        [Test]
        public void 複合_PreloadGetReturnClearの一連のライフサイクルが正常動作する()
        {
            var getLog     = new List<Item>();
            var returnLog  = new List<Item>();
            var destroyLog = new List<Item>();

            using var pool = MakePool(
                onGet:     obj => getLog.Add(obj),
                onReturn:  obj => returnLog.Add(obj),
                onDestroy: obj => destroyLog.Add(obj));

            pool.Preload(2);
            var a = pool.Get();
            var b = pool.Get();
            var c = pool.Get(); // factory で新規生成

            pool.Return(a);
            pool.ReturnAll(); // b, c を戻す

            pool.Clear();

            getLog.Should().HaveCount(3);
            returnLog.Should().HaveCount(3);     // a, b, c それぞれ onReturn
            destroyLog.Should().HaveCount(3);    // Clear で 3件 onDestroy
        }

        [Test]
        public void 複合_返却したオブジェクトは再利用される()
        {
            using var pool = MakePool();

            var first  = pool.Get();
            var second = pool.Get();

            pool.Return(first);
            pool.Return(second);

            var reused1 = pool.Get();
            var reused2 = pool.Get();

            new[] { reused1, reused2 }
                .Should()
                .Contain(first)
                .And.Contain(second);
        }

        [Test]
        public void 複合_onGetとonReturnのIsActiveトグルが正しく動作する()
        {
            using var pool = MakePool(
                onGet:    obj => obj.IsActive = true,
                onReturn: obj => obj.IsActive = false);

            var obj = pool.Get();
            obj.IsActive.Should().BeTrue();

            pool.Return(obj);
            obj.IsActive.Should().BeFalse();
        }
    }
}