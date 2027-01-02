using System.Collections.Generic;
using Game.Application.Contracts;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game.Presentation
{
    /// <summary>
    /// キャラ選択ウィンドウ。
    /// 常にアクティブなオブジェクトに付ける（開閉する panel 自体には付けない）
    /// </summary>
    public sealed class CharacterSelectWindow : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Transform cardParent;
        [SerializeField] private CharacterCardView cardPrefab;
        [SerializeField] private CharacterImageSO images;
        [SerializeField] private Vector2 startPosition = new Vector2(-200f, 0f);
        [SerializeField] private float spacingX = 220f;

        private readonly List<CharacterCardView> _cards = new List<CharacterCardView>();
        private ICharacterSelection _selection;

        [Inject]
        public void Construct(ICharacterSelection selection) => _selection = selection;

        private void Start()
        {
            // Characters は表示順に並んでいる
            var index = 0;

            foreach (var character in _selection.Characters)
            {
                var card = Instantiate(cardPrefab, cardParent);

                ((RectTransform)card.transform).anchoredPosition =
                    startPosition + new Vector2(spacingX * index, 0f);

                card.Setup(character.id, images.Get(character.id), Select);
                _cards.Add(card);

                index++;
            }

            openButton.onClick.AddListener(() => panel.SetActive(true));
            closeButton.onClick.AddListener(() => panel.SetActive(false));

            Refresh();
            panel.SetActive(false);
        }

        private void Select(string id)
        {
            _selection.Select(id);
            Refresh();
        }

        private void Refresh()
        {
            foreach (var card in _cards)
                card.SetSelected(card.CharacterId == _selection.CurrentId);
        }
    }
}