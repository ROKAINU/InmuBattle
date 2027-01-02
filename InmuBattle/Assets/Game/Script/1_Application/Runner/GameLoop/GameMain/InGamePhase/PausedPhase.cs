using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Application.Runner
{
    /// Paused フェーズ
    public class PausedPhase : IInGamePhase
    {
        private readonly AsyncCommandQueue<GameCommand> _input;
        private readonly IEventPublisher<GamePauseMessage> _gamePausePublisher;
        private Action<GameState.State> _onRequestStateChange;

        public PausedPhase(
            AsyncCommandQueue<GameCommand> input,
            IEventPublisher<GamePauseMessage> gamePausePublisher)
        {
            _input = input;
            _gamePausePublisher = gamePausePublisher;
        }

        public void SetStateChangeCallback(Action<GameState.State> callback)
        {
            _onRequestStateChange = callback;
        }

        public void OnEnter() { }
        public void OnExit() { }

        /// <summary>
        /// Pausedフェーズのロジックを実行する。入力の処理を行う。
        /// PausedPhase はタイマーを進めず、ゲームの状態を変化させない。
        /// </summary>
        /// <param name="dt">Delta Time</param>
        /// <param name="ct">CancellationToken</param>
        /// <returns></returns>
        public async Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct)
        {
            while (_input.TryDequeue(out var cmd))
            {
                switch (cmd)
                {
                    case GameCommand.ResumeCommand:
                        _onRequestStateChange?.Invoke(GameState.State.Playing);
                        await _gamePausePublisher.PublishAsync(
                            new GamePauseMessage(isPausing: false), ct);
                        return null;
                    case GameCommand.PauseCommand:
                        _onRequestStateChange?.Invoke(GameState.State.Playing);
                        await _gamePausePublisher.PublishAsync(new GamePauseMessage(isPausing: false), ct);
                        break;
                        
                    default:
                        break;
                }
            }

            return null; // 継続中
        }
    }
}