using System;

// Domain 層に置く。UnityEngine には依存しない
namespace Game.Domain
{
    [Serializable]
    public class GameData
    {
        public static GameData Current { get; set; }

        public string defaultCharacter;
        public RulesData rules;
        public CardData[] cards;
        public CardCountData[] basicDeck;
        public CharacterData[] characters;
        public SkillData[] skills;
    }

    [Serializable] public class RulesData { public int startHp, firstEnergy, secondEnergy, energyPerTurn, drawPerTurn, maxHand; }
    [Serializable] public class EffectData { public string type, target, status; public int amount; }
    [Serializable]
    public class CardData
    {
        public int id, cost, endTurnDamage;
        public string name;
        public bool exhaust, unplayable;
        public EffectData[] effects;
    }
    [Serializable] public class CardCountData { public int card, count; }
    [Serializable] public class CharacterData { public int order; public string id, name, skill; public CardCountData[] cards; }
    [Serializable] public class StatusGrantData { public string target, status; public int stacks; }
    [Serializable] public class AddCardData { public string target; public int card, count; }
    [Serializable] public class SkillData { public string id; public StatusGrantData[] statuses; public AddCardData[] addCards; }
}