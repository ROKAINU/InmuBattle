#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnityEngine;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>
    /// 手札のボタンを生成する。
    /// 手札の親オブジェクトに付ける。
    /// </summary>
    public sealed class HandView : MonoBehaviour
    {
        [Header("カード設定")]
        [SerializeField] private CardView cardPrefab = null!;
        [SerializeField] private CardVisualSO visuals = null!;

        [Header("配置設定")]
        [SerializeField] private Vector3 startPosition =
            new Vector3(-240f, -125f, 0f);

        [SerializeField] private float spacing = 100f;

        [Tooltip("1枚目から最後のカードまでの最大幅")]
        [SerializeField] private float maxWidth = 300f;

        private readonly List<CardView> _cards = new List<CardView>();

        private string _characterId = "Power";

        /// <summary>
        /// 押されたカードの手札内の番号。
        /// </summary>
        public event Action<int>? CardClicked;

        /// <summary>
        /// 表示するキャラクターを設定する。
        /// </summary>
        public void SetCharacter(string characterId)
        {
            _characterId = characterId;
        }

        /// <summary>
        /// 手札を表示する。
        /// </summary>
        public void Show(ImmutableArray<Card> hand, Func<int, bool> canPlay,
            Func<CardEffect, int> amountOf)
        {
            foreach (var view in _cards)
                Destroy(view.gameObject);
            _cards.Clear();

            // カード1枚の横幅
            var prefabRect = (RectTransform)cardPrefab.transform;
            var cardWidth = prefabRect.rect.width * prefabRect.localScale.x;

            // 「最後のカードの右端」まで maxWidth に収まる間隔にする
            var step = hand.Length > 1
                ? Mathf.Min(spacing, Mathf.Max(0f, maxWidth - cardWidth) / (hand.Length - 1))
                : spacing;

            for (var i = 0; i < hand.Length; i++)
            {
                var index = i;
                var view = Instantiate(cardPrefab, transform);
                var rect = (RectTransform)view.transform;
                rect.anchoredPosition3D = startPosition + Vector3.right * (step * i);

                var visual = visuals.Get(_characterId, hand[i].Definition.Id);
                view.Set(hand[i], visual, canPlay(i), amountOf, () =>
                {
                    view.gameObject.SetActive(false); // 使ったら即消す
                    CardClicked?.Invoke(index);
                });
                _cards.Add(view);
            }
        }
    }
}