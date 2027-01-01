using System;
using System.Collections.Immutable;
using static Game.Domain.Effects;

namespace Game.Domain
{
    /// <summary>全カードの定義。IDは重複させない</summary>
    public static class CardLibrary
    {
        // ── 基本 ──
        public static readonly CardDefinition Strike =
            Define(1, "攻撃", 1, Attack(5));

        public static readonly CardDefinition Guard =
            Define(2, "防御", 1, Block(5));

        public static readonly CardDefinition Charge =
            Define(3, "エナジー", 1, NextEnergy(2));

        // ── 固有 ──
        public static readonly CardDefinition Draw =
            Define(4, "基本ドロー", 1, Effects.Draw(3));

        public static readonly CardDefinition GetStrength =
            DefineExhaust(5, "筋力獲得", 1, Strength(2));

        public static readonly CardDefinition BigDraw =
            DefineExhaust(6, "大量ドロー", 0, Effects.Draw(5));

        // ── 状態異常 ──
        public static readonly CardDefinition Burn =
            new CardDefinition(
                100, "火傷", 0, ImmutableArray<CardEffect>.Empty,
                isUnplayable: true, endTurnDamage: 5);

        private static CardDefinition Define(
            int id, string name, int cost,
            params CardEffect[] effects)
            => new CardDefinition(
                id, name, cost, ImmutableArray.Create(effects));

        // 使うと除外されるカード
        private static CardDefinition DefineExhaust(
            int id, string name, int cost,
            params CardEffect[] effects)
            => new CardDefinition(
                id, name, cost, ImmutableArray.Create(effects),
                exhaustOnPlay: true);

        public static CardDefinition Find(int id)
        {
            foreach (var card in new[]{
                Strike, 
                Guard, 
                Charge, 
                Draw, 
                GetStrength, 
                BigDraw, 
                Burn })
            {
                if (card.Id == id) return card;
            }

            throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown card id.");
        }
    }
}