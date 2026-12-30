#nullable enable
using System;
using System.Collections.Generic;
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
using NSubstitute.ExceptionExtensions;
using NUnit.Framework;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class GameMainExecutorTests
    {
        // ──────────────────────────────────────────
        // フィクスチャ
        // ──────────────────────────────────────────

        private IStore<GameGlobalState>              _globalStore = null!;
        private IGameLoop<GameMainLoopResult>        _gameMainLoop = null!;
        private ICommandEmitter                      _inputEmitter = null!;
        private ISaveService                         _saveService = null!;
        private ISaveDataApplier                     _saveDataApplier = null!;
        private IEventPublisher<GameStartedMessage>  _gameStartedPublisher = null!;
        private IEventPublisher<GameFinishedMessage> _gameFinishedPublisher = null!;
        private LoggerBase                           _logger = null!;
        private GameMainExecutor                     _sut = null!;

        [SetUp]
        public void SetUp()
        {
            _globalStore           = Substitute.For<IStore<GameGlobalState>>();
            _gameMainLoop          = Substitute.For<IGameLoop<GameMainLoopResult>>();
            _inputEmitter          = Substitute.For<ICommandEmitter>();
            _saveService           = Substitute.For<ISaveService>();
            _saveDataApplier       = Substitute.For<ISaveDataApplier>();
            _gameStartedPublisher  = Substitute.For<IEventPublisher<GameStartedMessage>>();
            _gameFinishedPublisher = Substitute.For<IEventPublisher<GameFinishedMessage>>();
            _logger                = Substitute.For<LoggerBase>();

            _globalStore.CurrentState.Returns(GameGlobalState.Default);

            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(GameSaveData.Default()));
            _saveService
                .SaveGameDataAsync(Arg.Any<GameSaveData>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            _saveDataApplier
                .ApplyGameDataToStoresAsync(Arg.Any<GameSaveData>())
                .Returns(Task.CompletedTask);
            _gameStartedPublisher
                .PublishAsync(Arg.Any<GameStartedMessage>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            _gameFinishedPublisher
                .PublishAsync(Arg.Any<GameFinishedMessage>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            _gameMainLoop
                .RunAsync(Arg.Any<CancellationToken>())
                .Returns(UniTask.FromResult(GameMainLoopResult.Cleared));

            _sut = Build();
        }

        private GameMainExecutor Build() => new(
            _globalStore, _gameMainLoop, _inputEmitter,
            _saveService, _saveDataApplier,
            _gameStartedPublisher, _gameFinishedPublisher, _logger);

        // ──────────────────────────────────────────────────────────────
        // 正常系：実行順序
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_正常系_Enable_Load_Apply_Dispatch_Start_Run_Save_Finish_Disableの順()
        {
            var log = new List<string>();

            _inputEmitter.When(x => x.Enable()) .Do(_ => log.Add("Enable"));
            _inputEmitter.When(x => x.Disable()).Do(_ => log.Add("Disable"));

            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .Returns(_ => { log.Add("Load"); return GameSaveData.Default(); });
            _saveDataApplier
                .ApplyGameDataToStoresAsync(Arg.Any<GameSaveData>())
                .Returns(_ => { log.Add("Apply"); return Task.CompletedTask; });

            // ✅ 3引数版に修正
            _globalStore
                .When(x => x.Dispatch(
                    Arg.Any<Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>()))
                .Do(_ => log.Add("Dispatch"));

            _gameStartedPublisher
                .PublishAsync(Arg.Any<GameStartedMessage>(), Arg.Any<CancellationToken>())
                .Returns(_ => { log.Add("Start"); return Task.CompletedTask; });
            _gameMainLoop
                .RunAsync(Arg.Any<CancellationToken>())
                .Returns(_ => { log.Add("Run"); return UniTask.FromResult(GameMainLoopResult.Cleared); });
            _saveService
                .SaveGameDataAsync(Arg.Any<GameSaveData>(), Arg.Any<CancellationToken>())
                .Returns(_ => { log.Add("Save"); return Task.CompletedTask; });
            _gameFinishedPublisher
                .PublishAsync(Arg.Any<GameFinishedMessage>(), Arg.Any<CancellationToken>())
                .Returns(_ => { log.Add("Finish"); return Task.CompletedTask; });

            await Build().ExecuteAsync(CancellationToken.None);

            log.Should().Equal(
                "Enable", "Load", "Apply", "Dispatch",
                "Start", "Run", "Save", "Finish", "Disable");
        }

        // ──────────────────────────────────────────────────────────────
        // 正常系：各ステップ個別検証
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_Enableが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            _inputEmitter.Received(1).Enable();
        }

        [Test]
        public async Task ExecuteAsync_LoadGameDataAsyncが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            await _saveService.Received(1)
                .LoadGameDataAsync(Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_ApplyGameDataToStoresAsyncが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            await _saveDataApplier.Received(1)
                .ApplyGameDataToStoresAsync(Arg.Any<GameSaveData>());
        }

        [Test]
        public async Task ExecuteAsync_ClearScoreがDispatchされる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);

            // ✅ 3引数版に修正
            _globalStore.Received(1)
                .Dispatch(
                    Arg.Any<Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());
        }

        [Test]
        public async Task ExecuteAsync_GameStartedMessageがPublishされる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            await _gameStartedPublisher.Received(1)
                .PublishAsync(Arg.Any<GameStartedMessage>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_RunAsyncが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            await _gameMainLoop.Received(1)
                .RunAsync(Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_SaveGameDataAsyncが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            await _saveService.Received(1)
                .SaveGameDataAsync(Arg.Any<GameSaveData>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_GameFinishedMessageにLoopResultが含まれる()
        {
            _gameMainLoop
                .RunAsync(Arg.Any<CancellationToken>())
                .Returns(UniTask.FromResult(GameMainLoopResult.Cleared));

            await _sut.ExecuteAsync(CancellationToken.None);

            await _gameFinishedPublisher.Received(1)
                .PublishAsync(
                    Arg.Is<GameFinishedMessage>(m => m.Result == GameMainLoopResult.Cleared),
                    Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_Disableが呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None);
            _inputEmitter.Received(1).Disable();
        }

        // ──────────────────────────────────────────────────────────────
        // キャンセル
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_OperationCanceled_Disableだけ呼ばれる()
        {
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(new OperationCanceledException());

            await _sut.ExecuteAsync(CancellationToken.None);

            _inputEmitter.Received(1).Disable();
            await _gameFinishedPublisher
                .DidNotReceive()
                .PublishAsync(Arg.Any<GameFinishedMessage>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_OperationCanceled_LogExceptionは呼ばれない()
        {
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(new OperationCanceledException());

            await _sut.ExecuteAsync(CancellationToken.None);

            _logger.DidNotReceive().LogException(Arg.Any<Exception>(), Arg.Any<string>());
        }

        [Test]
        public async Task ExecuteAsync_OperationCanceled_例外が外に漏れない()
        {
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(new OperationCanceledException());

            Func<Task> act = () => _sut.ExecuteAsync(CancellationToken.None).AsTask();
            await act.Should().NotThrowAsync();
        }

        // ──────────────────────────────────────────────────────────────
        // 例外
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_Exception_LogExceptionが呼ばれる()
        {
            var ex = new Exception("fatal");
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(ex);

            await _sut.ExecuteAsync(CancellationToken.None);

            _logger.Received(1).LogException(ex, Arg.Any<string>());
        }

        [Test]
        public async Task ExecuteAsync_Exception_Disableが呼ばれる()
        {
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(new Exception("fatal"));

            await _sut.ExecuteAsync(CancellationToken.None);

            _inputEmitter.Received(1).Disable();
        }

        [Test]
        public async Task ExecuteAsync_Exception_例外が外に漏れない()
        {
            _saveService
                .LoadGameDataAsync(Arg.Any<CancellationToken>())
                .ThrowsAsync(new Exception("fatal"));

            Func<Task> act = () => _sut.ExecuteAsync(CancellationToken.None).AsTask();
            await act.Should().NotThrowAsync();
        }
    }
}