#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnityEngine;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>手札のボタンを生成する。手札の親オブジェクトに付ける</summary>
    public sealed class HandView : MonoBehaviour
    {
        [SerializeField] private CardView cardPrefab = null!;
        [SerializeField] private Vector3 startPosition = new Vector3(-240f, -125f, 0f);
        [SerializeField] private float spacing = 100f;

        private readonly List<CardView> _cards = new List<CardView>();

        /// <summary>押されたカードの手札内の番号</summary>
        public event Action<int>? CardClicked;

        public void Show(ImmutableArray<Card> hand, Func<int, bool> canPlay)
        {
            foreach (var view in _cards)
                Destroy(view.gameObject);
            _cards.Clear();

            for (var i = 0; i < hand.Length; i++)
            {
                var index = i; // ループ変数はコピーしてから使う
                var view = Instantiate(cardPrefab, transform);
                var rect = (RectTransform)view.transform;
                rect.anchoredPosition3D = startPosition + Vector3.right * (spacing * i);
                view.Set(hand[i], canPlay(i), () => CardClicked?.Invoke(index));
                _cards.Add(view);
            }
        }
    }
}