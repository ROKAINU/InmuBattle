using System;

namespace Game.Domain
{
    public readonly struct Health
    {
        public int Value { get; }

        public Health(int value)
        {
            Value = Math.Max(0, value);
        }

        public static Health Default { get; } = new Health(50);

        public Health TakeDamage(int damage) =>
            new Health(Value - Math.Max(0, damage));

        public Health Heal(int amount) =>
            new Health(Value + Math.Max(0, amount));

        public override string ToString() => Value.ToString();
    }
}