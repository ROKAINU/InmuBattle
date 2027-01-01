using System;
using System.Collections.Immutable;
using System.Linq;

namespace Game.Domain
{
    [Serializable] public class CardDto { public int instanceId; public int definitionId; }
    [Serializable] public class StatusDto { public int type; public int stacks; }

    [Serializable]
    public class SideDto
    {
        public int health, energy, attacked, blocked, pendingEnergyGain;
        public bool hasStartedTurn;
        public CardDto[] deck, hand, discardPile, exhaustPile;
        public StatusDto[] statuses;
    }

    [Serializable]
    public class GameStateDto
    {
        public SideDto player, enemy;
        public int turnNumber, activeTurn, result;
    }

    public static class GameStateMapper
    {
        public static GameStateDto ToDto(GameMainState s) => new GameStateDto
        {
            player = ToDto(s.Player),
            enemy = ToDto(s.Enemy),
            turnNumber = s.TurnNumber.Value,
            activeTurn = (int)s.ActiveTurn,
            result = (int)s.Result
        };

        public static GameMainState FromDto(GameStateDto d) => new GameMainState(
            FromDto(d.player),
            FromDto(d.enemy),
            new TurnNumber(d.turnNumber),
            (TurnOwner)d.activeTurn,
            (BattleResult)d.result);

        private static SideDto ToDto(SideState s) => new SideDto
        {
            health = s.Health.Value,
            energy = s.Energy.Value,
            attacked = s.Attacked,
            blocked = s.Blocked,
            pendingEnergyGain = s.PendingEnergyGain,
            hasStartedTurn = s.HasStartedTurn,
            deck = ToDto(s.Deck),
            hand = ToDto(s.Hand),
            discardPile = ToDto(s.DiscardPile),
            exhaustPile = ToDto(s.ExhaustPile),
            statuses = s.Statuses
                .OrderBy(p => p.Key)
                .Select(p => new StatusDto { type = (int)p.Key, stacks = p.Value })
                .ToArray()
        };

        private static SideState FromDto(SideDto d) => new SideState(
            new Health(d.health),
            FromDto(d.deck),
            FromDto(d.hand),
            FromDto(d.discardPile),
            FromDto(d.exhaustPile),
            new Energy(d.energy),
            d.pendingEnergyGain,
            d.hasStartedTurn,
            d.attacked,
            d.blocked,
            d.statuses.ToImmutableDictionary(x => (StatusType)x.type, x => x.stacks));

        private static CardDto[] ToDto(ImmutableArray<Card> cards)
            => cards.Select(c => new CardDto
            {
                instanceId = c.InstanceId,
                definitionId = c.Definition.Id
            }).ToArray();

        private static ImmutableArray<Card> FromDto(CardDto[] cards)
            => cards
                .Select(c => new Card(c.instanceId, CardLibrary.Find(c.definitionId)))
                .ToImmutableArray();
    }
}