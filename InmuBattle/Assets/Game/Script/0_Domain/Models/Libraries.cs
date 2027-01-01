using System;
using System.Collections.Immutable;
using System.Linq;

namespace Game.Domain
{
    /// <summary>全キャラ共通の基本デッキ</summary>
    public static class DeckTemplate
    {
        public static ImmutableArray<(CardDefinition Definition, int Count)> Basic
            => GameData.Current.basicDeck
                .Select(e => (CardLibrary.Find(e.card), e.count))
                .ToImmutableArray();
    }

    public static class CharacterLibrary
    {
        public static CharacterDefinition Power => Find("Power");
        public static CharacterDefinition Drawer => Find("Drawer");

        public static CharacterDefinition Find(string id)
        {
            var d = GameData.Current.characters.First(c => c.id == id);
            return new CharacterDefinition(
                d.name,
                (SkillType)Enum.Parse(typeof(SkillType), d.skill),
                d.cards.Select(e => (CardLibrary.Find(e.card), e.count)).ToArray());
        }
    }
}