#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Kernel.Utils.Cysharp
{
    public sealed class AsyncCommandQueue<TCommand>
    {
        private readonly Queue<TCommand> _queue = new();
        private readonly object _lock = new();
        private UniTaskCompletionSource<TCommand>? _signal;

        public void Enqueue(in TCommand command)
        {
            lock (_lock)
            {
                // 待機中のシグナルがあれば直接渡す（キューを経由しない）
                if (_signal != null)
                {
                    var s = _signal;
                    _signal = null;
                    s.TrySetResult(command);
                    return;
                }
                _queue.Enqueue(command);
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _queue.Clear();
            }
        }

        public bool TryDequeue(out TCommand command)
        {
            lock (_lock)
            {
                if (_queue.Count > 0)
                {
                    command = _queue.Dequeue();
                    return true;
                }
                command = default!;
                return false;
            }
        }

        public async UniTask<TCommand> NextAsync(CancellationToken token)
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();

                UniTaskCompletionSource<TCommand> signal;
                lock (_lock)
                {
                    if (_queue.Count > 0)
                        return _queue.Dequeue();

                    signal = new UniTaskCompletionSource<TCommand>();
                    _signal = signal;
                }

                try
                {
                    using (token.Register(() =>
                    {
                        lock (_lock)
                        {
                            // このシグナルがまだ現役の場合のみクリア
                            if (ReferenceEquals(_signal, signal))
                                _signal = null;
                        }
                        signal.TrySetCanceled(token);
                    }))
                    {
                        return await signal.Task;
                    }
                }
                catch (OperationCanceledException)
                {
                    // キャンセル時も _signal を確実にクリア
                    lock (_lock)
                    {
                        if (ReferenceEquals(_signal, signal))
                            _signal = null;
                    }
                    throw;
                }
            }
        }
    }
}