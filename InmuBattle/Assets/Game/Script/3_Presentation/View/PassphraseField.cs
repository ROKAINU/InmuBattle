using TMPro;
using UnityEngine;
using Game.Application.Contracts;

namespace Game.Presentation.View
{
    /// <summary>あいことばのInputFieldに付ける</summary>
    [RequireComponent(typeof(TMP_InputField))]
    public sealed class PassphraseField : MonoBehaviour
    {
        private void Awake()
        {
            var field = GetComponent<TMP_InputField>();

            // 半角英数字だけ入力できるようにする
            field.contentType = TMP_InputField.ContentType.Alphanumeric;

            MatchPassphrase.Value = field.text;
            field.onValueChanged.AddListener(text => MatchPassphrase.Value = text);
        }
    }
}