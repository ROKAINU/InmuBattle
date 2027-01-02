using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Application.Contracts;

namespace Game.Presentation.View
{
    /// <summary>あいことばのInputFieldに付ける</summary>
    [RequireComponent(typeof(TMP_InputField))]
    public sealed class PassphraseField : MonoBehaviour
    {
        [SerializeField] private Button startButton = null!;
        [SerializeField] private GameObject hintText = null!;

        private void Awake()
        {
            var field = GetComponent<TMP_InputField>();

            // 半角英数字、最大12文字
            field.contentType = TMP_InputField.ContentType.Alphanumeric;
            field.characterLimit = 12;

            field.onValueChanged.AddListener(Apply);
            Apply(field.text);

            hintText.SetActive(false);
            field.onSelect.AddListener(_ => hintText.SetActive(true));
            field.onDeselect.AddListener(_ => hintText.SetActive(false));
        }

        private void Apply(string text)
        {
            MatchPassphrase.Value = text;

            // 空欄（ランダムマッチ）か4文字以上なら押せる
            startButton.interactable = text.Length == 0 || text.Length >= 4;
        }
    }
}