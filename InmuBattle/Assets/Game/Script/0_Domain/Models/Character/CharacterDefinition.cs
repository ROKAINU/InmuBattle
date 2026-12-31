using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public sealed class CharacterDefinition
    {
        public string Name { get; }
        public SkillType? Skill { get; }
        public ImmutableArray<(CardDefinition Definition, int Count)> UniqueCards { get; }

        public CharacterDefinition(
            string name,
            SkillType? skill,
            params (CardDefinition Definition, int Count)[] uniqueCards)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Skill = skill;
            UniqueCards = ImmutableArray.Create(uniqueCards);
        }

        // 基本デッキ + 固有カード
        public ImmutableArray<Card> CreateDeck(int firstInstanceId)
        {
            var deck = ImmutableArray.CreateBuilder<Card>();
            var instanceId = firstInstanceId;

            foreach (var (definition, count) in DeckTemplate.Basic.AddRange(UniqueCards))
                for (var i = 0; i < count; i++)
                    deck.Add(new Card(instanceId++, definition));

            return deck.ToImmutable();
        }
    }
}