#nullable enable
using System.Collections.Immutable;
using Game.Domain;

namespace Game.Presentation.View
{
    public sealed class DeckListView : CardListView
    {
        public void SetDeck(ImmutableArray<Card> deck) => ShowList("山札", deck);
    }
}