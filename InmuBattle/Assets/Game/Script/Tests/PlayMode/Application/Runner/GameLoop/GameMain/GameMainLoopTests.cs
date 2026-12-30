#nullable enable
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Domain;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;
using NSubstitute;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Game.Application.PlayTests
{
    [TestFixture]
    public class GameMainLoopTests
    {
        // ──────────────────────────────────────────
        // Fake実装
        // ──────────────────────────────────────────

        private sealed class FakePhase : IInGamePhase
        {
            private readonly System.Func<float, GameMainLoopResult?> _tick;
            public int   CallCount { get; private set; }
            public float LastDt   { get; private set; }

            public FakePhase(System.Func<float, GameMainLoopResult?> tick) => _tick = tick;

            public static FakePhase Cleared()  => new(_ => GameMainLoopResult.Cleared);
            public static FakePhase Continue() => new(_ => null);

            public void OnEnter() { }
            public void OnExit() { }

            public Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct)
            {
                CallCount++;
                LastDt = dt;
                return Task.FromResult(_tick(dt));
            }
        }

        // ──────────────────────────────────────────
        // フィクスチャ
        // ──────────────────────────────────────────

        private IGameTime                        _time           = null!;
        private IStore<GameMainState>             _gameMainStore  = null!;
        private IStore<GameGlobalState>           _globalStore    = null!;
        private AsyncCommandQueue<GameCommand>    _input          = null!;
        private ICommandHandler<GameCommand>      _handler        = null!;
        private IEventPublisher<GamePauseMessage> _pausePublisher = null!;
        private LoggerBase                        _logger = null!;

        [SetUp]
        public void SetUp()
        {
            _gameMainStore  = Substitute.For<IStore<GameMainState>>();
            _globalStore    = Substitute.For<IStore<GameGlobalState>>();
            _input          = new AsyncCommandQueue<GameCommand>();
            _handler        = Substitute.For<ICommandHandler<GameCommand>>();
            _pausePublisher = Substitute.For<IEventPublisher<GamePauseMessage>>();
            _time           = Substitute.For<IGameTime>();
            _logger         = Substitute.For<LoggerBase>();

            _handler
                .HandleAsync(Arg.Any<GameCommand>(), Arg.Any<CancellationToken>())
                .Returns(UniTask.FromResult(CommandResult.Success));

            _pausePublisher
                .PublishAsync(Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>())
                .Returns(_ => Task.CompletedTask);

            _time.DeltaTime.Returns(0.016f);
            _gameMainStore.CurrentState.Returns(GameMainState.Default);
        }

        // ──────────────────────────────────────────
        // ヘルパー
        // ──────────────────────────────────────────

        private PlayingPhase MakePlayingPhase() => new(
            _gameMainStore, _globalStore, _input, _handler, _pausePublisher, _logger);

        private PausedPhase MakePausedPhase() => new(
            _input, _pausePublisher);

        // ──────────────────────────────────────────────────────────────
        // キャンセル
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator RunAsync_キャンセル済みトークンを渡すとCanceledを返す()
            => UniTask.ToCoroutine(async () =>
        {
            var loop = new GameMainLoop(
                MakePlayingPhase(),
                MakePausedPhase(),
                _time,
                new GameState(GameState.State.Playing));
            var cts  = new CancellationTokenSource();
            cts.Cancel();

            var result = await loop.RunAsync(cts.Token);

            result.Should().Be(GameMainLoopResult.Canceled);
        });

        [UnityTest]
        public IEnumerator RunAsync_実行中にキャンセルするとCanceledを返す()
            => UniTask.ToCoroutine(async () =>
        {
            var loop = new GameMainLoop(
                MakePlayingPhase(),
                MakePausedPhase(),
                _time,
                new GameState(GameState.State.Playing));
            var cts  = new CancellationTokenSource();

            var runTask = loop.RunAsync(cts.Token);
            cts.CancelAfter(millisecondsDelay: 50);

            GameMainLoopResult result;
            try { result = await runTask; }
            catch (System.OperationCanceledException) { result = GameMainLoopResult.Canceled; }

            result.Should().Be(GameMainLoopResult.Canceled);
        });

        // ──────────────────────────────────────────────────────────────
        // DeltaTime が IGameTime から取得される
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator RunAsync_DeltaTimeはIGameTimeから取得される()
            => UniTask.ToCoroutine(async () =>
        {
            _time.DeltaTime.Returns(0.032f);

            var loop = new GameMainLoop(
                MakePlayingPhase(),
                MakePausedPhase(),
                _time,
                new GameState(GameState.State.Playing));

            // PlayingPhase は Cleared を自発的に返さないため、
            // タイムアウトでキャンセルして数フレーム動かす
            using var cts = new CancellationTokenSource(System.TimeSpan.FromMilliseconds(100));
            try { await loop.RunAsync(cts.Token); }
            catch (System.OperationCanceledException) { /* 想定内 */ }

            // ループ中に IGameTime.DeltaTime が参照されたことを確認
            _ = _time.Received().DeltaTime;
        });

        // ──────────────────────────────────────────────────────────────
        // フェーズ遷移：Playing → Paused
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator RunAsync_PauseコマンドでフェーズがPausedに切り替わる()
            => UniTask.ToCoroutine(async () =>
        {
            var loop = new GameMainLoop(
                MakePlayingPhase(),
                MakePausedPhase(),
                _time,
                new GameState(GameState.State.Playing));
            var cts  = new CancellationTokenSource();

            var runTask = loop.RunAsync(cts.Token);

            await UniTask.Yield(PlayerLoopTiming.Update);
            _input.Enqueue(new GameCommand.PauseCommand());

            await UniTask.Yield(PlayerLoopTiming.Update);
            await UniTask.Yield(PlayerLoopTiming.Update);

            cts.Cancel();
            try { await runTask; } catch { /* Canceled */ }

            await _pausePublisher
                .Received()
                .PublishAsync(
                    Arg.Is<GamePauseMessage>(m => m.IsPausing),
                    Arg.Any<CancellationToken>());
        });

        // ──────────────────────────────────────────────────────────────
        // フェーズ遷移：Paused → Playing
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator RunAsync_ResumeコマンドでフェーズがPlayingに戻る()
            => UniTask.ToCoroutine(async () =>
        {
            var loop = new GameMainLoop(
                MakePlayingPhase(),
                MakePausedPhase(),
                _time,
                new GameState(GameState.State.Playing));
            var cts  = new CancellationTokenSource();

            var runTask = loop.RunAsync(cts.Token);

            await UniTask.Yield(PlayerLoopTiming.Update);
            _input.Enqueue(new GameCommand.PauseCommand());

            await UniTask.Yield(PlayerLoopTiming.Update);
            await UniTask.Yield(PlayerLoopTiming.Update);
            _input.Enqueue(new GameCommand.ResumeCommand());

            await UniTask.Yield(PlayerLoopTiming.Update);
            await UniTask.Yield(PlayerLoopTiming.Update);

            cts.Cancel();
            try { await runTask; } catch { /* Canceled */ }

            await _pausePublisher
                .Received()
                .PublishAsync(
                    Arg.Is<GamePauseMessage>(m => !m.IsPausing),
                    Arg.Any<CancellationToken>());
        });
    }
}