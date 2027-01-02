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
        private readonly AsyncCommandQueue<GameCommand> _input;
        private readonly ICommandHandler<GameCommand> _handler;
        private readonly IEventPublisher<GamePauseMessage> _gamePausePublisher;
        private readonly LoggerBase _logger;

        private Action<GameState.State> _onRequestStateChange;

        public PlayingPhase(
            IStore<GameMainState> gameMainStore,
            AsyncCommandQueue<GameCommand> input,
            ICommandHandler<GameCommand> handler,
            IEventPublisher<GamePauseMessage> gamePausePublisher,
            LoggerBase logger)
        {
            _gameMainStore = gameMainStore;
            _input = input;
            _handler = handler;
            _gamePausePublisher = gamePausePublisher;
            _logger = logger;
        }

        public void SetStateChangeCallback(Action<GameState.State> callback)
            => _onRequestStateChange = callback;

        // ポーズ解除でも呼ばれるので、ここで対戦を初期化しない
        public void OnEnter() { }
        public void OnExit() { }

        public async Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct)
        {
            while (_input.TryDequeue(out var cmd))
            {
                switch (cmd)
                {
                    case GameCommand.PauseCommand:
                        _onRequestStateChange?.Invoke(GameState.State.Paused);
                        await _gamePausePublisher.PublishAsync(new GamePauseMessage(isPausing: true), ct);
                        return null;

                    case GameCommand.PlayCardCommand:
                    case GameCommand.EndTurnCommand:
                    case GameCommand.SurrenderCommand:
                        var result = await _handler.HandleAsync(cmd, ct);
                        if (!result)
                            _logger.LogWarning($"Failed: {cmd.GetType().Name}");
                        break;
                }
            }

            // 勝者はリザルト側で GameMainState.Result を見て判定する
            if (_gameMainStore.CurrentState.Result != BattleResult.Playing)
                return GameMainLoopResult.ToResult;

            return null;
        }
    }
}