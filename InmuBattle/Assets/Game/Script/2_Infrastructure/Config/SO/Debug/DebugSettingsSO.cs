#if UNITY_EDITOR || DEVELOPMENT_BUILD
#nullable enable
using UnityEngine;

namespace Game.Infrastructure
{
    [CreateAssetMenu(
        menuName = "Game/Debug/DebugSettings",
        fileName = "DebugSettings")]
    public sealed class DebugSettingsSO : ScriptableObject
    {
        [SerializeField] private bool enableStoreObserver = true;
        [SerializeField] private bool enableEventObserver = true;

        public bool EnableStoreObserver => enableStoreObserver;
        public bool EnableEventObserver => enableEventObserver;
    }
}
#endif