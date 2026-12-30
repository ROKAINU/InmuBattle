using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public sealed class SideState
    {
        public Health Health { get; }
        public ImmutableArray<Card> Deck { get; }
        public ImmutableArray<Card> Hand { get; }
        public ImmutableArray<Card> Field { get; }

        public SideState(Health health, ImmutableArray<Card> deck,
                        ImmutableArray<Card> hand, ImmutableArray<Card> field)
        {
            Health = health;
            // default の ImmutableArray は触ると例外になるので空に直す
            Deck = deck.IsDefault ? ImmutableArray<Card>.Empty : deck;
            Hand = hand.IsDefault ? ImmutableArray<Card>.Empty : hand;
            Field = field.IsDefault ? ImmutableArray<Card>.Empty : field;
        }

        public SideState With(
            Health? health = null,
            ImmutableArray<Card>? deck = null,
            ImmutableArray<Card>? hand = null,
            ImmutableArray<Card>? field = null) =>
            new SideState(health ?? Health, deck ?? Deck, hand ?? Hand, field ?? Field);

        public static SideState Default { get; } = new SideState(
        new Health(20),
        ImmutableArray<Card>.Empty,
        ImmutableArray<Card>.Empty,
        ImmutableArray<Card>.Empty);
    }
}