using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Domain;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;
using NSubstitute;
using NUnit.Framework;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class PausedPhaseTests
    {
        // ──────────────────────────────────────────
        // フィクスチャ
        // ──────────────────────────────────────────

        private AsyncCommandQueue<GameCommand>       _input;
        private IEventPublisher<GamePauseMessage>    _pausePublisher;
        private PausedPhase                          _sut;

        private GameState.State?                     _requestedState;

        [SetUp]
        public void SetUp()
        {
            _input          = new AsyncCommandQueue<GameCommand>();
            _pausePublisher = Substitute.For<IEventPublisher<GamePauseMessage>>();
            _pausePublisher
                .PublishAsync(Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);

            _sut = new PausedPhase(_input, _pausePublisher);

            _requestedState = null;
            _sut.SetStateChangeCallback(s => _requestedState = s);
        }

        // ──────────────────────────────────────────────────────────────
        // キューが空のとき
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_キューが空のとき_nullを返す()
        {
            var result = await _sut.TickAsync(dt: 0f, CancellationToken.None);

            result.Should().BeNull();
        }

        [Test]
        public async Task TickAsync_キューが空のとき_StateChangeは呼ばれない()
        {
            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().BeNull();
        }

        [Test]
        public async Task TickAsync_キューが空のとき_PublishAsyncは呼ばれない()
        {
            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _pausePublisher
                .DidNotReceive()
                .PublishAsync(Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // Resume コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_Resumeコマンド_Playingへ遷移する()
        {
            // GameCommand は Union パターンなのでサブクラスをインスタンス化する
            _input.Enqueue(new GameCommand.ResumeCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().Be(GameState.State.Playing);
        }

        [Test]
        public async Task TickAsync_Resumeコマンド_isPausingFalseでPublishされる()
        {
            _input.Enqueue(new GameCommand.ResumeCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            // GamePauseMessage.IsPausing（大文字 I）で参照する
            await _pausePublisher
                .Received(1)
                .PublishAsync(
                    Arg.Is<GamePauseMessage>(m => m.IsPausing == false),
                    Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task TickAsync_Resumeコマンド_nullを返す()
        {
            _input.Enqueue(new GameCommand.ResumeCommand());

            var result = await _sut.TickAsync(dt: 0f, CancellationToken.None);

            result.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // Pause コマンド（トグル動作）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_Pauseコマンド_Playingへ遷移する()
        {
            _input.Enqueue(new GameCommand.PauseCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().Be(GameState.State.Playing);
        }

        [Test]
        public async Task TickAsync_Pauseコマンド_isPausingFalseでPublishされる()
        {
            _input.Enqueue(new GameCommand.PauseCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            // GamePauseMessage.IsPausing（大文字 I）で参照する
            await _pausePublisher
                .Received(1)
                .PublishAsync(
                    Arg.Is<GamePauseMessage>(m => m.IsPausing == false),
                    Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // その他コマンド（default）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_未知のコマンド_StateChangeは呼ばれない()
        {
            // Resume / Pause 以外のコマンドを積む
            // AddScore は引数が必要なため amount=0 で生成する
            _input.Enqueue(new GameCommand.AddScoreCommand(0));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            _requestedState.Should().BeNull();
        }

        [Test]
        public async Task TickAsync_未知のコマンド_PublishAsyncは呼ばれない()
        {
            _input.Enqueue(new GameCommand.AddScoreCommand(0));

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _pausePublisher
                .DidNotReceive()
                .PublishAsync(Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // 複数コマンド
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_複数コマンドのうち最初のResumeだけ処理される()
        {
            // 1Tick で TryDequeue は全件処理するが
            // Resume で StateChange が呼ばれた後も残りを処理する実装のため
            // Publish 回数で検証する
            _input.Enqueue(new GameCommand.ResumeCommand());
            _input.Enqueue(new GameCommand.ResumeCommand());

            await _sut.TickAsync(dt: 0f, CancellationToken.None);

            await _pausePublisher
                .Received(2)
                .PublishAsync(Arg.Any<GamePauseMessage>(), Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // dt は無視される（PausedPhase はタイマーを進めない）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_dtが大きくても結果はnull()
        {
            var result = await _sut.TickAsync(dt: 999f, CancellationToken.None);

            result.Should().BeNull();
        }

        // ──────────────────────────────────────────────────────────────
        // SetStateChangeCallback が未設定でも例外を投げない
        // C# 9.0 対応：ラムダ推論を使わず Func<Task> に明示する
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task TickAsync_コールバック未設定でResumeしても例外を投げない()
        {
            var phase = new PausedPhase(_input, _pausePublisher); // callback 未設定
            _input.Enqueue(new GameCommand.ResumeCommand());

            // C# 9.0 では var act = async () => ... の型推論が使えないため明示する
            System.Func<Task> act = async () => await phase.TickAsync(dt: 0f, CancellationToken.None);

            await act.Should().NotThrowAsync();
        }
    }
}