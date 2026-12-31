using System.Collections.Immutable;

namespace Game.Domain
{
    // 動作確認用の仮デッキ。後でマスターデータに置き換える。
    public static class StarterDeck
    {
        private static readonly CardDefinition Attack = Define(
            1, "攻撃", CardType.Attack, 1,
            CardEffectType.QueueAttack, CardTarget.Opponent, 5);

        private static readonly CardDefinition Defense = Define(
            2, "防御", CardType.Defense, 1,
            CardEffectType.GainBlock, CardTarget.Self, 5);

        // コスト1で、次の自分のターンのエナジーを2増やす
        private static readonly CardDefinition EnergyCharge = Define(
            3, "エナジー", CardType.Energy, 1,
            CardEffectType.GainEnergyNextTurn, CardTarget.Self, 2);

        // 固有カードの仮の効果：2枚引く/廃棄
        private static readonly CardDefinition Unique = new(
            4,"固有",CardType.Unique,1,
            ImmutableArray.Create(
                new CardEffect(
                    CardEffectType.DrawCards,
                    CardTarget.Self,
                    2)),
            exhaustOnPlay: true);

        // 枚数はここで調整する
        private static readonly (CardDefinition Definition, int Count)[] Recipe =
        {
            (Attack, 5),
            (Defense, 5),
            (EnergyCharge, 5),
            (Unique, 3),
        };

        public static ImmutableArray<Card> Create(int firstInstanceId)
        {
            var deck = ImmutableArray.CreateBuilder<Card>();
            var instanceId = firstInstanceId;

            foreach (var (definition, count) in Recipe)
                for (var i = 0; i < count; i++)
                    deck.Add(new Card(instanceId++, definition));

            return deck.ToImmutable();
        }

        private static CardDefinition Define(
            int id, string name, CardType type, int cost,
            CardEffectType effect, CardTarget target, int amount)
            => new CardDefinition(
                id, name, type, cost,
                ImmutableArray.Create(new CardEffect(effect, target, amount)));
    }
}