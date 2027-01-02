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
        [SerializeField] private CharacterVisualSO characterVisuals = null!;
        [SerializeField] private CardPlayedEffectView cardPlayedEffect = null!;

        
        [SerializeField] private DebugSettingsSO? debugSettings;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(new MatchSetUp(
                CharacterLibrary.Power,
                //CharacterLibrary.Drawer,
                CharacterLibrary.Drawer));

            

            builder.RegisterInstance(debugSettings != null
                ? debugSettings
                : ScriptableObject.CreateInstance<DebugSettingsSO>());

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
            builder.Register<ICommandHandler<GameCommand>, GameCommandHandler>(Lifetime.Scoped);
            builder.Register<BattleCommandProcessor>(Lifetime.Scoped);
            builder.Register<CharacterSelection>(Lifetime.Scoped).As<ICharacterSelection>();
            builder.Register<OnlineMatch>(Lifetime.Scoped)
                .As<IOnlineMatch>()
                .AsSelf();
            builder.RegisterInstance(new System.Random());
            builder.Register<IGameCommandProcessor[]>(
                resolver => new IGameCommandProcessor[]
                {
                    resolver.Resolve<OnlineMatch>(),
                },
                Lifetime.Scoped);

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

            builder.Register<ICommandEmitter, InputEmitter>(Lifetime.Scoped)
                .AsSelf();

            // ========================================
            // Presentation層
            // ========================================
            builder.RegisterInstance(bgmSO);
            builder.RegisterInstance(gameMainUIInstance);
            builder.RegisterEntryPoint<GameMainPresenter>(Lifetime.Scoped);
            builder.RegisterEntryPoint<GameMainHudPresenter>(Lifetime.Scoped);
            builder.Register<GameMainCommandBinder>(Lifetime.Scoped);
            builder.RegisterInstance(characterVisuals);
            builder.RegisterComponent(cardPlayedEffect).As<ICardPlayedEffect>();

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