#if UNITY_EDITOR || DEVELOPMENT_BUILD
#nullable enable
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using R3;
using Game.Kernel;
using Game.Kernel.Utils.R3;

namespace Game.Presentation
{
    /// <summary>
    /// Store の状態変化をログ出力するデバッグ用オブザーバー。
    /// データ層のみ完成した段階での動作確認に使用する。
    /// EditorビルドとDevelopmentビルドのみ有効。
    /// </summary>
    public sealed class StoreDebugObserver<T> : IAsyncStartable, IDisposable
    {
        private readonly Store<T> _store;
        private readonly string _label;
        private IDisposable? _disposable;

        public StoreDebugObserver(Store<T> store, string label = "")
        {
            _store = store;
            _label = string.IsNullOrEmpty(label) ? typeof(T).Name : label;
        }

        public UniTask StartAsync(CancellationToken ct)
        {
            _disposable = _store.State.Subscribe(state =>
                Log($"[{_label}] {state}"));

            Log($"[{_label}] 監視開始");
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            _disposable?.Dispose();
            Log($"[{_label}] 監視終了");
        }

        private static void Log(string message)
            => UnityEngine.Debug.Log($"<color=cyan>[DEBUG]</color> {message}");
    }
}
#endif