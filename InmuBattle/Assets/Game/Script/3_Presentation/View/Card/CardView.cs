#nullable enable
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>カード1枚分の表示。カードのPrefabに付ける</summary>
    public sealed class CardView : MonoBehaviour
    {
        [SerializeField] private Button button = null!;
        [SerializeField] private TMP_Text nameText = null!;
        [SerializeField] private TMP_Text costText = null!;

        public void Set(Card card, bool canPlay, Action onClick)
        {
            nameText.text = card.Definition.Name;
            
            // 使用不可カードはコストを持たないので非表示
            var hasCost = !card.Definition.IsUnplayable;
            costText.gameObject.SetActive(hasCost);
            if (hasCost)
                costText.text = card.Definition.Cost.ToString();

            button.interactable = canPlay;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick());
        }
    }
}