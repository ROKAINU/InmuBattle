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
using Game.Infrastructure;
using Game.Infrastructure.MasterData;
using Game.Infrastructure.Save;
using Game.Infrastructure.Messaging;
using Game.Presentation;
using Game.Presentation.SceneTransition;
using Game.Presentation.View;
using Game.Kernel;
using Game.Kernel.Utils.R3;
using Game.Kernel.Utils.Cysharp;

namespace Game.Infrastructure.LifetimeScopes
{
    public class GameMainLifetimeScope : LifetimeScope
    {
        [SerializeField] private BGMSO bgmSO = null!;
        [SerializeField] private GameMainUIInstance gameMainUIInstance = null!;
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [SerializeField] private DebugSettingsSO? debugSettings;
#endif

        protected override void Configure(IContainerBuilder builder)
        {
            // ========================================
            // MasterData
            // ========================================
            builder.Register<IMasterDataRepository, MasterDataRepository>(Lifetime.Scoped);

            // ========================================
            // Domain層
            // ========================================
            builder.Register<Store<GameMainState>>(Lifetime.Scoped)
                .WithParameter(GameMainState.Default)
                .As<IStore<GameMainState>>().AsSelf();

            // ========================================
            // Application層：CommandProcessor
            // ========================================
            builder.Register<AsyncCommandQueue<GameCommand>, AsyncCommandQueue<GameCommand>>(Lifetime.Scoped);
            builder.Register<AddScoreCommandProcessor>(Lifetime.Scoped);
            builder.Register<ShowJsonCommandProcessor>(Lifetime.Scoped);
            builder.Register<ICommandHandler<GameCommand>>(
                container => new GameCommandHandler(
                    new IGameCommandProcessor[]
                    {
                        container.Resolve<AddScoreCommandProcessor>(),
                        container.Resolve<ShowJsonCommandProcessor>(),
                    },
                    container.Resolve<LoggerBase>()
                ),
                Lifetime.Scoped
            );

            // ========================================
            // Application層
            // ========================================
            
            // 開始時のGameState
            builder.Register<GameState>(Lifetime.Scoped).WithParameter(GameState.State.Playing);
            
            builder.Register<PausedPhase>(Lifetime.Scoped);
            builder.Register<PlayingPhase>(Lifetime.Scoped);
            builder.Register<GameMainLoop>(Lifetime.Scoped)
                .As<IGameLoop<GameMainLoopResult>>()
                .AsSelf();
            builder.Register<GameMainExecutor>(Lifetime.Scoped);
            builder.RegisterEntryPoint<GameMainExecutorEntryPoint>(Lifetime.Scoped);

            // ========================================
            // Infrastructure層
            // ========================================
            builder.Register<IInputService, RealInputService>(Lifetime.Scoped);
            builder.Register<ICommandEmitter, InputEmitter>(Lifetime.Scoped);

            // ========================================
            // Presentation層
            // ========================================
            builder.RegisterInstance(bgmSO);
            builder.RegisterInstance(gameMainUIInstance);
            builder.RegisterEntryPoint<GameMainPresenter>(Lifetime.Scoped);
            builder.Register<GameMainCommandBinder>(Lifetime.Scoped);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (debugSettings != null)
        {
            if (debugSettings.EnableStoreObserver)
            {
                builder.RegisterEntryPoint<StoreDebugObserver<GameMainState>>
                    (Lifetime.Scoped)
                    .WithParameter("label", "GameMainState");
            }
        }
#endif
        }
    }
}