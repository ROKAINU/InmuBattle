using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using Game.Application.Runner;

namespace Game.Infrastructure.LifetimeScopes
{
    public sealed class TitleExecutorEntryPoint : IAsyncStartable
    {
        private readonly TitleExecutor _executor;
        
        public TitleExecutorEntryPoint(
            TitleExecutor executor)
        {
            _executor = executor;
        }

        public async UniTask StartAsync(CancellationToken ct)
        {
            // Application層の Pure なロジックを実行
            await _executor.ExecuteAsync(ct);
        }
    }
}