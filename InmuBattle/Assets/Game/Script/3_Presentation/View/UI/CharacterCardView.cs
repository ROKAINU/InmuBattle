using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation
{
    /// <summary>キャラ1人分のカード。Prefab に付ける</summary>
    public sealed class CharacterCardView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image portraitImage;
        [SerializeField] private GameObject selectedFrame;

        public string CharacterId { get; private set; }

        public void Setup(string id, Sprite portrait, Action<string> onClick)
        {
            CharacterId = id;
            portraitImage.sprite = portrait;
            portraitImage.preserveAspect = true;
            button.onClick.AddListener(() => onClick(id));
        }

        public void SetSelected(bool selected) => selectedFrame.SetActive(selected);
    }
}