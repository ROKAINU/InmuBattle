#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Kernel
{
    /// <summary>
    /// 汎用オブジェクトプール（Queue + HashSet ベース）。
    /// O(1) の Get/Return を実現し、高効率なオブジェクト再利用を提供。
    ///
    /// ライフサイクル:
    ///   Get()             → onGet     が呼ばれる
    ///   Return()          → onReturn  が呼ばれる（Active → Available の遷移のみ）
    ///   Clear()/Dispose() → onDestroy が呼ばれる（全オブジェクトのクリーンアップ）
    ///
    /// 例（Unity GameObject）:
    ///   new ObjectPool&lt;GameObject&gt;(
    ///       factory,
    ///       onGet:     go => go.SetActive(true),
    ///       onReturn:  go => go.SetActive(false),
    ///       onDestroy: UnityEngine.Object.Destroy);
    ///
    /// ⚠️ シングルスレッド（Unity メインスレッド）のみ対応。
    /// ⚠️ Clear()/Dispose() 中は Get/Return/ReturnAll/Preload を呼べません。
    /// </summary>
    public sealed class ObjectPool<T> : IDisposable where T : class
    {
        // typeof(T).Name はリフレクションを伴うため、ログ呼び出し毎の評価を避けてキャッシュする
        private static readonly string TypeName = typeof(T).Name;

        private readonly Func<T>    _factory;
        private readonly Action<T>? _onGet;
        private readonly Action<T>? _onReturn;
        private readonly Action<T>? _onDestroy;
        private readonly Queue<T>   _available;
        private readonly HashSet<T> _active;
        private readonly ILogger    _logger;
        private bool _isDisposed;
        private bool _isClearing;

        public int AvailableCount => _available.Count;
        public int ActiveCount    => _active.Count;
        public int TotalCount     => _available.Count + _active.Count;

        /// <param name="factory">
        ///     オブジェクトを生成するファクトリ。null を返してはいけません。
        /// </param>
        /// <param name="onGet">
        ///     Get() でオブジェクトを取り出す直前に呼ばれます。
        ///     例: GameObject.SetActive(true)
        /// </param>
        /// <param name="onReturn">
        ///     Return() でオブジェクトを Available に戻す直前に呼ばれます。
        ///     例: GameObject.SetActive(false)
        ///     ⚠️ Clear()/Dispose() では呼ばれません。onDestroy を使ってください。
        /// </param>
        /// <param name="onDestroy">
        ///     Clear()/Dispose() で全オブジェクトを破棄するときに呼ばれます。
        ///     Active/Available の区別なく全件対象です。
        ///     例: UnityEngine.Object.Destroy
        /// </param>
        /// <param name="initialCapacity">内部 Queue/HashSet の初期容量。</param>
        /// <param name="logger">ロガー。null の場合は NullLogger を使用。</param>
        public ObjectPool(
            Func<T>    factory,
            Action<T>? onGet          = null,
            Action<T>? onReturn       = null,
            Action<T>? onDestroy      = null,
            int        initialCapacity = 10,
            ILogger?   logger          = null)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            if (initialCapacity < 0)
                throw new ArgumentException(
                    "Initial capacity must be non-negative.", nameof(initialCapacity));

            _factory   = factory;
            _onGet     = onGet;
            _onReturn  = onReturn;
            _onDestroy = onDestroy;
            _available = new Queue<T>(initialCapacity);
            _active    = new HashSet<T>();
            _logger    = logger ?? new NullLogger();
        }

        // ─────────────────────────────────────────────────────────────────
        // Preload
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// プールを事前に count 個のオブジェクトで初期化します。
        /// 複数回呼ぶと累積されます。
        ///
        /// ⚠️ factory が例外を投げた場合、それまでに生成されたオブジェクトに対して
        ///    IDisposable.Dispose() を呼び出してからリスローします。
        /// </summary>
        public void Preload(int count)
        {
            ThrowIfDisposed();
            ThrowIfClearing("Preload");

            if (count < 0)
                throw new ArgumentException("Count must be non-negative.", nameof(count));

            var created = new List<T>(count);
            try
            {
                for (int i = 0; i < count; i++)
                {
                    var obj = _factory();
                    if (obj == null)
                        throw new InvalidOperationException(
                            $"[ObjectPool<{TypeName}>] Factory returned null during Preload.");
                    created.Add(obj);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"[ObjectPool<{TypeName}>] Preload failed at {created.Count}/{count}. {ex.Message}");

                // 生成済みオブジェクトをクリーンアップ（T が IDisposable の場合のリーク防止）
                foreach (var obj in created)
                    (obj as IDisposable)?.Dispose();

                throw;
            }

            foreach (var obj in created)
                _available.Enqueue(obj);
        }

        // ─────────────────────────────────────────────────────────────────
        // Get
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// オブジェクトを取得します（O(1)）。
        /// プールが空の場合は factory で新規生成します。
        /// onGet が例外を投げた場合、オブジェクトは Available に戻されます（ロールバック）。
        /// </summary>
        public T Get()
        {
            ThrowIfDisposed();
            ThrowIfClearing("Get");

            T obj;

            if (_available.Count > 0)
            {
                obj = _available.Dequeue();
            }
            else
            {
                try
                {
                    obj = _factory();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        $"[ObjectPool<{TypeName}>] Factory failed to create object: {ex.Message}");
                    throw;
                }

                if (obj == null)
                    throw new InvalidOperationException(
                        $"[ObjectPool<{TypeName}>] Factory returned null.");
            }

            _active.Add(obj);

            try
            {
                _onGet?.Invoke(obj);
            }
            catch
            {
                // onGet 失敗時はオブジェクトをプールに戻してロールバック
                _active.Remove(obj);
                _available.Enqueue(obj);
                throw;
            }

            return obj;
        }

        // ─────────────────────────────────────────────────────────────────
        // Return
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// オブジェクトをプールに戻します（O(1)）。
        /// onReturn が呼ばれるのは Active → Available の遷移時のみです。
        ///
        /// ⚠️ onReturn が例外を投げた場合、オブジェクトは Available に追加されません。
        ///    壊れた状態のオブジェクトを再利用させないための安全策です。
        ///    TotalCount は 1 減少しますが、不整合よりも安全を優先しています。
        /// </summary>
        public void Return(T obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            ThrowIfDisposed();
            ThrowIfClearing("Return");

            if (!_active.Remove(obj))
                throw new InvalidOperationException(
                    $"[ObjectPool<{TypeName}>] Object was not acquired from this pool.");

            // onReturn 失敗時は _available に追加しない（壊れたオブジェクトの再利用防止）
            _onReturn?.Invoke(obj);
            _available.Enqueue(obj);
        }

        // ─────────────────────────────────────────────────────────────────
        // ReturnAll
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// すべての Active オブジェクトを Return でプールに戻します。
        /// onReturn が Get() を呼んでも対応します（新たに Active になったオブジェクトも処理）。
        /// </summary>
        public void ReturnAll()
        {
            ThrowIfDisposed();
            ThrowIfClearing("ReturnAll");

            if (_active.Count == 0)
                return;

            var errors = 0;

            // 初期 snapshot を取り、まず一括で Return を試みる
            var toReturn = new List<T>(_active);
            foreach (var obj in toReturn)
                TryReturn(obj, ref errors);

            // onReturn 内で Get() が呼ばれて新たな Active が生じた場合に対処
            if (_active.Count > 0)
                ReturnRemaining(ref errors);

            if (errors > 0)
                _logger.LogWarning(
                    $"[ObjectPool<{TypeName}>] ReturnAll completed with {errors} error(s).");
        }

        /// <summary>
        /// 残りの Active オブジェクトを Return します（試行総数による無限ループ検出付き）。
        /// </summary>
        private void ReturnRemaining(ref int errors)
        {
            // onReturn が「Return したら Get() する」を繰り返す場合、
            // Active.Count が変化し続けるため「進捗なし回数」では検出できない。
            // 試行の絶対上限でキャップする。
            const int maxTotalAttempts = 10_000;
            var totalAttempts = 0;

            while (_active.Count > 0)
            {
                if (totalAttempts >= maxTotalAttempts)
                {
                    _logger.LogError(
                        $"[ObjectPool<{TypeName}>] ReturnAll exceeded {maxTotalAttempts} attempts. " +
                        $"Remaining active: {_active.Count}. Aborting. " +
                        $"onReturn callback may be causing infinite Get/Return cycle.");
                    break;
                }

                var toReturn = new List<T>(_active);
                foreach (var obj in toReturn)
                {
                    totalAttempts++;
                    TryReturn(obj, ref errors);
                }
            }
        }

        private void TryReturn(T obj, ref int errors)
        {
            try
            {
                Return(obj);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"[ObjectPool<{TypeName}>] Error returning object: {ex.Message}");
                errors++;
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Clear
        // ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// プール内の全オブジェクト（Available + Active）を破棄します。
        /// Active オブジェクトに対して onReturn は呼ばれません。
        /// Active/Available 問わず全オブジェクトに対して onDestroy が呼ばれます。
        /// </summary>
        public void Clear()
        {
            ThrowIfDisposed();

            if (_isClearing)
                throw new InvalidOperationException(
                    $"[ObjectPool<{TypeName}>] Clear is already in progress. Nested Clear is not allowed.");

            _isClearing = true;
            try
            {
                // Available オブジェクトを破棄
                while (_available.Count > 0)
                    InvokeOnDestroy(_available.Dequeue());

                // Active オブジェクトを破棄
                // NOTE: onReturn は呼ばない。
                //       Clear はライフサイクル終了であり、再利用（Return）の遷移ではないため。
                var activeSnapshot = _active.ToList();
                _active.Clear();

                foreach (var obj in activeSnapshot)
                    InvokeOnDestroy(obj);
            }
            finally
            {
                _isClearing = false;
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Dispose
        // ─────────────────────────────────────────────────────────────────

        public void Dispose()
        {
            if (_isDisposed)
                return;

            try
            {
                Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"[ObjectPool<{TypeName}>] Error during Dispose: {ex.Message}");
            }
            finally
            {
                _isDisposed = true;
                GC.SuppressFinalize(this);
            }
        }

        // ─────────────────────────────────────────────────────────────────
        // Private helpers
        // ─────────────────────────────────────────────────────────────────

        private void InvokeOnDestroy(T obj)
        {
            try
            {
                _onDestroy?.Invoke(obj);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"[ObjectPool<{TypeName}>] Error in onDestroy: {ex.Message}");
            }
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(ObjectPool<T>));
        }

        private void ThrowIfClearing(string methodName)
        {
            if (_isClearing)
                throw new InvalidOperationException(
                    $"[ObjectPool<{TypeName}>] Cannot {methodName}() while Clear() is in progress.");
        }
    }
}