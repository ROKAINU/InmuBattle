#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Game.Presentation.View
{
    /// <summary>相手の手札を裏向きで並べる。枚数だけを受け取る</summary>
    public sealed class OpponentHandView : MonoBehaviour
    {
        [SerializeField] private RectTransform cardBackPrefab = null!;
        [SerializeField] private Vector3 startPosition = new Vector3(-240f, -125f, 0f);
        [SerializeField] private float spacing = 100f;

        private readonly List<RectTransform> _cards = new List<RectTransform>();

        public void Show(int count)
        {
            foreach (var card in _cards)
                Destroy(card.gameObject);
            _cards.Clear();

            for (var i = 0; i < count; i++)
            {
                var card = Instantiate(cardBackPrefab, transform);
                card.anchoredPosition3D = startPosition + Vector3.right * (spacing * i);
                _cards.Add(card);
            }
        }
    }
}