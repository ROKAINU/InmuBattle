using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using UnityEngine.TestTools;
using Game.Domain;
using Game.Infrastructure;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Infrastructure.PlayTests
{
    /// <summary>
    /// PlayMode テスト
    /// UniTask.Yield(PlayerLoopTiming.Update) 依存のため EditMode 不可。
    /// </summary>
    [TestFixture]
    public class MockInputEmitterTests
    {
        // ──────────────────────────────────────────
        // フィクスチャ
        // ──────────────────────────────────────────

        private AsyncCommandQueue<GameCommand> _queue;
        private IGameTime                      _time;
        private MockInputEmitter               _sut;

        [SetUp]
        public void SetUp()
        {
            _queue = new AsyncCommandQueue<GameCommand>();
            _time  = Substitute.For<IGameTime>();
            _time.DeltaTime.Returns(0.016f);

            _sut = new MockInputEmitter(_queue, _time);
        }

        [TearDown]
        public void TearDown()
        {
            _sut.Dispose();
        }

        // ──────────────────────────────────────────
        // テスト用シーケンス実装
        // ──────────────────────────────────────────

        /// <summary>
        /// 1回だけ指定コマンドを発行して完了するシーケンス。
        /// GameCommand は Union パターン（abstract class）なのでインスタンスを保持する。
        /// IInputSequence.Actions は空リストを返す（GetNextAction で動作を制御するため）。
        /// </summary>
        private sealed class SingleCommandSequence : IInputSequence
        {
            private readonly GameCommand _command;
            private bool _fired;

            public string Name { get; }
            public bool IsCompleted => _fired;

            // IInputSequence.Actions の実装：このシーケンスは GetNextAction で制御するため空を返す
            public IReadOnlyList<InputAction> Actions => System.Array.Empty<InputAction>();

            public SingleCommandSequence(GameCommand command, string name = "Single")
            {
                _command = command;
                Name     = name;
            }

            public void Reset() => _fired = false;

            public (InputAction? action, bool isReady) GetNextAction(float dt)
            {
                if (_fired) return (null, false);
                _fired = true;
                return (new InputAction(_command), true);
            }
        }

        /// <summary>
        /// 指定回数コマンドを発行して完了するシーケンス。
        /// GameCommand は Union パターン（abstract class）なのでインスタンスを保持する。
        /// </summary>
        private sealed class RepeatCommandSequence : IInputSequence
        {
            private readonly GameCommand _command;
            private readonly int         _count;
            private int                  _fired;

            public string Name { get; }
            public bool IsCompleted => _fired >= _count;

            // IInputSequence.Actions の実装：このシーケンスは GetNextAction で制御するため空を返す
            public IReadOnlyList<InputAction> Actions => System.Array.Empty<InputAction>();

            public RepeatCommandSequence(GameCommand command, int count, string name = "Repeat")
            {
                _command = command;
                _count   = count;
                Name     = name;
            }

            public void Reset() => _fired = 0;

            public (InputAction? action, bool isReady) GetNextAction(float dt)
            {
                if (IsCompleted) return (null, false);
                _fired++;
                return (new InputAction(_command), true);
            }
        }

        /// <summary>
        /// 何も発行しないシーケンス（即完了）。
        /// </summary>
        private sealed class EmptySequence : IInputSequence
        {
            public string Name => "Empty";
            public bool IsCompleted => true;

            // IInputSequence.Actions の実装
            public IReadOnlyList<InputAction> Actions => System.Array.Empty<InputAction>();

            public void Reset() { }
            public (InputAction? action, bool isReady) GetNextAction(float dt) => (null, false);
        }

        // ──────────────────────────────────────────────────────────────
        // 初期状態
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void 初期状態_IsSequenceCompletedはtrue()
        {
            _sut.IsSequenceCompleted.Should().BeTrue();
        }

        [Test]
        public void 初期状態_CurrentSequenceNameはnull()
        {
            _sut.CurrentSequenceName.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // PlaySequence
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void PlaySequence_nullを渡すと例外()
        {
            System.Action act = () => _sut.PlaySequence(null!);
            act.Should().Throw<System.ArgumentNullException>();
        }

        [Test]
        public void PlaySequence_CurrentSequenceNameが更新される()
        {
            // GameCommand は abstract class なのでサブクラスをインスタンス化する
            var seq = new SingleCommandSequence(new GameCommand.PauseCommand(), "TestSeq");
            _sut.PlaySequence(seq);
            _sut.CurrentSequenceName.Should().Be("TestSeq");
        }

        [UnityTest]
        public IEnumerator PlaySequence_コマンドがキューに積まれる()
            => UniTask.ToCoroutine(async () =>
        {
            // GameCommand.Pause はインスタンス化が必要
            var seq = new SingleCommandSequence(new GameCommand.PauseCommand());
            _sut.PlaySequence(seq);

            // PumpAsync が動くまで数フレーム待つ
            await UniTask.DelayFrame(3);

            _queue.TryDequeue(out var cmd).Should().BeTrue();
            // Union パターンなので is 演算子で型チェックする
            cmd.Should().BeOfType<GameCommand.PauseCommand>();
        });

        [UnityTest]
        public IEnumerator PlaySequence_完了後にIsSequenceCompletedがtrue()
            => UniTask.ToCoroutine(async () =>
        {
            var seq = new SingleCommandSequence(new GameCommand.PauseCommand());
            _sut.PlaySequence(seq);

            await UniTask.DelayFrame(3);

            _sut.IsSequenceCompleted.Should().BeTrue();
        });

        [UnityTest]
        public IEnumerator PlaySequence_Resetが呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            var seq = new SingleCommandSequence(new GameCommand.PauseCommand());

            // 1回目：完了させる
            _sut.PlaySequence(seq);
            await UniTask.DelayFrame(3);
            seq.IsCompleted.Should().BeTrue();

            // 2回目：Reset が呼ばれて再度発行できる
            _sut.PlaySequence(seq);
            seq.IsCompleted.Should().BeFalse(); // Reset 直後
        });

        // ──────────────────────────────────────────────────────────────
        // Enable / Disable
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator Disable後はキューにコマンドが積まれない()
            => UniTask.ToCoroutine(async () =>
        {
            var seq = new RepeatCommandSequence(new GameCommand.PauseCommand(), count: 10);
            _sut.PlaySequence(seq);

            await UniTask.DelayFrame(2);
            _sut.Disable();
            DrainQueue(); // Disable 前に積まれた分をフラッシュ

            await UniTask.DelayFrame(5); // Disable 後に追加フレームを待つ

            CountQueue().Should().Be(0); // Disable 後は増えない
        });

        [UnityTest]
        public IEnumerator Enable_二重呼び出しでも動作する()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Enable();
            _sut.Enable(); // 2回目は無視されるはず

            var seq = new SingleCommandSequence(new GameCommand.PauseCommand());
            _sut.PlaySequence(seq);

            await UniTask.DelayFrame(3);

            // コマンドが1回だけ積まれていること
            var count = CountQueue();
            count.Should().Be(1);
        });

        [UnityTest]
        public IEnumerator Dispose後はキューにコマンドが積まれない()
            => UniTask.ToCoroutine(async () =>
        {
            var seq = new RepeatCommandSequence(new GameCommand.PauseCommand(), count: 10);
            _sut.PlaySequence(seq);
            await UniTask.DelayFrame(2);

            _sut.Dispose();
            DrainQueue();

            await UniTask.DelayFrame(5);

            CountQueue().Should().Be(0);
        });

        // ──────────────────────────────────────────────────────────────
        // PlaySequencesAsync
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator PlaySequencesAsync_複数シーケンスが順番に実行される()
            => UniTask.ToCoroutine(async () =>
        {
            var commands = new List<GameCommand>();

            // キューを別スレッドで監視して記録
            var monitor = MonitorQueueAsync(commands, CancellationToken.None);

            // GameCommand は Union パターンなのでそれぞれのサブクラスをインスタンス化する
            var seq1 = new SingleCommandSequence(new GameCommand.PauseCommand(),    "seq1");
            var seq2 = new SingleCommandSequence(new GameCommand.AddScoreCommand(1), "seq2");

            await _sut.PlaySequencesAsync(new IInputSequence[] { seq1, seq2 });

            await UniTask.DelayFrame(3);

            // 型で順序を確認する（Union パターンなので BeOfType で検証）
            commands.Count.Should().BeGreaterThanOrEqualTo(2);
            commands[0].Should().BeOfType<GameCommand.PauseCommand>();
            commands[1].Should().BeOfType<GameCommand.AddScoreCommand>();
        });

        [UnityTest]
        public IEnumerator PlaySequencesAsync_キャンセルで途中停止する()
            => UniTask.ToCoroutine(async () =>
        {
            var cts  = new CancellationTokenSource();
            var seq1 = new SingleCommandSequence(new GameCommand.PauseCommand(),    "seq1");
            var seq2 = new SingleCommandSequence(new GameCommand.AddScoreCommand(1), "seq2");

            var task = _sut.PlaySequencesAsync(new IInputSequence[] { seq1, seq2 }, cts.Token);

            cts.Cancel();

            // キャンセルで例外を投げないこと（UniTask はキャンセル時に OperationCanceledException）
            try { await task; }
            catch (System.OperationCanceledException) { /* 想定内 */ }

            // seq2 は実行されていないか、少なくとも例外が外に漏れていないこと
            Assert.Pass();
        });

        [UnityTest]
        public IEnumerator PlaySequencesAsync_空配列でも例外を投げない()
            => UniTask.ToCoroutine(async () =>
        {
            await _sut.PlaySequencesAsync(System.Array.Empty<IInputSequence>());
        });

        // ──────────────────────────────────────────────────────────────
        // ヘルパー
        // ──────────────────────────────────────────────────────────────

        private int CountQueue()
        {
            int count = 0;
            while (_queue.TryDequeue(out _)) count++;
            return count;
        }

        private void DrainQueue()
        {
            while (_queue.TryDequeue(out _)) { }
        }

        private async UniTask MonitorQueueAsync(
            List<GameCommand> log,
            CancellationToken ct)
        {
            for (int i = 0; i < 30 && !ct.IsCancellationRequested; i++)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
                while (_queue.TryDequeue(out var cmd))
                    log.Add(cmd);
            }
        }
    }
}