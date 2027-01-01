using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public static class GameMainStateReducer
    {
        public static Func<GameMainState, GameMainState> Initialize()
            => _ => GameMainState.Default;

        public static Func<GameMainState, GameMainState> StartBattle(
            ImmutableArray<Card> playerDeck,
            ImmutableArray<Card> enemyDeck,
            SkillType playerSkill,
            SkillType enemySkill,
            Random random)
            => _ =>
            {
                var state = GameMainState.Default;
                state = state.With(
                    player: state.Player.With(deck: playerDeck),
                    enemy: state.Enemy.With(deck: enemyDeck));

                return CardGameRule.StartBattle(state, playerSkill, enemySkill, random);
            };

        public static Func<GameMainState, GameMainState> PlayCard(
            TurnOwner owner, int handIndex, Random random)
            => state => CardGameRule.PlayCard(state, owner, handIndex, random);

        public static Func<GameMainState, GameMainState> ChangeTurn(Random random)
            => state => CardGameRule.ChangeTurn(state, random);
    }
}