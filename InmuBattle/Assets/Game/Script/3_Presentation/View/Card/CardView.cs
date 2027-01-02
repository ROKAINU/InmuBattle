#nullable enable
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>カード1枚分の表示と操作。カードのPrefabに付ける</summary>
    public sealed class CardView : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Button button = null!;
        [SerializeField] private TMP_Text nameText = null!;

        [Header("見た目")]
        [SerializeField] private TMP_Text descriptionText = null!;
        [SerializeField] private Image illustrationImage = null!;

        [Header("右上：効果量")]
        [SerializeField] private Image effectCircle = null!;
        [SerializeField] private TMP_Text effectText = null!;
        [SerializeField] private Sprite attackSprite = null!;
        [SerializeField] private Sprite blockSprite = null!;
        [SerializeField] private Sprite statusSprite = null!;
        [SerializeField] private Sprite energySprite = null!;

        [Header("下：コスト")]
        [SerializeField] private Image costCircle = null!;
        [SerializeField] private TMP_Text costText = null!;

        [Header("操作")]
        [SerializeField] private float hoverScale = 1.4f;
        [SerializeField, Range(0f, 1f)] private float playLine = 0.4f;

        private Action? _onPlay;
        private bool _canPlay;
        private bool _dragging;
        private Vector3 _homePosition;
        private int _homeIndex = -1; // -1なら拡大していない

        private RectTransform Rect => (RectTransform)transform;

        public void Set(Card card, CardVisual visual, bool canPlay,
            Func<CardEffect, int> amountOf, Action onPlay)
        {
            nameText.text = string.IsNullOrEmpty(visual.Name)
                ? card.Definition.Name
                : visual.Name;
            descriptionText.text = visual.Description;
            illustrationImage.sprite = visual.Illustration;

            SetEffect(card, amountOf);
            SetCost(card);

            button.interactable = canPlay;
            _canPlay = canPlay;
            _onPlay = onPlay;
            _homePosition = Rect.anchoredPosition3D;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // 他のカードをドラッグ中は拡大しない
            if (eventData.dragging || _homeIndex >= 0) return;

            _homeIndex = transform.GetSiblingIndex();
            transform.SetAsLastSibling();
            transform.localScale = Vector3.one * hoverScale;

            // 下端の位置を保つ（上下に震えるのを防ぐ）
            var lift = Rect.rect.height * (hoverScale - 1f) * Rect.pivot.y;
            Rect.anchoredPosition3D = _homePosition + Vector3.up * lift;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_dragging) ResetCard();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dragging = _canPlay;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragging) return;

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    Rect, eventData.position, eventData.pressEventCamera, out var point))
                Rect.position = point;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragging) return;
            _dragging = false;
            ResetCard();

            if (eventData.position.y > Screen.height * playLine)
                _onPlay?.Invoke();
        }

        private void ResetCard()
        {
            if (_homeIndex >= 0)
                transform.SetSiblingIndex(_homeIndex);
            _homeIndex = -1;

            transform.localScale = Vector3.one;
            Rect.anchoredPosition3D = _homePosition;
        }

        private void SetEffect(Card card, Func<CardEffect, int> amountOf)
        {
            var endTurnDamage = card.Definition.EndTurnDamage;
            bool isVisible;

            if (endTurnDamage > 0)
            {
                effectCircle.sprite = statusSprite;
                effectText.text = endTurnDamage.ToString();
                isVisible = true;
            }
            else
            {
                isVisible =
                    TryShow(card, CardEffectType.QueueAttack, attackSprite, amountOf)
                    || TryShow(card, CardEffectType.GainBlock, blockSprite, amountOf)
                    || TryShow(card, CardEffectType.GainEnergyNextTurn, energySprite, amountOf);
            }

            effectCircle.gameObject.SetActive(isVisible);
            effectText.gameObject.SetActive(isVisible);
        }

        private bool TryShow(Card card, CardEffectType type, Sprite sprite,
            Func<CardEffect, int> amountOf)
        {
            var found = false;
            var total = 0;

            foreach (var effect in card.Definition.Effects)
            {
                if (effect.Type != type) continue;
                found = true;
                total += amountOf(effect);
            }

            if (!found) return false;

            effectCircle.sprite = sprite;
            effectText.text = total.ToString();
            return true;
        }

        private void SetCost(Card card)
        {
            var hasCost = !card.Definition.IsUnplayable;
            costCircle.gameObject.SetActive(hasCost);
            costText.gameObject.SetActive(hasCost);
            if (hasCost)
                costText.text = card.Definition.Cost.ToString();
        }
    }
}