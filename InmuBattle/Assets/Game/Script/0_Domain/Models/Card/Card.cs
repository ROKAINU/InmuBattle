using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public enum CardEffectType
    {
        QueueAttack,
        GainBlock,
        GainEnergyNextTurn,
        DrawCards,
        ApplyStatus
    }

    public enum CardTarget
    {
        Self,
        Opponent,
        Both
    }

    public readonly struct CardEffect
    {
        public CardEffectType Type { get; }
        public CardTarget Target { get; }
        public int Amount { get; }
        public int StatusId { get; }

        public CardEffect(
            CardEffectType type,
            CardTarget target,
            int amount,
            int statusId = 0)
        {
            Type = type;
            Target = target;
            Amount = Math.Max(0, amount);
            StatusId = statusId;
        }
    }

    public sealed class CardDefinition
    {
        public int Id { get; }
        public string Name { get; }
        public int Cost { get; }
        public ImmutableArray<CardEffect> Effects { get; }
        public bool ExhaustOnPlay { get; }
        public bool IsUnplayable { get; }
        public int EndTurnDamage { get; }

        public CardDefinition(
            int id,
            string name,
            int cost,
            ImmutableArray<CardEffect> effects,
            bool exhaustOnPlay = false,
            bool isUnplayable = false,
            int endTurnDamage = 0)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Cost = Math.Max(0, cost);
            Effects = effects.IsDefault
                ? ImmutableArray<CardEffect>.Empty
                : effects;
            ExhaustOnPlay = exhaustOnPlay;
            IsUnplayable = isUnplayable;
            EndTurnDamage = Math.Max(0, endTurnDamage);
        }
    }

    public readonly struct Card
    {
        public int InstanceId { get; }
        public CardDefinition Definition { get; }

        public Card(int instanceId, CardDefinition definition)
        {
            InstanceId = instanceId;
            Definition = definition
                ?? throw new ArgumentNullException(nameof(definition));
        }

        public override string ToString() => Definition.Name;
    }
}