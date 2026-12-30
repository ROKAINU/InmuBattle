using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;

namespace Game.Application.Runner
{
    public sealed class GameMainLoop : IGameLoop<GameMainLoopResult>
    {
        private readonly PlayingPhase _playingPhase;
        private readonly PausedPhase _pausedPhase;

        private readonly IGameTime _time;
        
        private readonly GameState _currentState;
        private IInGamePhase _currentPhase;

        private GameState.State? _pendingState;

        public GameMainLoop(
            PlayingPhase playingPhase,
            PausedPhase pausedPhase,
            IGameTime time,
            GameState initialState)
        {
            _playingPhase = playingPhase;
            _pausedPhase = pausedPhase;
            _time = time;
            _currentState = initialState;

            // フェーズからは遷移要求を通知させる（直接 ChangeState を呼ばせない）
            _playingPhase.SetStateChangeCallback(newState => RequestStateChange(newState));
            _pausedPhase.SetStateChangeCallback(newState => RequestStateChange(newState));

            // 初期状態はループ開始前に反映しておく
            ChangePhase(_currentState.CurrentState);
        }

        // フェーズから呼ばれる遷移要求（保留するだけ）
        private void RequestStateChange(GameState.State next)
            => _pendingState = next;

        // 保留中の遷移を同期的に確定する（GameState と _currentPhase を同一処理で揃える）
        private void ApplyPendingState()
        {
            if (_pendingState is not GameState.State next) return;

            _pendingState = null;

            // 1) GameState を切り替える（内部で OnStateEntered 等のイベントが発火する）
            if (!_currentState.ChangeState(next))
                return;

            // 2) 実行中のフェーズも切り替えて OnExit/OnEnter を行う
            ChangePhase(next);
        }

        private void ChangePhase(GameState.State state)
        {
            _currentPhase?.OnExit();

            _currentPhase = state switch
            {
                GameState.State.Playing => _playingPhase,
                GameState.State.Paused => _pausedPhase,
                _ => throw new InvalidOperationException($"Unknown state: {state}")
            };

            _currentPhase.OnEnter();
        }

        public async UniTask<GameMainLoopResult> RunAsync(CancellationToken ct)
        {
            while (true)
            {
                if (ct.IsCancellationRequested) return GameMainLoopResult.Canceled;

                await UniTask.Yield(PlayerLoopTiming.Update, ct);

                // Tick 実行中にフェーズは遷移要求を発行できるが、ここでは保留されるだけ
                var result = await _currentPhase.TickAsync(_time.DeltaTime, ct).AsUniTask();

                // ① Tick の結果による終了判定を最優先で行う（終了するなら pending は適用しない）
                if (result.HasValue)
                    return result.Value;

                // ② 継続するならここで保留中の遷移を確定する（GameState と _currentPhase を揃える）
                ApplyPendingState();
            }
        }
    }
}