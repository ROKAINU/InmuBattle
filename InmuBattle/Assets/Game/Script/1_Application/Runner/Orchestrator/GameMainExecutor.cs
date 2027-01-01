using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Application.Runner
{
    /// <summary>
    /// ゲームのメインループを実行するクラス。
    /// </summary>
    public sealed class GameMainExecutor
    {
        private readonly IStore<GameGlobalState> _globalStore;
        private readonly IStore<GameMainState> _gameMainStore;
        private readonly IGameLoop<GameMainLoopResult> _gameMainLoop;
        private readonly ICommandEmitter _inputEmitter;
        private readonly ISaveService _saveService;
        private readonly ISaveDataApplier _saveDataApplier;
        private readonly IEventPublisher<GameStartedMessage> _gameStartedPublisher;
        private readonly IEventPublisher<GameFinishedMessage> _gameFinishedPublisher;
        private readonly Random _random;
        private readonly LoggerBase _logger;

        private readonly MatchSetUp _matchSetUp;

        public GameMainExecutor(
            IStore<GameGlobalState> globalStore,
            IStore<GameMainState> gameMainStore,
            IGameLoop<GameMainLoopResult> gameMainLoop,
            ICommandEmitter inputEmitter,
            ISaveService saveService,
            ISaveDataApplier saveDataApplier,
            IEventPublisher<GameStartedMessage> gameStartedPublisher,
            IEventPublisher<GameFinishedMessage> gameFinishedPublisher,
            Random random,
            LoggerBase logger,
            MatchSetUp matchSetUp)
        {
            _globalStore = globalStore;
            _gameMainStore = gameMainStore;
            _gameMainLoop = gameMainLoop;
            _inputEmitter = inputEmitter;
            _saveService = saveService;
            _saveDataApplier = saveDataApplier;
            _gameStartedPublisher = gameStartedPublisher;
            _gameFinishedPublisher = gameFinishedPublisher;
            _random = random;
            _logger = logger;

            _matchSetUp = matchSetUp;
        }

        public async UniTask ExecuteAsync(CancellationToken ct)
        {
            try
            {
                // セットアップ
                var saveData = await _saveService.LoadGameDataAsync(ct).AsUniTask();
                await _saveDataApplier.ApplyGameDataToStoresAsync(saveData);
                _globalStore.Dispatch(GameGlobalStateReducer.ClearScore());

                // デッキ確定
                var playerDeck = _matchSetUp.Player.CreateDeck(1);
                var enemyDeck = _matchSetUp.Enemy.CreateDeck(playerDeck.Length + 1);

                _gameMainStore.Dispatch(GameMainStateReducer.StartBattle(
                    playerDeck, enemyDeck,
                    _matchSetUp.Player.Skill, _matchSetUp.Enemy.Skill,
                    _random));

                // 開始演出
                await _gameStartedPublisher.PublishAsync(new GameStartedMessage(), ct).AsUniTask();

                // 演出中の入力を拾わないよう、ここで有効化
                _inputEmitter.Enable();

                GameMainLoopResult result = await _gameMainLoop.RunAsync(ct);

                await _saveService.SaveGameDataAsync(
                    GameSaveData.FromGlobalState(_globalStore.CurrentState), ct).AsUniTask();

                await _gameFinishedPublisher.PublishAsync(
                    new GameFinishedMessage(result), ct).AsUniTask();
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug("GameMainExecutor was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogException(ex, "An error occurred during GameMainExecutor execution.");
            }
            finally
            {
                _inputEmitter.Disable();
            }
        }
    }
}