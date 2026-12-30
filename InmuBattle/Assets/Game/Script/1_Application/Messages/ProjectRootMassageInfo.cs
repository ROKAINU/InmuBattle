using Game.Domain;

namespace Game.Application
{
    /// <summary>
    /// シーン遷移メッセージ
    /// </summary>
    public readonly struct TransitionSceneMessage
    {
        public SceneId TargetScene { get; }
        
        public TransitionSceneMessage(SceneId targetScene)
        {
            TargetScene = targetScene;
        }
    }
}