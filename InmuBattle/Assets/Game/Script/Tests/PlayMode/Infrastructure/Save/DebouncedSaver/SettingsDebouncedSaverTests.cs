#nullable enable
// ============================================================
// モード: PlayMode
// 理由:
//   - UniTask.Delay が Unity PlayerLoop (Update timing) に依存
//   - debounce の実時間挙動（500ms待機・キャンセル）を検証するため
//   - Store<T> が R3 ReactiveProperty ベースで Unity ランタイムが必要
// ============================================================

using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using UnityEngine.TestTools;
using Game.Application.Contracts;
using Game.Domain;
using Game.Infrastructure.Save;
using Game.Kernel;
using Game.Kernel.Utils.R3;

namespace Game.Infrastructure.PlayTests
{
    [TestFixture]
    public class SettingsDebouncedSaverTests
    {
        // -------------------------------------------------------
        // debounce 遅延より少し長い待機時間（余裕を持たせる）
        // -------------------------------------------------------
        private static readonly TimeSpan DebounceDelay    = TimeSpan.FromMilliseconds(500);
        private static readonly TimeSpan WaitAfterDebounce = TimeSpan.FromMilliseconds(700);
        private static readonly TimeSpan WaitBeforeDebounce = TimeSpan.FromMilliseconds(200);

        // -------------------------------------------------------
        // フィールド
        // -------------------------------------------------------
        private ISaveService          _saveService  = default!;
        private Store<GameSettingState> _store       = default!;
        private SettingsDebouncedSaver  _sut         = default!;

        // -------------------------------------------------------
        // セットアップ / ティアダウン
        // -------------------------------------------------------
        [SetUp]
        public void SetUp()
        {
            _saveService = Substitute.For<ISaveService>();
            _saveService
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);

            _store = new Store<GameSettingState>(new GameSettingState());
            _sut   = new SettingsDebouncedSaver(_saveService, _store);
        }

        [TearDown]
        public void TearDown()
        {
            _sut.Dispose();
            _store.Dispose();
        }

        // -------------------------------------------------------
        // Start() — 購読開始
        // -------------------------------------------------------

        /// <summary>
        /// Start() 直後は状態変化がないため SaveSettings は呼ばれない
        /// </summary>
        [UnityTest]
        public IEnumerator Start_状態変化なし_Saveは呼ばれない()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        // -------------------------------------------------------
        // Debounce — 単発変更
        // -------------------------------------------------------

        /// <summary>
        /// 状態変更から 500ms 経過後に SaveSettings が1回呼ばれる
        /// </summary>
        [UnityTest]
        public IEnumerator 状態変更後_Debounce経過後_Saveが1回呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.8f)));

            // debounce 経過前は呼ばれていない
            await UniTask.Delay(WaitBeforeDebounce);
            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());

            // debounce 経過後は1回呼ばれる
            await UniTask.Delay(WaitAfterDebounce);
            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// 保存されるデータが最新の状態と一致する
        /// </summary>
        [UnityTest]
        public IEnumerator 状態変更後_保存されるデータが最新値と一致する()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.6f), seVolume: new AudioVolume(0.4f)));

            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(
                    Arg.Is<SettingSaveData>(d =>
                        Math.Abs(d.BGMVolume - 0.6f) < 1e-5f &&
                        Math.Abs(d.SEVolume  - 0.4f) < 1e-5f),
                    Arg.Any<CancellationToken>());
        });

        // -------------------------------------------------------
        // Debounce — 連続変更（キャンセル挙動）
        // -------------------------------------------------------

        /// <summary>
        /// 短時間に複数回変更しても最後の変更から500ms後に1回だけ保存される
        /// </summary>
        [UnityTest]
        public IEnumerator 連続変更後_最後の変更からDebounce経過後_Saveが1回だけ呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            // 200ms 間隔で3回変更（合計400ms < debounce 500ms）
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.1f)));
            await UniTask.Delay(WaitBeforeDebounce);

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.5f)));
            await UniTask.Delay(WaitBeforeDebounce);

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.9f)));

            // まだ debounce 経過前
            await UniTask.Delay(WaitBeforeDebounce);
            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());

            // 最後の変更から debounce 経過
            await UniTask.Delay(WaitAfterDebounce);
            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// 連続変更後に保存されるデータは最後の状態の値
        /// </summary>
        [UnityTest]
        public IEnumerator 連続変更後_保存されるデータは最後の変更値()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.1f)));
            await UniTask.Delay(WaitBeforeDebounce);
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.99f)));

            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(
                    Arg.Is<SettingSaveData>(d => Math.Abs(d.BGMVolume - 0.99f) < 1e-5f),
                    Arg.Any<CancellationToken>());
        });

        // -------------------------------------------------------
        // 同値変更（スキップ）
        // -------------------------------------------------------

        /// <summary>
        /// 同じ値への変更は保存をトリガーしない
        /// </summary>
        [UnityTest]
        public IEnumerator 同じ値への変更_Saveは呼ばれない()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();

            var currentBgm = _store.State.CurrentValue.BGMVolume.Value;
            var currentSe  = _store.State.CurrentValue.SEVolume.Value;

            // 同値で Dispatch
            _store.Dispatch(s => s.With(
                bgmVolume: new AudioVolume(currentBgm),
                seVolume:  new AudioVolume(currentSe)));

            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        // -------------------------------------------------------
        // FlushAsync — 即時保存
        // -------------------------------------------------------

        /// <summary>
        /// FlushAsync を呼ぶと debounce を待たずに即座に保存される
        /// </summary>
        [UnityTest]
        public IEnumerator FlushAsync_Debounce待たずに即座にSaveされる()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.7f)));

            // debounce 経過前に Flush
            await UniTask.Delay(WaitBeforeDebounce);
            await _sut.FlushAsync();

            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// FlushAsync 後の debounce 期間中に追加 Save は呼ばれない
        /// （FlushAsync が ScheduledSave をキャンセルするため）
        /// </summary>
        [UnityTest]
        public IEnumerator FlushAsync後_Debounce経過しても追加Saveは呼ばれない()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.7f)));

            await UniTask.Delay(WaitBeforeDebounce);
            await _sut.FlushAsync();

            // debounce 分さらに待機しても追加呼び出しなし（合計1回のみ）
            await UniTask.Delay(WaitAfterDebounce);
            await _saveService
                .Received(1)
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// FlushAsync に渡したキャンセルトークンでキャンセルすると
        /// OperationCanceledException が伝播する
        /// </summary>
        [UnityTest]
        public IEnumerator FlushAsync_キャンセルトークンで中断できる()
            => UniTask.ToCoroutine(async () =>
        {
            _saveService
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>())
                .Returns(async callInfo =>
                {
                    var ct = callInfo.Arg<CancellationToken>();
                    await UniTask.Delay(300, cancellationToken: ct);
                });

            _sut.Start();
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.5f)));

            using var cts = new CancellationTokenSource();
            var flushTask = _sut.FlushAsync(cts.Token);

            cts.Cancel();

            Func<Task> act = () => flushTask.AsTask();
            await act.Should().ThrowAsync<OperationCanceledException>();
        });

        // -------------------------------------------------------
        // Dispose — リソース解放
        // -------------------------------------------------------

        /// <summary>
        /// Dispose 後は状態変更があっても Save は呼ばれない（購読解除済み）
        /// </summary>
        [UnityTest]
        public IEnumerator Dispose後_状態変更しても_Saveは呼ばれない()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();
            _sut.Dispose();

            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.3f)));

            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// Dispose 中にスケジュールされていた保存はキャンセルされる
        /// </summary>
        [UnityTest]
        public IEnumerator Dispose_スケジュール済みのSaveをキャンセルする()
            => UniTask.ToCoroutine(async () =>
        {
            _sut.Start();
            _store.Dispatch(s => s.With(bgmVolume: new AudioVolume(0.5f)));

            // debounce 経過前に Dispose
            await UniTask.Delay(WaitBeforeDebounce);
            _sut.Dispose();

            // debounce が経過しても呼ばれていない
            await UniTask.Delay(WaitAfterDebounce);

            await _saveService
                .DidNotReceive()
                .SaveSettingsDataAsync(Arg.Any<SettingSaveData>(), Arg.Any<CancellationToken>());
        });

        /// <summary>
        /// Dispose を複数回呼んでも例外が出ない
        /// </summary>
        [Test]
        public void Dispose_複数回呼んでも例外が出ない()
        {
            _sut.Start();

            Action act = () =>
            {
                _sut.Dispose();
                _sut.Dispose();
            };

            act.Should().NotThrow();
        }
    }
}