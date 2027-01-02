using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Application.Contracts
{
    public interface IOnlineMatch
    {
        string MyCharacterId { get; }
        string OpponentCharacterId { get; }
        float TurnDeadline { get; }

        /// <summary>接続して、対戦の最初の状態が届くまで待つ</summary>
        UniTask ConnectAsync(CancellationToken ct);
        bool IsFirst { get; }
    }
}