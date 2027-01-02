#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation.View
{
    /// <summary>
    /// 相手の手札を裏向きで並べる。
    /// 枚数だけを受け取る。
    /// </summary>
    public sealed class OpponentHandView : MonoBehaviour
    {
        [Header("カード設定")]
        [SerializeField] private RectTransform cardBackPrefab = null!;
        [SerializeField] private CardVisualSO visuals = null!;

        [Header("配置設定")]
        [SerializeField] private Vector3 startPosition =
            new Vector3(-240f, -125f, 0f);

        [SerializeField] private float spacing = 100f;

        private readonly List<RectTransform> _cards =
            new List<RectTransform>();

        private string _characterId = "";

        /// <summary>
        /// 相手のキャラクターIDを設定する。
        /// </summary>
        public void SetCharacter(string characterId)
        {
            _characterId = characterId;
        }

        /// <summary>
        /// 相手の手札を裏向きで表示する。
        /// </summary>
        public void Show(int count)
        {
            // 既存のカードを削除する。
            foreach (var card in _cards)
            {
                Destroy(card.gameObject);
            }

            _cards.Clear();

            // カードを生成する。
            for (var i = 0; i < count; i++)
            {
                var card = Instantiate(cardBackPrefab, transform);

                card.anchoredPosition3D =
                    startPosition + Vector3.right * (spacing * i);

                // キャラクターごとのカード裏面画像を取得する。
                // 登録がなければPrefabの画像をそのまま使用する。
                var back = visuals.GetCardBack(_characterId);

                if (back != null)
                {
                    var image = card.GetComponentInChildren<Image>();

                    if (image != null)
                        image.sprite = back;
                }

                _cards.Add(card);
            }
        }
    }
}