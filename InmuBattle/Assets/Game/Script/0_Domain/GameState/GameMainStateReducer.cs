using System;

namespace Game.Domain
{
    public static class GameMainStateReducer
    {
        public static Func<GameMainState, GameMainState> Initialize() => _ => GameMainState.Default;
        
        public static Func<GameMainState, GameMainState> Draw(TurnOwner owner)
            => state => CardGameRule.Draw(state, owner);

        public static Func<GameMainState, GameMainState> PlayCard(
            TurnOwner owner,
            int handIndex)
            => state => CardGameRule.PlayCard(state, owner, handIndex);

        public static Func<GameMainState, GameMainState> ChangeTurn()
            => state => CardGameRule.ChangeTurn(state);
    }
}