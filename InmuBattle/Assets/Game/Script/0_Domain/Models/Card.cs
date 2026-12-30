using System;

namespace Game.Domain
{
    public readonly struct Card
    {
        public int InstanceId { get; }  // 1枚ごとに一意
        public int CardId { get; }      // カードの種類
        public string Name { get; }
        public int Cost { get; }
        public int Damage { get; }

        public Card(int instanceId, int cardId, string name, int cost, int damage)
        {
            InstanceId = instanceId;
            CardId = cardId;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Cost = Math.Max(0, cost);
            Damage = Math.Max(0, damage);
        }

        public override string ToString() => Name;
    }
}