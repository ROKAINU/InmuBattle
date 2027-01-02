#nullable enable
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Application.Contracts;
using Game.Domain;

namespace Game.Presentation.View
{
    /// <summary>使われたカードを画面中央に表示する</summary>
    public sealed class CardPlayedEffectView : MonoBehaviour, ICardPlayedEffect
    {
        [SerializeField] private CanvasGroup group = null!;
        [SerializeField] private Image illustration = null!;
        [SerializeField] private TMP_Text nameText = null!;
        [SerializeField] private TMP_Text ownerText = null!;
        [SerializeField] private CardVisualSO visuals = null!;

        [SerializeField] private float fadeSeconds = 0.15f;
        [SerializeField] private float holdSeconds = 0.6f;

        private void Awake() => Hide();

        public async UniTask PlayAsync(
            string characterId, int cardId, bool mine, CancellationToken ct)
        {
            var visual = visuals.Get(characterId, cardId);

            nameText.text = string.IsNullOrEmpty(visual.Name)
                ? CardLibrary.Find(cardId).Name
                : visual.Name;
            ownerText.text = mine ? "あなた" : "相手";
            illustration.sprite = visual.Illustration;

            group.blocksRaycasts = true; // 演出中は操作させない
            await FadeAsync(0f, 1f, ct);
            await UniTask.Delay((int)(holdSeconds * 1000), cancellationToken: ct);
            await FadeAsync(1f, 0f, ct);
            Hide();
        }

        private void Hide()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        private async UniTask FadeAsync(float from, float to, CancellationToken ct)
        {
            for (var t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / fadeSeconds);
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }
            group.alpha = to;
        }
    }
}