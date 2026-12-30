using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;
namespace Game.Application.Runner
{
    public interface IGameLoop<Result>
    {
        /// <summary>
        /// ゲームループを開始する。ループが終了したときに結果を返す。
        /// </summary>
        /// <param name="ct">ループをキャンセルするためのトークン</param>
        /// <returns>ゲームループの結果</returns>
        UniTask<Result> RunAsync(CancellationToken ct);
    }
}