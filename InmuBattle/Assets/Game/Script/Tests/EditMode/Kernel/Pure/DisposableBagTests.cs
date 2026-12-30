#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using FluentAssertions;
using Game.Kernel;
using NUnit.Framework;

namespace Game.Kernel.EditTests
{
    [TestFixture]
    public class DisposableBagTests
    {
        // -------------------------------------------------------
        // ヘルパー：呼び出し回数を記録する IDisposable
        // -------------------------------------------------------

        /// <summary>Dispose が何回呼ばれたか記録するスタブ。</summary>
        private sealed class CountDisposable : IDisposable
        {
            public int DisposeCount { get; private set; }
            public void Dispose() => DisposeCount++;
        }

        /// <summary>Dispose 時に例外を投げるスタブ。</summary>
        private sealed class ThrowingDisposable : IDisposable
        {
            private readonly string _message;
            public ThrowingDisposable(string message = "error") => _message = message;
            public void Dispose() => throw new InvalidOperationException(_message);
        }

        // -------------------------------------------------------
        // 初期状態
        // -------------------------------------------------------

        [Test]
        public void 初期状態_IsDisposedはfalse()
        {
            using var bag = new DisposableBag();
            bag.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void 初期状態_Countは0()
        {
            using var bag = new DisposableBag();
            bag.Count.Should().Be(0);
        }

        // -------------------------------------------------------
        // Add(IDisposable)
        // -------------------------------------------------------

        [Test]
        public void Add_nullでArgumentNullException()
        {
            using var bag = new DisposableBag();
            Action act = () => bag.Add((IDisposable)null!);
            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Add_追加するとCountが増える()
        {
            using var bag = new DisposableBag();
            bag.Add(new CountDisposable());
            bag.Count.Should().Be(1);

            bag.Add(new CountDisposable());
            bag.Count.Should().Be(2);
        }

        [Test]
        public void Add_Dispose済みのbagに追加すると即Disposeされる()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            var d = new CountDisposable();
            bag.Add(d);

            // bag が Dispose 済みなのでリーク防止のため即 Dispose される
            d.DisposeCount.Should().Be(1);
        }

        [Test]
        public void Add_Dispose済みのbagに追加してもCountは0のまま()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            bag.Add(new CountDisposable());

            bag.Count.Should().Be(0);
        }

        // -------------------------------------------------------
        // Add(Action)
        // -------------------------------------------------------

        [Test]
        public void AddAction_nullでArgumentNullException()
        {
            using var bag = new DisposableBag();
            Action act = () => bag.Add((Action)null!);
            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void AddAction_Dispose時にActionが呼ばれる()
        {
            var called = false;
            var bag    = new DisposableBag();
            bag.Add(() => called = true);

            bag.Dispose();

            called.Should().BeTrue();
        }

        [Test]
        public void AddAction_Dispose済みのbagに追加すると即実行される()
        {
            var bag    = new DisposableBag();
            bag.Dispose();

            var called = false;
            bag.Add(() => called = true);

            called.Should().BeTrue();
        }

        // -------------------------------------------------------
        // AddRange
        // -------------------------------------------------------

        [Test]
        public void AddRange_nullでArgumentNullException()
        {
            using var bag = new DisposableBag();
            Action act = () => bag.AddRange(null!);
            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void AddRange_コレクション内のnullでArgumentException()
        {
            using var bag = new DisposableBag();
            Action act = () => bag.AddRange(new IDisposable[] { new CountDisposable(), null! });
            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void AddRange_複数登録でCountが正しい()
        {
            using var bag = new DisposableBag();
            bag.AddRange(new IDisposable[]
            {
                new CountDisposable(),
                new CountDisposable(),
                new CountDisposable(),
            });

            bag.Count.Should().Be(3);
        }

        [Test]
        public void AddRange_Dispose済みのbagに追加すると全て即Disposeされる()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            var d1 = new CountDisposable();
            var d2 = new CountDisposable();
            bag.AddRange(new IDisposable[] { d1, d2 });

            d1.DisposeCount.Should().Be(1);
            d2.DisposeCount.Should().Be(1);
        }

        // -------------------------------------------------------
        // Remove
        // -------------------------------------------------------

        [Test]
        public void Remove_nullでArgumentNullException()
        {
            using var bag = new DisposableBag();
            Action act = () => bag.Remove(null!);
            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Remove_登録済みのdisposableを取り除けてtrueを返す()
        {
            using var bag = new DisposableBag();
            var d = new CountDisposable();
            bag.Add(d);

            bag.Remove(d).Should().BeTrue();
            bag.Count.Should().Be(0);
        }

        [Test]
        public void Remove_取り除いてもDisposeは呼ばれない()
        {
            using var bag = new DisposableBag();
            var d = new CountDisposable();
            bag.Add(d);
            bag.Remove(d);

            d.DisposeCount.Should().Be(0);
        }

        [Test]
        public void Remove_未登録のdisposableはfalseを返す()
        {
            using var bag = new DisposableBag();
            bag.Remove(new CountDisposable()).Should().BeFalse();
        }

        [Test]
        public void Remove_Dispose済みのbagではfalseを返す()
        {
            var bag = new DisposableBag();
            var d   = new CountDisposable();
            bag.Add(d);
            bag.Dispose();

            bag.Remove(d).Should().BeFalse();
        }

        // -------------------------------------------------------
        // Dispose
        // -------------------------------------------------------

        [Test]
        public void Dispose_IsDisposedがtrueになる()
        {
            var bag = new DisposableBag();
            bag.Dispose();
            bag.IsDisposed.Should().BeTrue();
        }

        [Test]
        public void Dispose_登録済みdisposableのDisposeが呼ばれる()
        {
            var bag = new DisposableBag();
            var d   = new CountDisposable();
            bag.Add(d);

            bag.Dispose();

            d.DisposeCount.Should().Be(1);
        }

        [Test]
        public void Dispose_Countが0になる()
        {
            var bag = new DisposableBag();
            bag.Add(new CountDisposable());
            bag.Dispose();

            bag.Count.Should().Be(0);
        }

        [Test]
        public void Dispose_複数回呼んでも例外を投げない()
        {
            var bag = new DisposableBag();
            bag.Add(new CountDisposable());

            Action act = () =>
            {
                bag.Dispose();
                bag.Dispose(); // 2回目
            };

            act.Should().NotThrow();
        }

        [Test]
        public void Dispose_2回目呼んでもdisposableのDisposeは1回だけ()
        {
            var bag = new DisposableBag();
            var d   = new CountDisposable();
            bag.Add(d);

            bag.Dispose();
            bag.Dispose();

            d.DisposeCount.Should().Be(1);
        }

        [Test]
        public void Dispose_内部で例外が出ても投げない()
        {
            // Dispose() は例外を投げない（using/finally から呼ばれるため）
            var bag = new DisposableBag();
            bag.Add(new ThrowingDisposable());

            Action act = () => bag.Dispose();

            act.Should().NotThrow();
        }

        // -------------------------------------------------------
        // 解除順序（LIFO）
        // -------------------------------------------------------

        [Test]
        public void Dispose_逆順LIFOで解除される()
        {
            var bag   = new DisposableBag();
            var order = new List<int>();

            bag.Add(() => order.Add(1));
            bag.Add(() => order.Add(2));
            bag.Add(() => order.Add(3));

            bag.Dispose();

            // 登録順: 1, 2, 3 → 解除順: 3, 2, 1
            order.Should().Equal(3, 2, 1);
        }

        // -------------------------------------------------------
        // TryDispose
        // -------------------------------------------------------

        [Test]
        public void TryDispose_例外なしのときtrueを返す()
        {
            var bag = new DisposableBag();
            bag.Add(new CountDisposable());

            var success = bag.TryDispose(out var ex);

            success.Should().BeTrue();
            ex.Should().BeNull();
        }

        [Test]
        public void TryDispose_Dispose済みのときもtrueを返す()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            var success = bag.TryDispose(out var ex);

            success.Should().BeTrue();
            ex.Should().BeNull();
        }

        [Test]
        public void TryDispose_内部で例外が出るとfalseとAggregateExceptionを返す()
        {
            var bag = new DisposableBag();
            bag.Add(new ThrowingDisposable("err1"));

            var success = bag.TryDispose(out var ex);

            success.Should().BeFalse();
            ex.Should().NotBeNull();
            ex!.InnerExceptions.Should().HaveCount(1);
        }

        [Test]
        public void TryDispose_複数の例外が全てAggregateExceptionに含まれる()
        {
            var bag = new DisposableBag();
            bag.Add(new ThrowingDisposable("err1"));
            bag.Add(new ThrowingDisposable("err2"));

            bag.TryDispose(out var ex);

            // 2つの例外が収集されている（逆順に解除されるため err2, err1 の順）
            ex!.InnerExceptions.Should().HaveCount(2);
        }

        [Test]
        public void TryDispose_例外があっても残りのDisposeは継続される()
        {
            var bag    = new DisposableBag();
            var last   = new CountDisposable();

            // 逆順解除なので、後から追加した ThrowingDisposable が先に Dispose される
            bag.Add(last);               // 先に登録 → 後で Dispose
            bag.Add(new ThrowingDisposable()); // 後に登録 → 先に Dispose（例外を投げる）

            bag.TryDispose(out _);

            // ThrowingDisposable が例外を投げても last の Dispose は呼ばれる
            last.DisposeCount.Should().Be(1);
        }

        // -------------------------------------------------------
        // TryClear / Clear
        // -------------------------------------------------------

        [Test]
        public void Clear_登録済みdisposableがDisposeされる()
        {
            using var bag = new DisposableBag();
            var d = new CountDisposable();
            bag.Add(d);

            bag.Clear();

            d.DisposeCount.Should().Be(1);
        }

        [Test]
        public void Clear_後にCountが0になる()
        {
            using var bag = new DisposableBag();
            bag.Add(new CountDisposable());
            bag.Clear();

            bag.Count.Should().Be(0);
        }

        [Test]
        public void Clear_bag自体はDispose済みにならない()
        {
            using var bag = new DisposableBag();
            bag.Add(new CountDisposable());
            bag.Clear();

            bag.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void Clear_後に再度Addできる()
        {
            using var bag = new DisposableBag();
            bag.Add(new CountDisposable());
            bag.Clear();

            var d2 = new CountDisposable();
            bag.Add(d2);

            bag.Count.Should().Be(1);
        }

        [Test]
        public void Clear_Dispose済みのbagでも例外を投げない()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            Action act = () => bag.Clear();

            act.Should().NotThrow();
        }

        [Test]
        public void TryClear_例外なしのときtrueを返す()
        {
            using var bag = new DisposableBag();
            bag.Add(new CountDisposable());

            var success = bag.TryClear(out var ex);

            success.Should().BeTrue();
            ex.Should().BeNull();
        }

        [Test]
        public void TryClear_内部で例外が出るとfalseとAggregateExceptionを返す()
        {
            using var bag = new DisposableBag();
            bag.Add(new ThrowingDisposable());

            var success = bag.TryClear(out var ex);

            success.Should().BeFalse();
            ex.Should().NotBeNull();
        }

        [Test]
        public void TryClear_Dispose済みのbagではtrueを返す()
        {
            var bag = new DisposableBag();
            bag.Dispose();

            var success = bag.TryClear(out var ex);

            success.Should().BeTrue();
            ex.Should().BeNull();
        }

        // -------------------------------------------------------
        // AnonymousDisposable（Action ラッパー）のべき等性
        // -------------------------------------------------------

        [Test]
        public void AddAction_Actionは1回だけ呼ばれる()
        {
            // AnonymousDisposable は Interlocked.Exchange でべき等を保証している
            var count = 0;
            var bag   = new DisposableBag();
            bag.Add(() => count++);

            bag.Dispose(); // 1回目
            bag.Dispose(); // 2回目（bag 側のガードで内部の Dispose は呼ばれない）

            count.Should().Be(1);
        }

        // -------------------------------------------------------
        // スレッドセーフ
        // -------------------------------------------------------

        [Test]
        public void Add_複数スレッドから同時に追加しても例外が出ない()
        {
            using var bag     = new DisposableBag();
            var       threads = new List<Thread>();

            for (int i = 0; i < 10; i++)
            {
                var t = new Thread(() =>
                {
                    for (int j = 0; j < 100; j++)
                        bag.Add(new CountDisposable());
                });
                threads.Add(t);
            }

            Action act = () =>
            {
                foreach (var t in threads) t.Start();
                foreach (var t in threads) t.Join();
            };

            act.Should().NotThrow();
            bag.Count.Should().Be(1000);
        }

        [Test]
        public void Dispose_複数スレッドから同時に呼んでも例外が出ない()
        {
            var bag     = new DisposableBag();
            var threads = new List<Thread>();

            for (int i = 0; i < 5; i++)
            {
                var t = new Thread(() => bag.Dispose());
                threads.Add(t);
            }

            Action act = () =>
            {
                foreach (var t in threads) t.Start();
                foreach (var t in threads) t.Join();
            };

            act.Should().NotThrow();
        }

        [Test]
        public void Add_Dispose同時実行でもdisposableは必ず1回Disposeされる()
        {
            // Add と Dispose が競合しても、disposable はリーク or 二重 Dispose しない
            for (int trial = 0; trial < 50; trial++)
            {
                var bag = new DisposableBag();
                var d   = new CountDisposable();
                var t1  = new Thread(() => bag.Add(d));
                var t2  = new Thread(() => bag.Dispose());

                t1.Start(); t2.Start();
                t1.Join();  t2.Join();

                // bag.Dispose() が先なら Add 時に即 Dispose、後なら bag.Dispose 時に Dispose
                d.DisposeCount.Should().Be(1, because: $"trial {trial}");
            }
        }
    }
}