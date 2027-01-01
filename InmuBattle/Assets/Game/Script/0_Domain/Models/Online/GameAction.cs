using System;

namespace Game.Domain
{
    public enum GameActionType
    {
        PlayCard,
        EndTurn
    }

    public readonly struct GameAction
    {
        public GameActionType Type { get; }
        public TurnOwner Actor { get; }
        public int CardInstanceId { get; }

        private GameAction(GameActionType type, TurnOwner actor, int cardInstanceId)
        {
            Type = type;
            Actor = actor;
            CardInstanceId = cardInstanceId;
        }

        public static GameAction PlayCard(TurnOwner actor, int cardInstanceId)
            => new GameAction(GameActionType.PlayCard, actor, cardInstanceId);

        public static GameAction EndTurn(TurnOwner actor)
            => new GameAction(GameActionType.EndTurn, actor, 0);
    }

    public static class GameActionRule
    {
        public static bool TryApply(
            GameMainState state, GameAction action, Random random,
            out GameMainState next)
        {
            next = state;

            if (state.Result != BattleResult.Playing
                || action.Actor != state.ActiveTurn)
                return false;

            switch (action.Type)
            {
                case GameActionType.EndTurn:
                    next = CardGameRule.ChangeTurn(state, random);
                    return true;

                case GameActionType.PlayCard:
                    var index = FindHandIndex(state, action.Actor, action.CardInstanceId);
                    if (index < 0)
                        return false;
                    if (!CardGameRule.CanPlayCard(state, action.Actor, index))
                        return false;

                    next = CardGameRule.PlayCard(state, action.Actor, index, random);
                    return true;

                default:
                    return false;
            }
        }

        public static int FindHandIndex(
            GameMainState state, TurnOwner owner, int cardInstanceId)
        {
            var hand = owner == TurnOwner.Player
                ? state.Player.Hand
                : state.Enemy.Hand;

            for (var i = 0; i < hand.Length; i++)
                if (hand[i].InstanceId == cardInstanceId)
                    return i;

            return -1;
        }
    }
}