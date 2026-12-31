using System;

namespace Game.Domain
{
    public static class SkillCatalog
    {
        private readonly struct Grant
        {
            public readonly CardTarget Target;
            public readonly StatusType Status;
            public readonly int Stacks;

            public Grant(CardTarget target, StatusType status, int stacks)
            {
                Target = target;
                Status = status;
                Stacks = stacks;
            }
        }

        // スキルを増やすときは、ここに定義を追加する
        private static Grant[] GetGrants(SkillType skill)
        {
            switch (skill)
            {
                case SkillType.StrengthResonance:
                    return new[]
                    {
                        new Grant(CardTarget.Self, StatusType.GainStrengthOnBasicAttack, 2),
                        new Grant(CardTarget.Both, StatusType.GiveStrengthOnBasicAttack, 1),
                    };

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(skill), skill, "Unknown skill type.");
            }
        }

        public static GameMainState Activate(
            GameMainState state, TurnOwner user, SkillType skill)
        {
            foreach (var grant in GetGrants(skill))
            {
                var player = state.Player;
                var enemy = state.Enemy;
                var both = grant.Target == CardTarget.Both;
                var self = grant.Target == CardTarget.Self;
                var toPlayer = both || self == (user == TurnOwner.Player);
                var toEnemy = both || self == (user == TurnOwner.Enemy);

                if (toPlayer) player = player.AddStatus(grant.Status, grant.Stacks);
                if (toEnemy) enemy = enemy.AddStatus(grant.Status, grant.Stacks);

                state = state.With(player: player, enemy: enemy);
            }

            return state;
        }
    }
}