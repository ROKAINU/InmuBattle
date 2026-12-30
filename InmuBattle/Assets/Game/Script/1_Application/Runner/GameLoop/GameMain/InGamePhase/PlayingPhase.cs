using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Domain;
using Game.Application;
using Game.Application.Contracts;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Application.Runner
{
    /// Playing フェーズ
    public class PlayingPhase : IInGamePhase
    {
        private readonly IStore<GameMainState> _gameMainStore;
        private readonly IStore<GameGlobalState> _globalStore;
        private readonly AsyncCommandQueue<GameCommand> _input;
        private readonly ICommandHandler<GameCommand> _handler;
        private readonly IEventPublisher<GamePauseMessage> _gamePausePublisher;
        private readonly LoggerBase _logger;
        
        // 状態遷移コールバック
        private Action<GameState.State> _onRequestStateChange;

        public PlayingPhase(
            IStore<GameMainState> gameMainStore,
            IStore<GameGlobalState> globalStore,
            AsyncCommandQueue<GameCommand> input,
            ICommandHandler<GameCommand> handler,
            IEventPublisher<GamePauseMessage> gamePausePublisher,
            LoggerBase logger)
        {
            _gameMainStore = gameMainStore;
            _globalStore = globalStore;
            _input = input;
            _handler = handler;
            _gamePausePublisher = gamePausePublisher;
            _logger = logger;
        }

        public void SetStateChangeCallback(Action<GameState.State> callback)
        {
            _onRequestStateChange = callback;
        }

        public void OnEnter() { }
        public void OnExit() { }

        /// <summary>
        /// Playingフェーズのロジックを実行する。時間の減少、終了条件の判定、入力の処理を行う。
        /// </summary>
        /// <param name="dt">Delta Time</param>
        /// <param name="ct">CancellationToken</param>
        /// <returns></returns>
        public async Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct)
        {
            CommandResult result; // resultは必ず更新されることが保証されているため値を持たせていなくても問題はない

            // 時間減少
            _gameMainStore.Dispatch(GameMainStateReducer.DecreaseRemainingTime(dt));

            // 終了条件
            if (GameMainRule.IsTimeUp(_gameMainStore.CurrentState))
                return GameMainLoopResult.Cleared;

            // 入力読み取り
            // キューの中身が空になるまで全部処理するコードであるため二十ループにはならない
            while (_input.TryDequeue(out var cmd))
            {
                switch (cmd)
                {
                    case GameCommand.PauseCommand:
                        _onRequestStateChange?.Invoke(GameState.State.Paused);
                        await _gamePausePublisher.PublishAsync(new GamePauseMessage(isPausing: true), ct);
                        break;
                        
                    case GameCommand.AddScoreCommand:
                        await _handler.HandleAsync(cmd, ct);
                        break;

                    case GameCommand.ShowJsonCommand:
                        result = await _handler.HandleAsync(cmd, ct);
                        if (!result)
                            _logger.LogWarning("Failed ShowJson");
                        break;
                        
                    default:
                        break;
                }
            }

            return null; // 継続中
        }
    }
}