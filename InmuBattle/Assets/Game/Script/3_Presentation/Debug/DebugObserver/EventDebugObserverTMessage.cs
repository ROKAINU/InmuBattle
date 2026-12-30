#if UNITY_EDITOR || DEVELOPMENT_BUILD
#nullable enable
using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using MessagePipe;
using Game.Kernel;

namespace Game.Presentation
{
    public sealed class EventDebugObserver<TMessage> : IAsyncStartable, IDisposable
    {
        private readonly IAsyncSubscriber<TMessage> _subscriber;
        private readonly string _label;
        private IDisposable? _disposable;

        private static readonly PropertyInfo[] _properties =
            typeof(TMessage).GetProperties();

        public EventDebugObserver(IAsyncSubscriber<TMessage> subscriber, string label = "")
        {
            _subscriber = subscriber;
            _label = string.IsNullOrEmpty(label) ? typeof(TMessage).Name : label;
        }

        public UniTask StartAsync(CancellationToken ct)
        {
            _disposable = _subscriber.Subscribe((msg, _) =>
            {
                Log($"[{_label}] {FormatMessage(msg)}");
                return UniTask.CompletedTask;
            });

            Log($"[{_label}] 監視開始");
            return UniTask.CompletedTask;
        }

        private static string FormatMessage(TMessage message)
        {
            if (_properties.Length == 0)
                return typeof(TMessage).Name;

            return string.Join(
                ", ",
                _properties.Select(p => $"{p.Name}={p.GetValue(message)}"));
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