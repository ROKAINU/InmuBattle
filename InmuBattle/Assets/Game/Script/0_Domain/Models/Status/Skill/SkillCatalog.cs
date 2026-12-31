using System;

namespace Game.Domain
{

    public static class SkillCatalog
    {
        // スキルを増やすときは、ここに効果の組み合わせを追加する
        private static ISkillEffect[] GetEffects(SkillType skill)
        {
            switch (skill)
            {
                case SkillType.StrengthResonance:
                    return new ISkillEffect[]
                    {
                        new AddStatusEffect(CardTarget.Self, StatusType.GainStrengthOnBasicAttack, 2),
                        new AddStatusEffect(CardTarget.Both, StatusType.GiveStrengthOnBasicAttack, 1),
                    };
                    
                case SkillType.Pollution:
                    return new ISkillEffect[]
                    {
                        new AddCardsToDeckEffect(CardTarget.Both, CardLibrary.Burn, 2)
                    };

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(skill), skill, "Unknown skill type.");
            }
        }

        public static GameMainState Activate(
            GameMainState state, TurnOwner user, SkillType skill, Random random)
        {
            foreach (var effect in GetEffects(skill))
                state = effect.Apply(state, user, random);

            return state;
        }
    }
}