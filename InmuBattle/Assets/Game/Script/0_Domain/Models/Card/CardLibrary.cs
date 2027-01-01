using System;
using System.Collections.Immutable;
using System.Linq;

namespace Game.Domain
{
    /// <summary>カード定義。中身は GameData.json で管理する</summary>
    public static class CardLibrary
    {
        public static CardDefinition Strike => Find(1);
        public static CardDefinition Burn => Find(100);

        public static CardDefinition Find(int id)
        {
            var d = GameData.Current.cards.FirstOrDefault(c => c.id == id)
                ?? throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown card id.");

            var effects = d.effects.Select(e => new CardEffect(
                    Parse<CardEffectType>(e.type),
                    Parse<CardTarget>(e.target),
                    e.amount,
                    string.IsNullOrEmpty(e.status) ? 0 : (int)Parse<StatusType>(e.status)))
                .ToImmutableArray();

            return new CardDefinition(d.id, d.name, d.cost, effects,
                d.exhaust, d.unplayable, d.endTurnDamage);
        }

        private static T Parse<T>(string value) where T : struct
            => (T)Enum.Parse(typeof(T), value);
    }
}