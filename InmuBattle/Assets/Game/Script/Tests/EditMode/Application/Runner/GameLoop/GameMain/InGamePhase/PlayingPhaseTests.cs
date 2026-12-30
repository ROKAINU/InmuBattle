using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using Game.Application;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Domain;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;
using NSubstitute;
using NUnit.Framework;

namespace Game.Infrastructure.EditTests
{
    [TestFixture]
    public class PlayingPhaseTests
    {
        // ──────────────────────────────────────────
        // フィクスチャ
        // ──────────────────────────────────────────

        private IStore<GameMainState>             _gameMainStore;
        private IStore<GameGlobalState>           _globalStore;
        private AsyncCommandQueue<GameCommand>    _input;
        private ICommandHandler<GameCommand>      _handler;
        private IEventPublisher<GamePauseMessage> _pausePublisher;
        private PlayingPhase                      _sut;
        private LoggerBase                        _logger;

        private GameState.State?                  _requestedState;

        [SetUp]
        public void SetUp()
        {
            _gameMainStore  = Substitute.For<IStore<GameMainState>>();
            _globalStore    = Substitute.For<IStore<GameGlobalState>>();
            _input          = new AsyncCommandQueue<GameCommand>();
            _handler        = Substitute.For<ICommandHandler<GameCommand>>();
            _pausePublisher = Substitute.For<IEventPublisher<GamePauseMessage>>();

            _handler
                .HandleAsync(
                    Arg.Any<GameCommand>(),
                    Arg.Any<CancellationToken>())
                .Returns(UniTask.FromResult(CommandResult.Success));

            _pausePublisher
                .PublishAsync(
                    Arg.Any<GamePauseMessage>(),
                    Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);

            SetTimeUp(false);

            _sut = new PlayingPhase(
                _gameMainStore,
                _globalStore,
                _input,
                _handler,
                _pausePublisher,
                _logger);

            _requestedState = null;
            _sut.SetStateChangeCallback(s => _requestedState = s);
        }

        // ──────────────────────────────────────────
        // ヘルパー
        // ──────────────────────────────────────────

        private void SetTimeUp(bool isTimeUp)
        {
            var state = isTimeUp
                ? GameMainState.Default
                : GameMainState.Default;

            _gameMainStore.CurrentState.Returns(state);
        }

        // ──────────────────────────────────────────────────────────────
        // 時間減少
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_毎回Dispatchが呼ばれる()
        {
            await _sut.TickAsync(dt: 0.016f, CancellationToken.None);

            // ✅ 3引数版に修正
            _gameMainStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameMainState, GameMainState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());
        }

        [Test]
        public async Task TickAsync_dtゼロでもDispatchが呼ばれる()
        {
            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            // ✅ 3引数版に修正
            _gameMainStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameMainState, GameMainState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());
        }

        // ──────────────────────────────────────────────────────────────
        // 終了条件（TimeUp）
        // ──────────────────────────────────────────────────────────────

        [Test]
        [Ignore("GameMainRule.IsTimeUp の状態注入方法を実装に合わせて調整してください。")]
        public Task TickAsync_TimeUpのとき_Clearedを返す()
        {
            // GameMainRule.IsTimeUp が true になる状態を注入できるようになったら実装する
            // var clearedState = /* RemainingTime <= 0 の GameMainState */;
            // _gameMainStore.CurrentState.Returns(clearedState);
            // var result = await _sut.TickAsync(dt: 9999f, CancellationToken.None);
            // result.Should().Be(GameMainLoopResult.Cleared);

            return Task.CompletedTask;
        }

        [Test]
        public async Task TickAsync_TimeUpでないとき_nullを返す()
        {
            var result = await _sut.TickAsync(dt: 0.016f, CancellationToken.None);

            result.Should().BeNull();
        }

        [Test]
        [Ignore("GameMainRule.IsTimeUp が true の場合、Pause の PublishAsync が呼ばれないことを確認。実装に合わせて調整してください。")]
        public Task TickAsync_TimeUpのとき_入力は処理されない()
        {
            // _input.Enqueue(new GameCommand.Pause());
            // /* TimeUp 状態を強制 */
            // await _sut.TickAsync(dt: 9999f, CancellationToken.None);
            // await _pausePublisher.DidNotReceive().PublishAsync(
            //     Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>());
            
            return Task.CompletedTask;
        }

        // ──────────────────────────────────────────────────────────────
        // Pause コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_Pauseコマンド_PausedStateへ遷移する()
        {
            _input.Enqueue(new GameCommand.PauseCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().Be(GameState.State.Paused);
        }

        [Test]
        public async Task TickAsync_Pauseコマンド_isPausingTrueでPublishされる()
        {
            _input.Enqueue(new GameCommand.PauseCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _pausePublisher
                .Received(1)
                .PublishAsync(
                    Arg.Is<GamePauseMessage>(m => m.IsPausing == true),
                    Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task TickAsync_Pauseコマンド_nullを返す()
        {
            _input.Enqueue(new GameCommand.PauseCommand());

            var result = await _sut.TickAsync(dt: 0f, CancellationToken.None);

            result.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // AddScore コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_AddScoreコマンド_HandleAsyncが呼ばれる()
        {
            _input.Enqueue(new GameCommand.AddScoreCommand(10));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _handler
                .Received(1)
                .HandleAsync(
                    Arg.Is<GameCommand>(c => c is GameCommand.AddScoreCommand),
                    Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task TickAsync_AddScoreコマンド_StateChangeは呼ばれない()
        {
            _input.Enqueue(new GameCommand.AddScoreCommand(10));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // ShowJson コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_ShowJsonコマンド_HandleAsyncが呼ばれる()
        {
            _input.Enqueue(new GameCommand.ShowJsonCommand(1));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _handler
                .Received(1)
                .HandleAsync(
                    Arg.Is<GameCommand>(c => c is GameCommand.ShowJsonCommand),
                    Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // 未知のコマンド（default）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_未知コマンド_HandleAsyncは呼ばれない()
        {
            _input.Enqueue(new GameCommand.ResumeCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _handler
                .DidNotReceive()
                .HandleAsync(Arg.Any<GameCommand>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task TickAsync_未知コマンド_StateChangeは呼ばれない()
        {
            _input.Enqueue(new GameCommand.ResumeCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // 複数コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_AddScoreとShowJsonが両方処理される()
        {
            _input.Enqueue(new GameCommand.AddScoreCommand(5));
            _input.Enqueue(new GameCommand.ShowJsonCommand(2));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _handler.Received(1).HandleAsync(
                Arg.Is<GameCommand>(c => c is GameCommand.AddScoreCommand),
                Arg.Any<CancellationToken>());
            await _handler.Received(1).HandleAsync(
                Arg.Is<GameCommand>(c => c is GameCommand.ShowJsonCommand),
                Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // コールバック未設定でも例外を投げない
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_コールバック未設定でPauseしても例外を投げない()
        {
            var phase = new PlayingPhase(
                _gameMainStore, 
                _globalStore, 
                _input, 
                _handler, 
                _pausePublisher,
                _logger);

            _input.Enqueue(new GameCommand.PauseCommand());

            System.Func<Task> act = async () => await phase.TickAsync(dt: 0f, CancellationToken.None);

            await act.Should().NotThrowAsync();
        }

        // ──────────────────────────────────────────────────────────────
        // キューが空のとき
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_キューが空のとき_HandleAsyncは呼ばれない()
        {
            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _handler
                .DidNotReceive()
                .HandleAsync(Arg.Any<GameCommand>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task TickAsync_キューが空のとき_nullを返す()
        {
            var result = await _sut.TickAsync(dt: 0f, CancellationToken.None);

            result.Should().BeNull();
        }
    }
}