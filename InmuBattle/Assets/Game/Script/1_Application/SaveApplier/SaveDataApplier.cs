using System.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;

namespace Game.Application
{
    public sealed class SaveDataApplier : ISaveDataApplier
    {
        private readonly IStore<GameGlobalState> _globalStore;
        private readonly IStore<GameSettingState> _settingStore;

        public SaveDataApplier(IStore<GameGlobalState> globalStore, IStore<GameSettingState> settingStore)
        {
            _globalStore = globalStore;
            _settingStore = settingStore;
        }

        /// <summary>
        /// ゲームのセーブデータをストアに適用する。セーブデータの内容に基づいて、ストアの状態を更新する。
        /// </summary>
        /// <param name="saveData">適用するゲームのセーブデータ</param>
        public Task ApplyGameDataToStoresAsync(GameSaveData saveData)
        {
            _globalStore.Dispatch(state => state.With(
                highScore: new Score(saveData.TestHighScore)));
            return Task.CompletedTask;
        }

        /// <summary>
        /// 設定のセーブデータをストアに適用する。セーブデータの内容に基づいて、ストアの状態を更新する。
        /// </summary>
        /// <param name="saveData">適用する設定のセーブデータ</param>
        public Task ApplySettingsDataToStoresAsync(SettingSaveData saveData)
        {
            _settingStore.Dispatch(state => state.With(
                seVolume:  new AudioVolume(saveData.SEVolume),
                bgmVolume: new AudioVolume(saveData.BGMVolume)));
            return Task.CompletedTask;
        }

        /// <summary>
        /// ゲームのセーブデータと設定のセーブデータをストアに適用する。セーブデータの内容に基づいて、ストアの状態を更新する。
        /// </summary>
        /// <param name="saveData">適用するゲームのセーブデータ</param>
        /// <param name="settingData">適用する設定のセーブデータ</param>
        public Task ApplyAllDataToStoresAsync(GameSaveData saveData, SettingSaveData settingData)
        {
            return Task.WhenAll(
                ApplyGameDataToStoresAsync(saveData),
                ApplySettingsDataToStoresAsync(settingData));
        }
    }
}