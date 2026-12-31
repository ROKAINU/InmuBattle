#nullable enable
using UnityEngine;
using Game.Domain;

namespace Game.Infrastructure
{
    [CreateAssetMenu(
        menuName = "Game/Debug/DebugSettings",
        fileName = "DebugSettings")]
    public sealed class DebugSettingsSO : ScriptableObject
    {
        [SerializeField] private bool enableStoreObserver = true;
        [SerializeField] private bool enableEventObserver = true;
        [SerializeField] private bool controlBothPlayers = true;

        public bool EnableStoreObserver => enableStoreObserver;
        public bool EnableEventObserver => enableEventObserver;
        public bool ControlBothPlayers => controlBothPlayers;

        // オン: 手番側を操作する / オフ: 常に先攻を操作する
        public TurnOwner ViewerOf(GameMainState state)
            => controlBothPlayers ? state.ActiveTurn : TurnOwner.Player;
    }
}
