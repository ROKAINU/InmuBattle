using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public static class CardGameRule
    {
        public const int EnergyPerTurn = 2;
        public const int CardsDrawnPerTurn = 5;

        public static bool CanDraw(GameMainState state, TurnOwner owner)
        {
            if (state.Result != BattleResult.Playing 
                || state.ActiveTurn != owner)
                return false;

            var side = GetSide(state, owner);
            return !side.Deck.IsEmpty || !side.DiscardPile.IsEmpty;
        }

        // 既存の1枚ドロー呼び出し用。
        public static GameMainState Draw(GameMainState state, TurnOwner owner)
            => Draw(state, owner, 1, new Random());

        public static GameMainState Draw(
            GameMainState state,
            TurnOwner owner,
            int count,
            Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            return DrawCards(state, owner, count, random);
        }

        // 山札をセットした後、戦闘開始時に一度だけ呼び出す。
        // 初期エナジーは GameMainState 側で設定済みの値を使う。
        public static GameMainState StartBattle(
            GameMainState state,
            Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (state.Result != BattleResult.Playing)
                return state;

            // Playerが先攻で2、Enemyが後攻で3。
            // Playerの初回ターンは開始済みとして、次回から通常の+2を適用する。
            state = state.With(
                player: state.Player.With(
                    energy: new Energy(2),
                    pendingEnergyGain: 0,
                    hasStartedTurn: true),
                enemy: state.Enemy.With(
                    energy: new Energy(3),
                    pendingEnergyGain: 0,
                    hasStartedTurn: false),
                activeTurn: TurnOwner.Player);

            return DrawCards(
                state,
                TurnOwner.Player,
                CardsDrawnPerTurn,
                random);
        }

        public static bool CanPlayCard(
            GameMainState state,
            TurnOwner owner,
            int handIndex)
        {
            if (state.Result != BattleResult.Playing || state.ActiveTurn != owner)
                return false;

            var side = GetSide(state, owner);

            return handIndex >= 0
                   && handIndex < side.Hand.Length
                   && side.Energy.CanAfford(side.Hand[handIndex].Definition.Cost);
        }

        public static GameMainState PlayCard(
            GameMainState state,
            TurnOwner owner,
            int handIndex)
            => PlayCard(state, owner, handIndex, new Random());

        public static GameMainState PlayCard(
            GameMainState state,
            TurnOwner owner,
            int handIndex,
            Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (!CanPlayCard(state, owner, handIndex))
                return state;

            var side = GetSide(state, owner);
            var card = side.Hand[handIndex];

            if (!side.Energy.TrySpend(card.Definition.Cost, out var remainingEnergy))
                return state;

            // 1. 手札からカードを取り除き、コストを支払う。
            // この時点では捨て札・除外には移動させない。
            var updatedSide = side.With(
                energy: remainingEnergy,
                hand: side.Hand.RemoveAt(handIndex));

            state = SetSide(state, owner, updatedSide);

            // 2. カードの効果を処理する。
            foreach (var effect in card.Definition.Effects)
                state = ApplyEffect(state, owner, effect, random);

            // 3. 効果処理後のSideStateを取得する。
            // 効果によってSideStateが更新されている可能性があるため、
            // 最初に取得したsideをそのまま使わない。
            side = GetSide(state, owner);

            // 4. 最後にカードを捨て札または除外へ移動する。
            side = card.Definition.ExhaustOnPlay
                ? side.With(exhaustPile: side.ExhaustPile.Add(card))
                : side.With(discardPile: side.DiscardPile.Add(card));

            state = SetSide(state, owner, side);

            return UpdateResult(state);
        }

        // 現在の手番側の被攻撃を解決してから次の手番へ進める。
        public static GameMainState ChangeTurn(GameMainState state)
            => ChangeTurn(state, new Random());

        public static GameMainState ChangeTurn(
            GameMainState state,
            Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (state.Result != BattleResult.Playing)
                return state;

            var endingOwner = state.ActiveTurn;
            var endingSide = GetSide(state, endingOwner);
            var damage = Math.Max(0, endingSide.Attacked - endingSide.Blocked);

            // 未使用手札は捨て札へ。攻撃・防御値とエナジーはターン終了で消える。
            endingSide = endingSide.With(
                health: endingSide.Health.TakeDamage(damage),
                energy: new Energy(0),
                hand: ImmutableArray<Card>.Empty,
                discardPile: endingSide.DiscardPile.AddRange(endingSide.Hand),
                attacked: 0,
                blocked: 0);

            state = SetSide(state, endingOwner, endingSide);
            state = UpdateResult(state);

            if (state.Result != BattleResult.Playing)
                return state;

            var nextOwner = endingOwner == TurnOwner.Player
                ? TurnOwner.Enemy
                : TurnOwner.Player;

            var turnNumber = nextOwner == TurnOwner.Player
                ? state.TurnNumber.Next()
                : state.TurnNumber;

            var nextSide = GetSide(state, nextOwner);

            // 初回だけ GameMainState に設定された先攻2／後攻3を維持。
            // 以降は毎ターン2に、カード効果で予約された分を加える。
            var startingEnergy = nextSide.HasStartedTurn
                ? checked(EnergyPerTurn + nextSide.PendingEnergyGain)
                : nextSide.Energy.Value;

            nextSide = nextSide.With(
                energy: new Energy(startingEnergy),
                pendingEnergyGain: 0,
                hasStartedTurn: true);

            state = SetSide(state, nextOwner, nextSide);
            state = state.With(
                activeTurn: nextOwner,
                turnNumber: turnNumber);

            return DrawCards(
                state,
                nextOwner,
                CardsDrawnPerTurn,
                random);
        }

        public static SideState ApplyDamage(SideState side, int damage)
            => side.With(health: side.Health.TakeDamage(damage));

        public static bool IsDefeated(SideState side)
            => side.Health.Value <= 0;

        private static GameMainState DrawCards(
            GameMainState state,
            TurnOwner owner,
            int count,
            Random random)
        {
            if (count <= 0
                || state.Result != BattleResult.Playing
                || state.ActiveTurn != owner)
            {
                return state;
            }

            for (var i = 0; i < count; i++)
            {
                var side = GetSide(state, owner);

                // 山札が空になった場合だけ、捨て札をシャッフルして戻す。
                if (side.Deck.IsEmpty)
                {
                    if (side.DiscardPile.IsEmpty)
                        break;

                    side = side.With(
                        deck: Shuffle(side.DiscardPile, random),
                        discardPile: ImmutableArray<Card>.Empty);

                    state = SetSide(state, owner, side);
                }

                // 山札の末尾を一番上として、順番に引く。
                var top = side.Deck[side.Deck.Length - 1];

                side = side.With(
                    deck: side.Deck.RemoveAt(side.Deck.Length - 1),
                    hand: side.Hand.Add(top));

                state = SetSide(state, owner, side);
            }

            return state;
        }

        private static ImmutableArray<Card> Shuffle(
            ImmutableArray<Card> cards,
            Random random)
        {
            var shuffled = cards.ToBuilder();

            for (var i = shuffled.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                var temporary = shuffled[i];
                shuffled[i] = shuffled[j];
                shuffled[j] = temporary;
            }

            return shuffled.ToImmutable();
        }

        private static GameMainState ApplyEffect(
            GameMainState state,
            TurnOwner sourceOwner,
            CardEffect effect,
            Random random)
        {
            switch (effect.Target)
            {
                case CardTarget.Self:
                    return ApplyEffectToSide(state, sourceOwner, effect, random);

                case CardTarget.Opponent:
                    return ApplyEffectToSide(
                        state,
                        GetOpponent(sourceOwner),
                        effect,
                        random);

                case CardTarget.Both:
                    state = ApplyEffectToSide(state, sourceOwner, effect, random);
                    return ApplyEffectToSide(
                        state,
                        GetOpponent(sourceOwner),
                        effect,
                        random);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(effect),
                        effect.Target,
                        "Unknown card effect target.");
            }
        }

        private static GameMainState ApplyEffectToSide(
            GameMainState state,
            TurnOwner targetOwner,
            CardEffect effect,
            Random random)
        {
            var side = GetSide(state, targetOwner);

            switch (effect.Type)
            {
                case CardEffectType.QueueAttack:
                    side = side.With(
                        attacked: checked(side.Attacked + effect.Amount));
                    return SetSide(state, targetOwner, side);

                case CardEffectType.GainBlock:
                    side = side.With(
                        blocked: checked(side.Blocked + effect.Amount));
                    return SetSide(state, targetOwner, side);

                case CardEffectType.GainEnergyNextTurn:
                    side = side.With(
                        pendingEnergyGain: checked(
                            side.PendingEnergyGain + effect.Amount));
                    return SetSide(state, targetOwner, side);

                case CardEffectType.DrawCards:
                    return DrawCards(state, targetOwner, effect.Amount, random);

                case CardEffectType.ApplyStatus:
                    throw new NotSupportedException(
                        "ApplyStatus card effects are not implemented yet.");

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(effect),
                        effect.Type,
                        "Unknown card effect type.");
            }
        }

        private static TurnOwner GetOpponent(TurnOwner owner)
            => owner == TurnOwner.Player ? TurnOwner.Enemy : TurnOwner.Player;

        private static SideState GetSide(GameMainState state, TurnOwner owner)
            => owner == TurnOwner.Player ? state.Player : state.Enemy;

        private static GameMainState SetSide(
            GameMainState state,
            TurnOwner owner,
            SideState side)
            => owner == TurnOwner.Player
                ? state.With(player: side)
                : state.With(enemy: side);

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