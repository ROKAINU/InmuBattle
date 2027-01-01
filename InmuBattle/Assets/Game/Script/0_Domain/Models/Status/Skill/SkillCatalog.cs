using System;
using System.Linq;

namespace Game.Domain
{
    public static class SkillCatalog
    {
        public static GameMainState Activate(
            GameMainState state, TurnOwner user, SkillType skill, Random random)
        {
            var data = GameData.Current.skills.First(s => s.id == skill.ToString());

            foreach (var s in data.statuses)
                state = new AddStatusEffect(
                    Parse<CardTarget>(s.target), Parse<StatusType>(s.status), s.stacks)
                    .Apply(state, user, random);

            foreach (var a in data.addCards)
                state = new AddCardsToDeckEffect(
                    Parse<CardTarget>(a.target), CardLibrary.Find(a.card), a.count)
                    .Apply(state, user, random);

            return state;
        }

        private static T Parse<T>(string value) where T : struct
            => (T)Enum.Parse(typeof(T), value);
    }
}