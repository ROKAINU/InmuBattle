using System.Collections.Immutable;

namespace Game.Domain
{
    // デッキの中身（どのカードを何枚）だけを持つ
    public static class StarterDeck
    {
        private static readonly (CardDefinition Definition, int Count)[] Recipe =
        {
            (CardLibrary.Strike, 5),
            (CardLibrary.Guard, 5),
            (CardLibrary.Charge, 5),
            (CardLibrary.Draw, 3),
            (CardLibrary.GetStrength, 3)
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
    }
}