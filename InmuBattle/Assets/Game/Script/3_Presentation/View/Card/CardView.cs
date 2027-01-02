#nullable enable
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>
    /// カード1枚分の表示。カードのPrefabに付ける。
    /// </summary>
    public sealed class CardView : MonoBehaviour
    {
        [SerializeField] private Button button = null!;
        [SerializeField] private TMP_Text nameText = null!;

        [Header("右上：効果量")]
        [SerializeField] private Image effectCircle = null!;
        [SerializeField] private TMP_Text effectText = null!;
        [SerializeField] private Sprite attackSprite = null!;
        [SerializeField] private Sprite blockSprite = null!;
        [SerializeField] private Sprite statusSprite = null!;
        [SerializeField] private Sprite energySprite = null!;

        [Header("見た目")]
        [SerializeField] private TMP_Text descriptionText = null!;
        [SerializeField] private Image illustrationImage = null!;

        [Header("下：コスト")]
        [SerializeField] private Image costCircle = null!;
        [SerializeField] private TMP_Text costText = null!;

        /// <summary>
        /// カードの表示内容を設定する。
        /// </summary>
        public void Set(
            Card card,
            CardVisual visual,
            bool canPlay,
            Func<CardEffect, int> amountOf,
            Action onClick)
        {
            // 名前が未登録なら、cards.jsonの名前を使う。
            nameText.text = string.IsNullOrEmpty(visual.Name)
                ? card.Definition.Name
                : visual.Name;

            descriptionText.text = visual.Description;
            illustrationImage.sprite = visual.Illustration;

            SetEffect(card, amountOf);
            SetCost(card);

            button.interactable = canPlay;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick());
        }

        /// <summary>
        /// カードの効果量を設定する。
        /// </summary>
        private void SetEffect(
            Card card,
            Func<CardEffect, int> amountOf)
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
                    TryShow(
                        card,
                        CardEffectType.QueueAttack,
                        attackSprite,
                        amountOf)
                    ||
                    TryShow(
                        card,
                        CardEffectType.GainBlock,
                        blockSprite,
                        amountOf)
                    ||
                    TryShow(
                        card,
                        CardEffectType.GainEnergyNextTurn,
                        energySprite,
                        amountOf);
            }

            effectCircle.gameObject.SetActive(isVisible);
            effectText.gameObject.SetActive(isVisible);
        }

        /// <summary>
        /// 指定した種類の効果があれば、丸と数値を設定する。
        /// </summary>
        private bool TryShow(
            Card card,
            CardEffectType type,
            Sprite sprite,
            Func<CardEffect, int> amountOf)
        {
            var found = false;
            var total = 0;
            var statusId = 0;

            foreach (var effect in card.Definition.Effects)
            {
                if (effect.Type != type)
                    continue;

                // 違う種類の状態異常は合計しない。
                if (found && effect.StatusId != statusId)
                    continue;

                found = true;
                statusId = effect.StatusId;
                total += amountOf(effect);
            }

            if (!found)
                return false;

            effectCircle.sprite = sprite;
            effectText.text = total.ToString();

            return true;
        }

        /// <summary>
        /// カードのコストを設定する。
        /// </summary>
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