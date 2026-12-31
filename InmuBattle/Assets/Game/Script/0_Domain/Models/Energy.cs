using System;

namespace Game.Domain
{
    public readonly struct Energy
    {
        public int Value { get; }

        public Energy(int value)
        {
            Value = Math.Max(0, value);
        }

        public Energy Add(int amount)
            => new Energy(checked(Value + Math.Max(0, amount)));

        public bool CanAfford(int cost)
            => Value >= Math.Max(0, cost);

        public bool TrySpend(int cost, out Energy remaining)
        {
            var normalizedCost = Math.Max(0, cost);
            if (Value < normalizedCost)
            {
                remaining = this;
                return false;
            }

            remaining = new Energy(Value - normalizedCost);
            return true;
        }

        public override string ToString() => Value.ToString();
    }
}