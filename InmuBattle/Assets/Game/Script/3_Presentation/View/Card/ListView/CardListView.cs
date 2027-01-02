#nullable enable
using System.Collections.Immutable;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>カード一覧ウィンドウの共通処理</summary>
    public abstract class CardListView : MonoBehaviour
    {
        [SerializeField] private Button openButton = null!;
        [SerializeField] private Button closeButton = null!;
        [SerializeField] private GameObject window = null!;
        [SerializeField] private TMP_Text listText = null!;

        protected virtual void Awake()
        {
            openButton.onClick.AddListener(() => window.SetActive(true));
            closeButton.onClick.AddListener(() => window.SetActive(false));
            window.SetActive(false);
        }

        protected void ShowList(string title, ImmutableArray<Card> cards)
        {
            var lines = cards
                .GroupBy(card => card.Definition.Id)
                .OrderBy(group => group.Key)
                .Select(group => $"{group.First().Definition.Name} ×{group.Count()}");

            listText.text = cards.IsEmpty
                ? $"{title}はありません"
                : $"{title} {cards.Length}枚\n" + string.Join("\n", lines);
        }
    }
}