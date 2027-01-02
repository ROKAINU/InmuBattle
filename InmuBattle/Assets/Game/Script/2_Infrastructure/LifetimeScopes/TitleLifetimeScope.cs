#nullable enable
using UnityEngine;
using VContainer;
using VContainer.Unity;
using MessagePipe;
using MessagePipe.VContainer;
using Game.Domain;
using Game.Application;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Presentation;

namespace Game.Infrastructure.LifetimeScopes
{
    public class TitleLifetimeScope : LifetimeScope
    {
        [SerializeField] private BGMSO bgmSO = null!;
        [SerializeField] private CharacterSelectWindow characterSelectWindow = null!;

        protected override void Configure(IContainerBuilder builder)
        {
            // ========================================
            // Application層
            // ========================================
            builder.RegisterEntryPoint<TitlePresenter>(Lifetime.Scoped);
            builder.RegisterEntryPoint<TitleExecutorEntryPoint>(Lifetime.Scoped);
            builder.Register<TitleExecutor>(Lifetime.Scoped);

            // ========================================
            // Infrastructure層
            // ========================================
            builder.Register<CharacterSelection>(Lifetime.Scoped).As<ICharacterSelection>();

            // ========================================
            // Presentation層
            // ========================================
            builder.RegisterInstance(bgmSO);
            builder.RegisterComponent(characterSelectWindow);
        }
    }
}