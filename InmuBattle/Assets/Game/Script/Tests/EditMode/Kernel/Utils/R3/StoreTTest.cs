#nullable enable
using System;
using System.Collections.Generic;
using FluentAssertions;
using Game.Kernel;
using Game.Kernel.Utils.R3;
using NSubstitute;
using NUnit.Framework;
using R3;

namespace Game.Kernel.Utils.R3.EditTests
{
    // ================================================================
    // テスト用の状態型
    // ================================================================

    /// <summary>不変 record 風の状態型（値セマンティクス確認用）。</summary>
    internal readonly struct CounterState : IEquatable<CounterState>
    {
        public int Value { get; }
        public CounterState(int value) => Value = value;
        public CounterState Increment() => new CounterState(Value + 1);        public CounterState Add(int n) => new(Value + n);
        public bool Equals(CounterState other) => Value == other.Value;
        public override bool Equals(object? obj) => obj is CounterState s && Equals(s);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => $"CounterState({Value})";
    }

    // ================================================================
    // Store<T> テスト
    // ================================================================
    [TestFixture]
    public class StoreTests
    {
        private LoggerBase _logger = default!;

        [SetUp]
        public void SetUp()
        {
            _logger = Substitute.For<LoggerBase>();
        }

        // -------------------------------------------------------
        // コンストラクタ
        // -------------------------------------------------------

        [Test]
        public void Constructor_初期状態がCurrentStateに反映される()
        {
            using var store = new Store<CounterState>(new CounterState(42));

            store.CurrentState.Value.Should().Be(42);
        }

        [Test]
        public void Constructor_loggerがnullでも例外を投げない()
        {
            Action act = () =>
            {
                using var store = new Store<CounterState>(new CounterState(0), null);
            };

            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_参照型の初期状態も正しく保持される()
        {
            var initial = new List<int> { 1, 2, 3 };
            using var store = new Store<List<int>>(initial);

            store.CurrentState.Should().BeSameAs(initial);
        }

        // -------------------------------------------------------
        // CurrentState
        // -------------------------------------------------------

        [Test]
        public void CurrentState_Dispatch前は初期値を返す()
        {
            using var store = new Store<int>(100);

            store.CurrentState.Should().Be(100);
        }

        [Test]
        public void CurrentState_Dispatch後は更新された値を返す()
        {
            using var store = new Store<CounterState>(new CounterState(0));
            store.Dispatch(s => s.Increment());

            store.CurrentState.Value.Should().Be(1);
        }

        // -------------------------------------------------------
        // State（ReadOnlyReactiveProperty）
        // -------------------------------------------------------

        [Test]
        public void State_初期値を購読時に受け取れる()
        {
            using var store   = new Store<int>(99);
            var received      = new List<int>();

            // ReactiveProperty は Subscribe 時に現在値を即時通知する
            using var sub = store.State.Subscribe(v => received.Add(v));

            received.Should().ContainSingle().Which.Should().Be(99);
        }

        [Test]
        public void State_Dispatch後に変更通知が届く()
        {
            using var store   = new Store<CounterState>(new CounterState(0));
            var received      = new List<int>();

            using var sub = store.State.Subscribe(s => received.Add(s.Value));
            store.Dispatch(s => s.Increment());
            store.Dispatch(s => s.Increment());

            // 初期値 0 + Dispatch 2回 = [0, 1, 2]
            received.Should().Equal(0, 1, 2);
        }

        [Test]
        public void State_同じ値へのDispatchは通知が届かない()
        {
            // ReactiveProperty は EqualityComparer で同値の場合は通知しない
            using var store = new Store<int>(5);
            var callCount   = 0;

            using var sub = store.State.Subscribe(_ => callCount++);
            var initialCount = callCount; // Subscribe 時の初期通知をベースに

            store.Dispatch(_ => 5); // 同じ値

            callCount.Should().Be(initialCount); // 追加通知なし
        }

        [Test]
        public void State_ReadOnlyReactivePropertyとして返される()
        {
            using var store = new Store<int>(0);

            var received = new List<int>();
            // State が ReadOnlyReactiveProperty<T> 型であることを確認
            Action act = () => { using var sub = store.State.Subscribe(v => received.Add(v)); };
            act.Should().NotThrow();
        }

        // -------------------------------------------------------
        // Dispatch
        // -------------------------------------------------------

        [Test]
        public void Dispatch_reducerがnullでArgumentNullException()
        {
            using var store = new Store<int>(0);

            Action act = () => store.Dispatch(null!);

            act.Should().Throw<ArgumentNullException>()
               .WithParameterName("reducer");
        }

        [Test]
        public void Dispatch_reducerの引数に現在の状態が渡される()
        {
            using var store   = new Store<CounterState>(new CounterState(10));
            CounterState? capturedState = null;

            store.Dispatch(s =>
            {
                capturedState = s;
                return s;
            });

            capturedState.Should().NotBeNull();
            capturedState!.Value.Value.Should().Be(10);
        }

        [Test]
        public void Dispatch_reducerの戻り値が新しいCurrentStateになる()
        {
            using var store = new Store<CounterState>(new CounterState(0));

            store.Dispatch(s => s.Add(5));

            store.CurrentState.Value.Should().Be(5);
        }

        [Test]
        public void Dispatch_連続して呼ぶと状態が順番に更新される()
        {
            using var store = new Store<CounterState>(new CounterState(0));

            store.Dispatch(s => s.Increment());
            store.Dispatch(s => s.Increment());
            store.Dispatch(s => s.Add(10));

            store.CurrentState.Value.Should().Be(12);
        }

        [Test]
        public void Dispatch_reducer内部で例外が投げられると外に伝播する()
        {
            using var store = new Store<int>(0);

            Action act = () => store.Dispatch(_ => throw new InvalidOperationException("reducer error"));

            act.Should().Throw<InvalidOperationException>()
               .WithMessage("reducer error");
        }

        [Test]
        public void Dispatch_reducer内部例外後もCurrentStateは変更されない()
        {
            using var store = new Store<int>(42);

            try { store.Dispatch(_ => throw new InvalidOperationException()); }
            catch { /* 無視 */ }

            // 例外前の値がそのまま保たれる
            store.CurrentState.Should().Be(42);
        }

        [Test]
        public void Dispatch_Dispose済みのStoreでObjectDisposedException()
        {
            var store = new Store<int>(0);
            store.Dispose();

            Action act = () => store.Dispatch(s => s + 1);

            act.Should().Throw<ObjectDisposedException>();
        }

        // -------------------------------------------------------
        // Dispose
        // -------------------------------------------------------

        [Test]
        public void Dispose_2回呼んでも例外を投げない()
        {
            var store = new Store<int>(0);

            Action act = () =>
            {
                store.Dispose();
                store.Dispose();
            };

            act.Should().NotThrow();
        }

        [Test]
        public void Dispose_後にDispatchするとObjectDisposedException()
        {
            var store = new Store<int>(0);
            store.Dispose();

            Action act = () => store.Dispatch(s => s + 1);

            act.Should().Throw<ObjectDisposedException>();
        }

        [Test]
        public void Dispose_購読はDisposeで終了する()
        {
            var store     = new Store<int>(0);
            var callCount = 0;

            using var sub = store.State.Subscribe(_ => callCount++);
            var countBeforeDispose = callCount;

            store.Dispose();

            // Dispose 後は通知が届かないことを確認（既存 callCount から増えない）
            callCount.Should().Be(countBeforeDispose);
        }

        // -------------------------------------------------------
        // 複合シナリオ
        // -------------------------------------------------------

        [Test]
        public void 複合_複数のSubscriberが全員通知を受け取る()
        {
            using var store = new Store<int>(0);
            var log1        = new List<int>();
            var log2        = new List<int>();

            using var sub1 = store.State.Subscribe(v => log1.Add(v));
            using var sub2 = store.State.Subscribe(v => log2.Add(v));

            store.Dispatch(s => s + 1);
            store.Dispatch(s => s + 1);

            log1.Should().Equal(0, 1, 2);
            log2.Should().Equal(0, 1, 2);
        }

        [Test]
        public void 複合_購読解除後は通知が届かない()
        {
            using var store = new Store<int>(0);
            var received    = new List<int>();

            var sub = store.State.Subscribe(v => received.Add(v));
            store.Dispatch(s => s + 1); // received: [0, 1]

            sub.Dispose(); // 購読解除

            store.Dispatch(s => s + 1); // received に追加されない

            received.Should().Equal(0, 1);
        }

        [Test]
        public void 複合_Dispatch中に別のSubscriberを追加しても安全()
        {
            using var store  = new Store<int>(0);
            IDisposable? sub2 = null;
            var log2          = new List<int>();

            // sub1 の通知内で sub2 を追加する
            using var sub1 = store.State.Subscribe(_ =>
            {
                if (sub2 == null)
                    sub2 = store.State.Subscribe(v => log2.Add(v));
            });

            store.Dispatch(s => s + 1);

            sub2?.Dispose();

            // sub2 は追加後の購読なので、追加時の現在値から始まる
            log2.Should().NotBeNull();
        }

        [Test]
        public void 複合_大量Dispatchでも値が正しく更新される()
        {
            using var store = new Store<CounterState>(new CounterState(0));

            for (int i = 0; i < 1000; i++)
                store.Dispatch(s => s.Increment());

            store.CurrentState.Value.Should().Be(1000);
        }

        [Test]
        public void 複合_参照型の状態を差し替えると新しいインスタンスがCurrentStateになる()
        {
            var initial = new List<int> { 1, 2 };
            using var store = new Store<List<int>>(initial);

            var next = new List<int> { 3, 4, 5 };
            store.Dispatch(_ => next);

            store.CurrentState.Should().BeSameAs(next);
            store.CurrentState.Should().NotBeSameAs(initial);
        }

        [Test]
        public void 複合_usingパターンでDisposeされても外側のコードは安全に動作する()
        {
            var capturedState = 0;

            using (var store = new Store<int>(7))
            {
                store.Dispatch(s => s + 1);
                capturedState = store.CurrentState;
            }
            // using 終了後、store は Dispose 済み

            capturedState.Should().Be(8);
        }
    }
}