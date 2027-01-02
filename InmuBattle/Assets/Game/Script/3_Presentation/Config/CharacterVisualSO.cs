#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Presentation.View
{
    [Serializable]
    public sealed class CharacterVisual
    {
        public string characterId = ""; // "Power" など
        public Sprite? background;
        public Sprite? portrait;        // 立ち絵
        public AudioClip? bgm;          // 今は保持のみ
    }

    /// <summary>キャラIDから背景・立ち絵・音楽を引く辞書</summary>
    [CreateAssetMenu(fileName = "CharacterVisuals", menuName = "Game/Character Visuals")]
    public sealed class CharacterVisualSO : ScriptableObject
    {
        [SerializeField] private List<CharacterVisual> characters = new List<CharacterVisual>();

        public CharacterVisual? Get(string id)
            => characters.Find(c => c.characterId == id);
    }
}