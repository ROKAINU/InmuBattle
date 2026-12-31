using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Domain
{
    /// <summary>ステータスを登録し、持っている分をまとめて適用する</summary>
    public static class StatusCatalog
    {
        private static readonly Dictionary<StatusType, StatusEffect> Effects =
            new StatusEffect[]
            {
                new StrengthStatus(),
                new GainStrengthOnBasicAttackStatus(),
                new GiveStrengthOnBasicAttackStatus(),
            }
            .ToDictionary(effect => effect.Type);

        public static StatusEffect Get(StatusType type) => Effects[type];

        public static int ModifyAttack(SideState owner, int attack)
            => Apply(owner, attack, (e, value, stacks) => e.ModifyAttack(value, stacks));

        public static int ModifyDamageTaken(SideState owner, int damage)
            => Apply(owner, damage, (e, value, stacks) => e.ModifyDamageTaken(value, stacks));

        public static int ModifyBlock(SideState owner, int block)
            => Apply(owner, block, (e, value, stacks) => e.ModifyBlock(value, stacks));

        public static SideState OnTurnStart(SideState owner)
            => Apply(owner, owner, (e, side, stacks) => e.OnTurnStart(side, stacks));

        public static SideState OnTurnEnd(SideState owner)
            => Apply(owner, owner, (e, side, stacks) => e.OnTurnEnd(side, stacks));

        // 持っているステータスを StatusType の順に適用する
        private static T Apply<T>(
            SideState owner, T initial, Func<StatusEffect, T, int, T> step)
            => owner.Statuses.Aggregate(
                initial,
                (value, status) => step(Get(status.Key), value, status.Value));
    }
}