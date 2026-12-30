using System;

namespace Game.Domain
{
    public static class GameSettingStateReducer
    {
        public static Func<GameSettingState, GameSettingState> Initialize() => _ => GameSettingState.Default;

        public static Func<GameSettingState, GameSettingState> SetBGMVolume(AudioVolume value) => state => state.With(bgmVolume: value);
        public static Func<GameSettingState, GameSettingState> SetSEVolume(AudioVolume value) => state => state.With(seVolume: value);
    }
}