using System.Threading;
using System.Threading.Tasks;
using Game.Domain;

namespace Game.Application.Contracts
{
    /// <summary>ゲーム内の各フェーズが実装するインターフェース</summary>
    public interface IInGamePhase
    {
        /// <summary>
        /// この状態へ遷移した直後に一度だけ呼び出されます。
        /// 初期化や開始時の処理を行います。
        /// </summary>
        void OnEnter();

        /// <summary>
        /// フェーズの毎フレーム更新
        /// </summary>
        /// <param name="dt">経過時間 DeltaTime</param>
        /// <param name="ct">キャンセル トークン</param>
        /// <returns>ゲーム終了結果。継続中は null</returns>
        Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct);

        /// <summary>
        /// この状態から遷移する直後に一度だけ呼び出されます。
        /// 終了時の処理を行います。
        /// </summary>
        void OnExit();
    }
}