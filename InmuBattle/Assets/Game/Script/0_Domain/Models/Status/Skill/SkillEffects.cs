using System;
using System.Linq;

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

    public sealed class AddCardsToDeckEffect : ISkillEffect
    {
        private readonly CardTarget _target;
        private readonly CardDefinition _definition;
        private readonly int _count;

        public AddCardsToDeckEffect(
            CardTarget target, CardDefinition definition, int count)
        {
            _target = target;
            _definition = definition;
            _count = count;
        }

        public GameMainState Apply(GameMainState state, TurnOwner user, Random random)
        {
            // 双方の全カードより大きい番号から振る
            var nextId = Math.Max(MaxId(state.Player), MaxId(state.Enemy)) + 1;
            var both = _target == CardTarget.Both;
            var self = _target == CardTarget.Self;
            var isPlayer = user == TurnOwner.Player;

            if (both || self == isPlayer)
                state = state.With(player: AddCards(state.Player, ref nextId, random));
            if (both || self != isPlayer)
                state = state.With(enemy: AddCards(state.Enemy, ref nextId, random));

            return state;
        }

        private SideState AddCards(SideState side, ref int nextId, Random random)
        {
            var deck = side.Deck;
            for (var i = 0; i < _count; i++)
                deck = deck.Insert(
                    random.Next(deck.Length + 1), new Card(nextId++, _definition));

            return side.With(deck: deck);
        }

        private static int MaxId(SideState side)
            => side.Deck
                .Concat(side.Hand)
                .Concat(side.DiscardPile)
                .Concat(side.ExhaustPile)
                .Select(card => card.InstanceId)
                .DefaultIfEmpty(0)
                .Max();
    }
}