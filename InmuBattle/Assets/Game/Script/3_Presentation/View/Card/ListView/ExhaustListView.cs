#nullable enable
using System.Collections.Immutable;
using Game.Domain;

namespace Game.Presentation.View
{
    public sealed class ExhaustListView : CardListView
    {
        public void SetExhaust(ImmutableArray<Card> cards) => ShowList("廃棄札", cards);
    }
}