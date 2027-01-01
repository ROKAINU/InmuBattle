using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;

namespace Game.Application.Runner
{
    /// <summary>
    /// 両プレイヤーのカード使用とターン終了を処理する
    /// </summary>
    public sealed class BattleCommandProcessor : IGameCommandProcessor
    {
        private readonly IStore<GameMainState> _store;
        private readonly Random _random;

        public BattleCommandProcessor(IStore<GameMainState> store, Random random)
        {
            _store = store;
            _random = random;
        }

        public bool CanProcess(GameCommand command)
            => command is GameCommand.PlayCardCommand
                || command is GameCommand.EndTurnCommand;

        public UniTask<CommandResult> ProcessAsync(GameCommand command, CancellationToken token)
        {
            var state = _store.CurrentState;

            switch (command)
            {
                case GameCommand.PlayCardCommand play:
                    var index = GameActionRule.FindHandIndex(
                        state, play.Owner, play.CardInstanceId);

                    if (!CardGameRule.CanPlayCard(state, play.Owner, index))
                        break;

                    _store.Dispatch(GameMainStateReducer.PlayCard(
                        play.Owner, index, _random));

                    return UniTask.FromResult(CommandResult.Success);

                case GameCommand.EndTurnCommand end
                    when state.ActiveTurn == end.Owner:

                    _store.Dispatch(GameMainStateReducer.ChangeTurn(_random));

                    return UniTask.FromResult(CommandResult.Success);
            }

            return UniTask.FromResult(CommandResult.Fail(
                "今は実行できません。",
                CommandResultCode.InvalidArgument));
        }
    }
}