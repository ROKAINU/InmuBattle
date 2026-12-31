using System.Collections.Immutable;

namespace Game.Domain
{
    /// <summary>全キャラ共通の基本デッキ</summary>
    public static class DeckTemplate
    {
        public static readonly ImmutableArray<(CardDefinition Definition, int Count)> Basic =
            ImmutableArray.Create(
                (CardLibrary.Strike, 5),
                (CardLibrary.Guard, 5),
                (CardLibrary.Charge, 5));
    }
}