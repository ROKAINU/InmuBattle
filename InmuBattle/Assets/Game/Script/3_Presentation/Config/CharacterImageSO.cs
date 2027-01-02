using System;
using UnityEngine;

namespace Game.Presentation
{
    /// <summary>キャラID → 画像の対応表</summary>
    [CreateAssetMenu(menuName = "Game/Character Images", fileName = "CharacterImages")]
    public sealed class CharacterImageSO : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public string id;      // Characters.json の id と同じにする
            public Sprite sprite;
        }

        [SerializeField] private Entry[] entries;
        [SerializeField] private Sprite fallback; // 未登録のときに使う画像

        public Sprite Get(string id)
        {
            foreach (var entry in entries)
                if (entry.id == id && entry.sprite != null)
                    return entry.sprite;

            Debug.LogWarning($"キャラ画像が未登録です: {id}");
            return fallback;
        }
    }
}