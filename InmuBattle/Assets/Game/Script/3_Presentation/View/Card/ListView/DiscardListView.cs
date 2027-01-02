#nullable enable
using System.Collections.Immutable;
using Game.Domain;

namespace Game.Presentation.View
{
    public sealed class DiscardListView : CardListView
    {
        public void SetDiscard(ImmutableArray<Card> cards) => ShowList("捨て札", cards);
    }
}