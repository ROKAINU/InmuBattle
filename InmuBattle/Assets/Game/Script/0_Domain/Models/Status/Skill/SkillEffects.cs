using System;

namespace Game.Domain
{
    public interface ISkillEffect
    {
        GameMainState Apply(GameMainState state, TurnOwner user, Random random);
    }

    // 「対象の SideState を書き換える」効果の共通処理
    public abstract class SideSkillEffect : ISkillEffect
    {
        private readonly CardTarget _target;

        protected SideSkillEffect(CardTarget target) => _target = target;

        public GameMainState Apply(GameMainState state, TurnOwner user, Random random)
        {
            var isPlayer = user == TurnOwner.Player;
            var both = _target == CardTarget.Both;
            var self = _target == CardTarget.Self;

            if (both || self == isPlayer)
                state = state.With(player: ApplyTo(state.Player, random));
            if (both || self != isPlayer)
                state = state.With(enemy: ApplyTo(state.Enemy, random));

            return state;
        }

        protected abstract SideState ApplyTo(SideState side, Random random);
    }

    public sealed class AddStatusEffect : SideSkillEffect
    {
        private readonly StatusType _status;
        private readonly int _stacks;

        public AddStatusEffect(CardTarget target, StatusType status, int stacks)
            : base(target)
        {
            _status = status;
            _stacks = stacks;
        }

        protected override SideState ApplyTo(SideState side, Random random)
            => side.AddStatus(_status, _stacks);
    }

    public sealed class AddCardsToDeckEffect : SideSkillEffect
    {
        private readonly Func<Card> _createCard;
        private readonly int _count;

        public AddCardsToDeckEffect(CardTarget target, Func<Card> createCard, int count)
            : base(target)
        {
            _createCard = createCard;
            _count = count;
        }

        protected override SideState ApplyTo(SideState side, Random random)
        {
            var deck = side.Deck;
            for (var i = 0; i < _count; i++)
                deck = deck.Insert(random.Next(deck.Length + 1), _createCard());

            return side.With(deck: deck);
        }
    }
}