#nullable enable
using UnityEngine;
using VContainer;
using VContainer.Unity;
using MessagePipe;
using MessagePipe.VContainer;
using Game.Domain;
using Game.Application;
using Game.Application.Runner;
using Game.Presentation;
using Game.Presentation.View;

namespace Game.Infrastructure.LifetimeScopes
{
    public class ResultLifetimeScope : LifetimeScope
    {
        [SerializeField] private ResultUIInstance resultUIInstance = null!;
        [SerializeField] private BGMSO bgmSO = null!;

        protected override void Configure(IContainerBuilder builder)
        {
            // ========================================
            // Application層
            // ========================================
            builder.Register<ResultExecutor>(Lifetime.Scoped);
            builder.RegisterEntryPoint<ResultExecutorEntryPoint>(Lifetime.Scoped);

            // ========================================
            // Presentation層
            // ========================================
            builder.RegisterInstance(resultUIInstance);
            builder.RegisterInstance(bgmSO);
            builder.RegisterEntryPoint<ResultPresenter>(Lifetime.Scoped);
        }
    }
}