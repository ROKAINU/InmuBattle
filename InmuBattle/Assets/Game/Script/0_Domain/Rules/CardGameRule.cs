namespace Game.Domain
{
    public static class CardGameRule
    {
        public static bool CanDraw(GameMainState state, TurnOwner owner)
            => state.Result == BattleResult.Playing
               && state.ActiveTurn == owner
               && !GetSide(state, owner).Deck.IsEmpty;

        public static GameMainState Draw(GameMainState state, TurnOwner owner)
        {
            if (!CanDraw(state, owner))
                return state;

            var side = GetSide(state, owner);

            if (side.Deck.IsEmpty)
                return state;

            var top = side.Deck[side.Deck.Length - 1];

            var updated = side.With(
                deck: side.Deck.RemoveAt(side.Deck.Length - 1),
                hand: side.Hand.Add(top));

            return owner == TurnOwner.Player
                ? state.With(player: updated)
                : state.With(enemy: updated);
        }

        public static bool CanPlayCard(
            GameMainState state,
            TurnOwner owner,
            int handIndex)
        {
            if (state.Result != BattleResult.Playing)
                return false;

            if (state.ActiveTurn != owner)
                return false;

            var side = GetSide(state, owner);
            return handIndex >= 0 && handIndex < side.Hand.Length;
        }

        public static GameMainState PlayCard(
            GameMainState state,
            TurnOwner owner,
            int handIndex)
        {
            if (!CanPlayCard(state, owner, handIndex))
                return state;

            var side = GetSide(state, owner);
            var card = side.Hand[handIndex];

            var updatedSide = side.With(
                hand: side.Hand.RemoveAt(handIndex),
                field: side.Field.Add(card));

            var updatedTarget = ApplyDamage(
                owner == TurnOwner.Player ? state.Enemy : state.Player,
                card.Damage);

            if (owner == TurnOwner.Player)
            {
                state = state.With(player: updatedSide, enemy: updatedTarget);
            }
            else
            {
                state = state.With(player: updatedTarget, enemy: updatedSide);
            }

            return UpdateResult(state);
        }

        public static SideState ApplyDamage(SideState side, int damage)
            => side.With(health: side.Health.TakeDamage(damage));

        public static GameMainState ChangeTurn(GameMainState state)
        {
            if (state.Result != BattleResult.Playing)
                return state;

            var nextOwner =
                state.ActiveTurn == TurnOwner.Player
                    ? TurnOwner.Enemy
                    : TurnOwner.Player;

            var turnNumber =
                nextOwner == TurnOwner.Player
                    ? state.TurnNumber.Next()
                    : state.TurnNumber;

            return state.With(
                activeTurn: nextOwner,
                turnNumber: turnNumber);
        }

        public static bool IsDefeated(SideState side)
            => side.Health.Value <= 0;

        private static SideState GetSide(GameMainState state, TurnOwner owner)
            => owner == TurnOwner.Player ? state.Player : state.Enemy;

        private static GameMainState UpdateResult(GameMainState state)
        {
            if (IsDefeated(state.Enemy))
                return state.With(result: BattleResult.PlayerWon);

            if (IsDefeated(state.Player))
                return state.With(result: BattleResult.EnemyWon);

            return state;
        }
    }
}