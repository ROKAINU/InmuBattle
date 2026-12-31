using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public sealed class SideState
    {
        public Health Health { get; }
        public Energy Energy { get; }
        public int Attacked { get; }
        public int Blocked { get; }
        public int PendingEnergyGain { get; }
        public bool HasStartedTurn { get; }
        public ImmutableArray<Card> Deck { get; }
        public ImmutableArray<Card> Hand { get; }
        public ImmutableArray<Card> DiscardPile { get; }
        public ImmutableArray<Card> ExhaustPile { get; }

        public SideState(
            Health health,
            ImmutableArray<Card> deck,
            ImmutableArray<Card> hand,
            ImmutableArray<Card> discardPile = default,
            ImmutableArray<Card> exhaustPile = default,
            Energy energy = default,
            int pendingEnergyGain = 0,
            bool hasStartedTurn = false,
            int attacked = 0,
            int blocked = 0)
        {
            Health = health;
            Energy = energy;
            PendingEnergyGain = Math.Max(0, pendingEnergyGain);
            HasStartedTurn = hasStartedTurn;
            Attacked = Math.Max(0, attacked);
            Blocked = Math.Max(0, blocked);
            Deck = deck.IsDefault ? ImmutableArray<Card>.Empty : deck;
            Hand = hand.IsDefault ? ImmutableArray<Card>.Empty : hand;
            DiscardPile = discardPile.IsDefault
                ? ImmutableArray<Card>.Empty
                : discardPile;
            ExhaustPile = exhaustPile.IsDefault
                ? ImmutableArray<Card>.Empty
                : exhaustPile;
        }

        public SideState With(
            Health? health = null,
            Energy? energy = null,
            int? pendingEnergyGain = null,
            bool? hasStartedTurn = null,
            ImmutableArray<Card>? deck = null,
            ImmutableArray<Card>? hand = null,
            ImmutableArray<Card>? discardPile = null,
            ImmutableArray<Card>? exhaustPile = null,
            int? attacked = null,
            int? blocked = null) =>
            new SideState(
                health ?? Health,
                deck ?? Deck,
                hand ?? Hand,
                discardPile ?? DiscardPile,
                exhaustPile ?? ExhaustPile,
                energy ?? Energy,
                pendingEnergyGain ?? PendingEnergyGain,
                hasStartedTurn ?? HasStartedTurn,
                attacked ?? Attacked,
                blocked ?? Blocked);

        public static SideState Default { get; } = new SideState(
            new Health(20),
            ImmutableArray<Card>.Empty,
            ImmutableArray<Card>.Empty);
    }
}