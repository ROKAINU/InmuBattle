using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public static class CardGameRule
    {
        public static int EnergyPerTurn => GameData.Current.rules.energyPerTurn;
        public static int CardsDrawnPerTurn => GameData.Current.rules.drawPerTurn;
        public static int MaxHandSize => GameData.Current.rules.maxHand;
        public static int MaxHealth => GameData.Current.rules.startHp;

        public static bool CanDraw(GameMainState state, TurnOwner owner)
        {
            if (state.Result != BattleResult.Playing
                || state.ActiveTurn != owner)
                return false;

            var side = GetSide(state, owner);

            return side.Hand.Length < MaxHandSize
                && (!side.Deck.IsEmpty || !side.DiscardPile.IsEmpty);
        }

        // 既存の1枚ドロー呼び出し用。
        public static GameMainState Draw(GameMainState state, TurnOwner owner)
            => Draw(state, owner, 1, new Random());

        public static GameMainState Draw(
            GameMainState state, TurnOwner owner, int count, Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            return DrawCards(state, owner, count, random);
        }

        // 山札をセットした後、戦闘開始時に一度だけ呼び出す。
        public static GameMainState StartBattle(
            GameMainState state,
            SkillType playerSkill,
            SkillType enemySkill,
            Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (state.Result != BattleResult.Playing)
                return state;

            // Playerが先攻で2、Enemyが後攻で3。
            state = state.With(
                player: state.Player.With(
                    health: new Health(GameData.Current.rules.startHp),
                    deck: Shuffle(state.Player.Deck, random),
                    energy: new Energy(GameData.Current.rules.firstEnergy),
                    pendingEnergyGain: 0,
                    hasStartedTurn: true),
                enemy: state.Enemy.With(
                    health: new Health(GameData.Current.rules.startHp),
                    deck: Shuffle(state.Enemy.Deck, random),
                    energy: new Energy(GameData.Current.rules.secondEnergy),
                    pendingEnergyGain: 0,
                    hasStartedTurn: false),
                activeTurn: TurnOwner.Player);

            state = SkillCatalog.Activate(state, TurnOwner.Player, playerSkill, random);
            state = SkillCatalog.Activate(state, TurnOwner.Enemy, enemySkill, random);

            return DrawCards(state, TurnOwner.Player, CardsDrawnPerTurn, random);
        }

        public static bool CanPlayCard(
            GameMainState state, TurnOwner owner, int handIndex)
        {
            if (state.Result != BattleResult.Playing || state.ActiveTurn != owner)
                return false;

            var side = GetSide(state, owner);

            return handIndex >= 0
                   && handIndex < side.Hand.Length
                   && !side.Hand[handIndex].Definition.IsUnplayable
                   && side.Energy.CanAfford(side.Hand[handIndex].Definition.Cost);
        }

        public static GameMainState PlayCard(
            GameMainState state, TurnOwner owner, int handIndex)
            => PlayCard(state, owner, handIndex, new Random());

        public static GameMainState PlayCard(
            GameMainState state, TurnOwner owner, int handIndex, Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (!CanPlayCard(state, owner, handIndex))
                return state;

            var side = GetSide(state, owner);
            var card = side.Hand[handIndex];

            if (!side.Energy.TrySpend(card.Definition.Cost, out var remainingEnergy))
                return state;

            // 1. 手札から取り除き、コストを支払う
            state = SetSide(state, owner, side.With(
                energy: remainingEnergy,
                hand: side.Hand.RemoveAt(handIndex)));

            // 2. 効果を処理する
            foreach (var effect in card.Definition.Effects)
                state = ApplyEffect(state, owner, effect, random);

            state = OnCardPlayed(state, owner, card);

            // 3. 最後に捨て札か除外へ移動する
            side = GetSide(state, owner);
            side = card.Definition.ExhaustOnPlay
                ? side.With(exhaustPile: side.ExhaustPile.Add(card))
                : side.With(discardPile: side.DiscardPile.Add(card));

            return UpdateResult(SetSide(state, owner, side));
        }

        // 現在の手番側の被攻撃を解決してから次の手番へ進める。
        public static GameMainState ChangeTurn(GameMainState state)
            => ChangeTurn(state, new Random());

        public static GameMainState ChangeTurn(GameMainState state, Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            if (state.Result != BattleResult.Playing)
                return state;

            var endingOwner = state.ActiveTurn;

            // 最初に、手札に残ったカードのダメージを処理する
            state = ApplyEndTurnHandDamage(state, endingOwner);
            if (state.Result != BattleResult.Playing)
                return state;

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

            state = UpdateResult(SetSide(state, endingOwner, endingSide));

            if (state.Result != BattleResult.Playing)
                return state;

            var nextOwner = GetOpponent(endingOwner);
            var turnNumber = nextOwner == TurnOwner.Player
                ? state.TurnNumber.Next()
                : state.TurnNumber;

            var nextSide = GetSide(state, nextOwner);

            // 初回だけ StartBattle で設定した先攻2／後攻3を維持する。
            var startingEnergy = nextSide.HasStartedTurn
                ? checked(EnergyPerTurn + nextSide.PendingEnergyGain)
                : nextSide.Energy.Value;

            state = SetSide(state, nextOwner, nextSide.With(
                energy: new Energy(startingEnergy),
                pendingEnergyGain: 0,
                hasStartedTurn: true));

            state = state.With(activeTurn: nextOwner, turnNumber: turnNumber);

            return DrawCards(state, nextOwner, CardsDrawnPerTurn, random);
        }

        // 手札に表示する、ステータス反映後の効果量
        public static int PreviewAmount(
            GameMainState state, TurnOwner source, CardEffect effect)
        {
            var self = GetSide(state, source);
            var opponent = GetSide(state, GetOpponent(source));

            switch (effect.Type)
            {
                case CardEffectType.QueueAttack:
                    var target = effect.Target == CardTarget.Self
                        ? self
                        : opponent;

                    var attack = StatusCatalog.ModifyAttack(self, effect.Amount);

                    return Math.Max(
                        0,
                        StatusCatalog.ModifyDamageTaken(target, attack));

                case CardEffectType.GainBlock:
                    var receiver = effect.Target == CardTarget.Opponent
                        ? opponent
                        : self;

                    return Math.Max(
                        0,
                        StatusCatalog.ModifyBlock(receiver, effect.Amount));

                default:
                    return effect.Amount;
            }
        }

        public static SideState ApplyDamage(SideState side, int damage)
            => side.With(health: side.Health.TakeDamage(damage));

        public static bool IsDefeated(SideState side)
            => side.Health.Value <= 0;

        private static GameMainState DrawCards(
            GameMainState state, TurnOwner owner, int count, Random random)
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

                // 手札がいっぱいなら引かない
                if (side.Hand.Length >= MaxHandSize)
                    break;

                // 山札が空になった場合だけ、捨て札をシャッフルして戻す。
                if (side.Deck.IsEmpty)
                {
                    if (side.DiscardPile.IsEmpty)
                        break;

                    side = side.With(
                        deck: Shuffle(side.DiscardPile, random),
                        discardPile: ImmutableArray<Card>.Empty);
                }

                // 山札の末尾を一番上として引く。
                var top = side.Deck[side.Deck.Length - 1];

                state = SetSide(state, owner, side.With(
                    deck: side.Deck.RemoveAt(side.Deck.Length - 1),
                    hand: side.Hand.Add(top)));
            }

            return state;
        }

        private static ImmutableArray<Card> Shuffle(
            ImmutableArray<Card> cards, Random random)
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

        // カード使用時に発動する処理は、ここに条件を追加する
        private static GameMainState OnCardPlayed(
            GameMainState state, TurnOwner owner, Card card)
        {
            if (IsBasicAttack(card))
                state = OnBasicAttack(state, owner);

            return state;
        }

        private static bool IsBasicAttack(Card card)
            => card.Definition.Id == CardLibrary.Strike.Id;

        private static GameMainState OnBasicAttack(
            GameMainState state, TurnOwner attacker)
        {
            var side = GetSide(state, attacker);
            var gain = side.Statuses.GetValueOrDefault(StatusType.GainStrengthOnBasicAttack);
            var give = side.Statuses.GetValueOrDefault(StatusType.GiveStrengthOnBasicAttack);

            state = SetSide(state, attacker, side.AddStatus(StatusType.Strength, gain));

            var opponent = GetOpponent(attacker);
            return SetSide(state, opponent,
                GetSide(state, opponent).AddStatus(StatusType.Strength, give));
        }

        // 対象を決めて ApplyTo を呼ぶ
        private static GameMainState ApplyEffect(
            GameMainState state, TurnOwner source, CardEffect effect, Random random)
        {
            var opponent = GetOpponent(source);

            switch (effect.Target)
            {
                case CardTarget.Self:
                    return ApplyTo(state, source, source, effect, random);

                case CardTarget.Opponent:
                    return ApplyTo(state, source, opponent, effect, random);

                case CardTarget.Both:
                    state = ApplyTo(state, source, source, effect, random);
                    return ApplyTo(state, source, opponent, effect, random);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(effect), effect.Target, "Unknown card effect target.");
            }
        }

        // 効果の本体。source は使った側、target は受ける側
        private static GameMainState ApplyTo(
            GameMainState state, TurnOwner source, TurnOwner target,
            CardEffect effect, Random random)
        {
            var side = GetSide(state, target);

            switch (effect.Type)
            {
                case CardEffectType.QueueAttack:
                    // 使った側 → 受ける側 の順にステータスを適用
                    var attack = StatusCatalog.ModifyAttack(
                        GetSide(state, source), effect.Amount);

                    var damage = Math.Max(
                        0, StatusCatalog.ModifyDamageTaken(side, attack));

                    side = side.With(attacked: checked(side.Attacked + damage));
                    break;

                case CardEffectType.GainBlock:
                    var block = Math.Max(
                        0, StatusCatalog.ModifyBlock(side, effect.Amount));

                    side = side.With(blocked: checked(side.Blocked + block));
                    break;

                case CardEffectType.GainEnergyNextTurn:
                    side = side.With(pendingEnergyGain: checked(
                        side.PendingEnergyGain + effect.Amount));
                    break;

                case CardEffectType.DrawCards:
                    return DrawCards(state, target, effect.Amount, random);

                case CardEffectType.ApplyStatus:
                    side = side.AddStatus((StatusType)effect.StatusId, effect.Amount);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(effect), effect.Type, "Unknown effect type.");
            }

            return SetSide(state, target, side);
        }

        private static TurnOwner GetOpponent(TurnOwner owner)
            => owner == TurnOwner.Player ? TurnOwner.Enemy : TurnOwner.Player;

        private static SideState GetSide(GameMainState state, TurnOwner owner)
            => owner == TurnOwner.Player ? state.Player : state.Enemy;

        private static GameMainState SetSide(
            GameMainState state, TurnOwner owner, SideState side)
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

        private static GameMainState ApplyEndTurnHandDamage(
            GameMainState state, TurnOwner owner)
        {
            var side = GetSide(state, owner);

            foreach (var card in side.Hand)
            {
                var damage = card.Definition.EndTurnDamage;
                if (damage <= 0)
                    continue;

                // 防御で受け、使った分の防御は減らす
                var absorbed = Math.Min(side.Blocked, damage);
                side = side.With(blocked: side.Blocked - absorbed);
                side = ApplyDamage(side, damage - absorbed);
            }

            return UpdateResult(SetSide(state, owner, side));
        }
    }
}