using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Presentation.View
{
    public class ScreenFader : MonoBehaviour
    {
        private Image fadeImage;
        private Canvas fadeCanvas;
        private CancellationTokenSource currentCts;

        void Awake()
        {
            CreateFadeCanvas();
        }

        private void OnDestroy()
        {
            currentCts?.Cancel();
            currentCts?.Dispose();
        }

        private void CreateFadeCanvas()
        {
            if (fadeCanvas != null)
                return;

            // Canvas生成
            GameObject canvasObj = new GameObject("FadeCanvas");
            fadeCanvas = canvasObj.AddComponent<Canvas>();
            fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            DontDestroyOnLoad(canvasObj);

            // Image生成（真っ黒）
            GameObject imgObj = new GameObject("FadeImage");
            imgObj.transform.SetParent(canvasObj.transform, false);

            fadeImage = imgObj.AddComponent<Image>();
            fadeImage.color = new Color(0, 0, 0, 0);  // 最初は透明
            fadeImage.raycastTarget = false;

            // 全画面にフィット
            RectTransform rect = fadeImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // フェードイン（黒 → 透明）
        public UniTask FadeIn(float duration) => StartFade(1f, 0f, duration);

        // フェードアウト（透明 → 黒）
        public UniTask FadeOut(float duration) => StartFade(0f, 1f, duration);

        private async UniTask StartFade(float from, float to, float duration)
        {
            // 前回のフェードが進行中ならキャンセル
            currentCts?.Cancel();
            currentCts?.Dispose();
            currentCts = new CancellationTokenSource();

            try
            {
                await FadeRoutine(from, to, duration, currentCts.Token);
            }
            catch (OperationCanceledException)
            {
                // 新しいフェードに置き換えられた場合は正常系として無視
            }
        }

        private async UniTask FadeRoutine(float from, float to, float duration, CancellationToken ct)
        {
            float t = 0f;
            Color c = fadeImage.color;
            fadeImage.raycastTarget = true;

            while (t < duration)
            {
                ct.ThrowIfCancellationRequested();

                t += Time.deltaTime;
                float alpha = Mathf.Lerp(from, to, t / duration);
                fadeImage.color = new Color(c.r, c.g, c.b, alpha);

                await UniTask.Yield();
            }

            fadeImage.color = new Color(c.r, c.g, c.b, to);
            fadeImage.raycastTarget = false;
        }

        /// <summary>
        /// 即座にアルファ値を変更する。
        /// </summary>
        /// <param name="alpha">設定する透明度</param>
        public void SetImmediateAlpha(float alpha)
        {
            currentCts?.Cancel();
            currentCts?.Dispose();
            currentCts = null;

            Color c = fadeImage.color;
            fadeImage.color = new Color(c.r, c.g, c.b, alpha);
            fadeImage.raycastTarget = alpha > 0f;
        }
    }
}