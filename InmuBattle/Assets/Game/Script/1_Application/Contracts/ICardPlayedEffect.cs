using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Application.Contracts
{
    /// <summary>カードが使われたときの演出</summary>
    public interface ICardPlayedEffect
    {
        UniTask PlayAsync(string characterId, int cardId, bool mine, CancellationToken ct);
    }
}