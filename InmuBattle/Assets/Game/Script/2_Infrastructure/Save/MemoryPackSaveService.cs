#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MemoryPack;
using UnityEngine;
using Game.Application.Contracts;
using Game.Domain;
using Game.Kernel;

namespace Game.Infrastructure.Save
{
    public class MemoryPackSaveService : ISaveService
    {
        private readonly LoggerBase _logger;
        private readonly SaveMigrator _saveMigrator;
        private readonly string _savePath;
        private SaveFileRoot? _cache;
        private readonly SemaphoreSlim _writeLock = new(1, 1);

        public MemoryPackSaveService(
            LoggerBase logger,
            SaveMigrator saveMigrator)
        {
            _logger = logger;
            _saveMigrator = saveMigrator;
            _savePath = Path.Combine(UnityEngine.Application.persistentDataPath, "save.dat");
        }

        private async Task<SaveFileRoot> GetOrLoadRootAsync(CancellationToken ct)
        {
            if (_cache != null) return _cache;

            // ロード結果を一時変数に受けて、二重呼び出しでも既存キャッシュを優先する
            var loaded = await LoadRootAsync(ct);
            _cache ??= loaded;
            return _cache;
        }

        public async Task SaveGameDataAsync(
            GameSaveData saveData,
            CancellationToken ct = default)
        {
            var root = await GetOrLoadRootAsync(ct);
            root.GameData = saveData.ToSave();
            root.Version = SaveHub.CurrentVersionToSave();
            await SaveRootAsync(root, ct);
        }

        public async Task<GameSaveData> LoadGameDataAsync(CancellationToken ct = default)
        {
            var (gameData, _) = await LoadAndMigrateAsync(ct);
            return gameData;
        }

        public async Task SaveSettingsDataAsync(
            SettingSaveData saveData,
            CancellationToken ct = default)
        {
            var root = await GetOrLoadRootAsync(ct);
            root.SettingData = saveData.ToSave();
            root.Version = SaveHub.CurrentVersionToSave();
            await SaveRootAsync(root, ct);
        }

        public async Task<SettingSaveData> LoadSettingsDataAsync(CancellationToken ct = default)
        {
            var (_, settingsData) = await LoadAndMigrateAsync(ct);
            return settingsData;
        }

        public async Task InitializeAsync(CancellationToken ct = default)
        {
            _cache = null;
            var root = new SaveFileRoot();
            await SaveRootAsync(root, ct);
        }

        /// <summary>
        /// ロードしたデータに対してマイグレーションを適用する。
        /// GameDataとSettingDataはSaveMigratorの設計上セットで処理されるため、
        /// LoadGameDataAsync/LoadSettingsDataAsyncどちらから呼ばれても
        /// この内部メソッドが両方をまとめて扱う。
        /// マイグレーションが発生した場合は、PlayerPrefsSaveServiceと同様に
        /// その場でディスクへ上書き保存する。
        /// </summary>
        private async Task<(GameSaveData game, SettingSaveData settings)> LoadAndMigrateAsync(CancellationToken ct)
        {
            var root = await GetOrLoadRootAsync(ct);
 
            var rawGame = root.GameData.ToGame();
            var rawSettings = root.SettingData.ToGame();
 
            var (result, migratedGame, migratedSettings) =
                _saveMigrator.Migrate(root.Version.Major, rawGame, rawSettings);
 
            switch (result)
            {
                case SaveMigrator.MigrationResult.Success:
                    root.GameData = migratedGame.ToSave();
                    root.SettingData = migratedSettings.ToSave();
                    root.Version = SaveHub.CurrentVersionToSave();
                    await SaveRootAsync(root, ct);
                    return (migratedGame, migratedSettings);
 
                case SaveMigrator.MigrationResult.Downgrade:
                    // ダウングレードは対応不可 → リセット
                    _logger.LogError("[MemoryPackSaveService] Downgrade detected. Resetting save data.");
                    await InitializeAsync(ct);
                    return (GameSaveData.Default(), SettingSaveData.Default());
 
                case SaveMigrator.MigrationResult.AlreadyLatest:
                default:
                    return (rawGame, rawSettings);
            }
        }

        private async Task SaveRootAsync(
            SaveFileRoot root,
            CancellationToken ct)
        {
            await _writeLock.WaitAsync(ct);
            try
            {
                byte[] bytes = MemoryPackSerializer.Serialize(root);
                await File.WriteAllBytesAsync(_savePath, bytes, ct);
                _cache = root;  // 書き込み成功後にキャッシュを更新
            }
            catch (Exception ex)
            {
                _logger.LogException(ex, "[MemoryPackSaveService] Save failed.");
                throw;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        private async Task<SaveFileRoot> LoadRootAsync(CancellationToken ct)
        {
            if (!File.Exists(_savePath))
            {
                _logger.LogInfo("[MemoryPackSaveService] No save file found. Creating default.");
                var def = new SaveFileRoot();
                await SaveRootAsync(def, ct);
                return def;
            }

            try
            {
                byte[] bytes = await File.ReadAllBytesAsync(_savePath, ct);
                var root = MemoryPackSerializer.Deserialize<SaveFileRoot>(bytes);
                if (root == null)
                    throw new Exception("Save deserialize failed.");
                return root;
            }
            catch (Exception ex)
            {
                // 壊れたファイルをデフォルトで上書きして次回起動時の失敗を防ぐ
                _logger.LogException(ex, "[MemoryPackSaveService] Load failed. Overwriting with default.");
                var def = new SaveFileRoot();
                await SaveRootAsync(def, ct);
                return def;
            }
        }
    }
}