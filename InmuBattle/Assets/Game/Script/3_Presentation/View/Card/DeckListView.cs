#nullable enable
using System.Collections.Immutable;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>山札の中身を種類ごとの枚数で表示する（順番は見せない）</summary>
    public sealed class DeckListView : MonoBehaviour
    {
        [SerializeField] private Button openButton = null!;
        [SerializeField] private Button closeButton = null!;
        [SerializeField] private GameObject window = null!;
        [SerializeField] private TMP_Text listText = null!;

        private void Awake()
        {
            openButton.onClick.AddListener(() => window.SetActive(true));
            closeButton.onClick.AddListener(() => window.SetActive(false));
            window.SetActive(false);
        }

        public void SetDeck(ImmutableArray<Card> deck)
        {
            // 種類でまとめてID順に並べるので、引く順番は分からない
            var lines = deck
                .GroupBy(card => card.Definition.Id)
                .OrderBy(group => group.Key)
                .Select(group => $"{group.First().Definition.Name} ×{group.Count()}");

            listText.text = deck.IsEmpty
                ? "山札はありません"
                : $"残り {deck.Length}枚\n" + string.Join("\n", lines);
        }
    }
}