#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Presentation.View
{
    /// <summary>
    /// カードの表示用データ。
    /// </summary>
    [Serializable]
    public sealed class CardVisual
    {
        [SerializeField] private string name = "";
        [SerializeField, TextArea] private string description = "";
        [SerializeField] private Sprite? illustration;

        public string Name => name;
        public string Description => description;
        public Sprite? Illustration => illustration;
    }

    /// <summary>
    /// キャラクターIDとカードIDの組み合わせから、
    /// カードの表示用データを取得するScriptableObject。
    /// </summary>
    [CreateAssetMenu(
        fileName = "CardVisuals",
        menuName = "Game/Card Visuals")]
    public sealed class CardVisualSO : ScriptableObject
    {
        [Serializable]
        private sealed class Entry
        {
            public int cardId;
            public CardVisual visual = new CardVisual();
        }

        [Serializable]
        private sealed class Character
        {
            public string characterId = "";
            public List<Entry> cards = new List<Entry>();
            public Sprite? cardBack;
        }

        [Header("デフォルト設定")]
        [SerializeField] private CardVisual defaultVisual = new CardVisual();
        [Header("全キャラ共通のカード")]
        [SerializeField] private List<Entry> commonCards = new List<Entry>();

        [Header("キャラクター別カード設定")]
        [SerializeField] private List<Character> characters =
            new List<Character>();

        private Dictionary<(string characterId, int cardId), CardVisual>? _map;

        /// <summary>
        /// キャラクターIDとカードIDからカードの表示用データを取得する。
        /// 登録されていない場合はdefaultVisualを返す。
        /// </summary>
        public CardVisual Get(string characterId, int cardId)
        {
            BuildMapIfNeeded();

            // 1. キャラ専用があれば使う
            if (_map!.TryGetValue((characterId, cardId), out var visual))
                return visual;

            // 2. なければ全キャラ共通、3. それもなければデフォルト
            var common = commonCards.Find(entry => entry.cardId == cardId);
            return common != null ? common.visual : defaultVisual;
        }

        public Sprite? GetCardBack(string characterId)
            => characters.Find(c => c.characterId == characterId)?.cardBack;

        /// <summary>
        /// Inspectorの設定を辞書に変換する。
        /// </summary>
        private void BuildMapIfNeeded()
        {
            if (_map != null)
                return;

            _map = new Dictionary<(string characterId, int cardId), CardVisual>();

            foreach (var character in characters)
            {
                foreach (var entry in character.cards)
                {
                    // 同じキャラクターIDとカードIDが重複した場合、
                    // 後に登録されたデータを優先する。
                    _map[(character.characterId, entry.cardId)] = entry.visual;
                }
            }
        }

        /// <summary>
        /// Inspectorで値が変更された場合、辞書を再構築する。
        /// </summary>
        private void OnValidate()
        {
            _map = null;
        }
    }
}