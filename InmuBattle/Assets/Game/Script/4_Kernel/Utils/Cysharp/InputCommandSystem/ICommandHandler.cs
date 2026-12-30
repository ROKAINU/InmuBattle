using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Kernel.Utils.Cysharp
{
    public interface ICommandHandler<TCommand>
    {
        /// <summary>
        /// 状態を変更し、成功/失敗のみを返すコマンド用ハンドラー
        /// 値を返す必要が生じた場合はこのインターフェースを拡張するのではなく、
        /// 別途 IQueryHandler&lt;TQuery, TResult&gt; のような読み取り専用の仕組みをそのとき設計する（CQS）
        /// </summary>
        UniTask<CommandResult> HandleAsync(TCommand command, CancellationToken token);
    }
}