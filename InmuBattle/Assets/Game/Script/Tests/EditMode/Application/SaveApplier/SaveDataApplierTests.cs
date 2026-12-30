#nullable enable
using System.Threading.Tasks;
using FluentAssertions;
using Game.Application;
using Game.Application.Contracts;
using Game.Domain;
using Game.Kernel;
using NSubstitute;
using NUnit.Framework;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class SaveDataApplierTests
    {
        // -------------------------------------------------------
        // フィールド
        // -------------------------------------------------------
        private IStore<GameGlobalState>   _globalStore   = default!;
        private IStore<GameSettingState>  _settingStore  = default!;
        private SaveDataApplier           _sut           = default!;

        // -------------------------------------------------------
        // セットアップ / ティアダウン
        // -------------------------------------------------------
        [SetUp]
        public void SetUp()
        {
            _globalStore  = Substitute.For<IStore<GameGlobalState>>();
            _settingStore = Substitute.For<IStore<GameSettingState>>();

            _globalStore.CurrentState.Returns(new GameGlobalState());
            _settingStore.CurrentState.Returns(new GameSettingState());

            _globalStore
                .When(s => s.Dispatch(
                    Arg.Any<System.Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>()))
                .Do(call =>
                {
                    var reducer = call.Arg<System.Func<GameGlobalState, GameGlobalState>>();
                    var next    = reducer(_globalStore.CurrentState);
                    _globalStore.CurrentState.Returns(next);
                });

            _settingStore
                .When(s => s.Dispatch(
                    Arg.Any<System.Func<GameSettingState, GameSettingState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>()))
                .Do(call =>
                {
                    var reducer = call.Arg<System.Func<GameSettingState, GameSettingState>>();
                    var next    = reducer(_settingStore.CurrentState);
                    _settingStore.CurrentState.Returns(next);
                });

            _sut = new SaveDataApplier(_globalStore, _settingStore);
        }

        // -------------------------------------------------------
        // ApplyGameDataToStoresAsync
        // -------------------------------------------------------
        [Test]
        public async Task ApplyGameDataToStoresAsync_HighScoreが正しくDispatchされる()
        {
            var saveData = new GameSaveData(testScore: 0, testHighScore: 99);

            await _sut.ApplyGameDataToStoresAsync(saveData);

            _globalStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            _settingStore
                .DidNotReceive()
                .Dispatch(
                    Arg.Any<System.Func<GameSettingState, GameSettingState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            _globalStore.CurrentState.HighScore.Should().Be(new Score(99));
        }

        [Test]
        public async Task ApplyGameDataToStoresAsync_HighScore0でも正しく適用される()
        {
            var saveData = new GameSaveData(testScore: 0, testHighScore: 0);

            await _sut.ApplyGameDataToStoresAsync(saveData);

            _globalStore.CurrentState.HighScore.Should().Be(new Score(0));
        }

        [Test]
        public async Task ApplyGameDataToStoresAsync_戻り値はCompletedTask()
        {
            var task = _sut.ApplyGameDataToStoresAsync(new GameSaveData(testScore: 0, testHighScore: 0));

            task.IsCompleted.Should().BeTrue();
            await task;
        }

        // -------------------------------------------------------
        // ApplySettingsDataToStoresAsync
        // -------------------------------------------------------
        [Test]
        public async Task ApplySettingsDataToStoresAsync_SEとBGMが正しくDispatchされる()
        {
            var settingData = new SettingSaveData(bgmVolume: 0.5f, seVolume: 0.8f);

            await _sut.ApplySettingsDataToStoresAsync(settingData);

            // ✅ 3引数版に統一
            _settingStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameSettingState, GameSettingState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            // ✅ _settingStore ではなく _globalStore が呼ばれていないことを検証
            _globalStore
                .DidNotReceive()
                .Dispatch(
                    Arg.Any<System.Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            _settingStore.CurrentState.SEVolume.Should().Be(new AudioVolume(0.8f));
            _settingStore.CurrentState.BGMVolume.Should().Be(new AudioVolume(0.5f));
        }

        [Test]
        public async Task ApplySettingsDataToStoresAsync_ボリューム0でも正しく適用される()
        {
            var settingData = new SettingSaveData(bgmVolume: 0f, seVolume: 0f);

            await _sut.ApplySettingsDataToStoresAsync(settingData);

            _settingStore.CurrentState.SEVolume.Should().Be(new AudioVolume(0f));
            _settingStore.CurrentState.BGMVolume.Should().Be(new AudioVolume(0f));
        }

        [Test]
        public async Task ApplySettingsDataToStoresAsync_戻り値はCompletedTask()
        {
            var task = _sut.ApplySettingsDataToStoresAsync(new SettingSaveData(bgmVolume: 0.5f, seVolume: 0.5f));

            task.IsCompleted.Should().BeTrue();
            await task;
        }

        // -------------------------------------------------------
        // ApplyAllDataToStoresAsync
        // -------------------------------------------------------
        [Test]
        public async Task ApplyAllDataToStoresAsync_両ストアが同時に正しく更新される()
        {
            var saveData    = new GameSaveData(testScore: 0, testHighScore: 200);
            var settingData = new SettingSaveData(bgmVolume: 0.4f, seVolume: 0.6f);

            await _sut.ApplyAllDataToStoresAsync(saveData, settingData);

            _globalStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameGlobalState, GameGlobalState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            // ✅ 3引数版に統一
            _settingStore
                .Received(1)
                .Dispatch(
                    Arg.Any<System.Func<GameSettingState, GameSettingState>>(),
                    Arg.Any<string>(),
                    Arg.Any<string>());

            _globalStore.CurrentState.HighScore.Should().Be(new Score(200));
            _settingStore.CurrentState.SEVolume.Should().Be(new AudioVolume(0.6f));
            _settingStore.CurrentState.BGMVolume.Should().Be(new AudioVolume(0.4f));
        }

        [Test]
        public async Task ApplyAllDataToStoresAsync_ApplyGame単体と同じHighScoreが適用される()
        {
            const int score = 512;
            var saveData    = new GameSaveData(testScore: 0, testHighScore: score);
            var settingData = new SettingSaveData(bgmVolume: 1f, seVolume: 1f);

            await _sut.ApplyAllDataToStoresAsync(saveData, settingData);

            _globalStore.CurrentState.HighScore.Value.Should().Be(score);
        }

        [Test]
        public async Task ApplyAllDataToStoresAsync_戻り値はCompletedTask()
        {
            var task = _sut.ApplyAllDataToStoresAsync(
                new GameSaveData(testScore: 0, testHighScore: 0),
                new SettingSaveData(bgmVolume: 0.5f, seVolume: 0.5f));

            task.IsCompleted.Should().BeTrue();
            await task;
        }

        // -------------------------------------------------------
        // 境界値 / 複合シナリオ
        // -------------------------------------------------------
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(int.MaxValue)]
        public async Task ApplyGameDataToStoresAsync_HighScoreの境界値が正しく保持される(int score)
        {
            await _sut.ApplyGameDataToStoresAsync(new GameSaveData(testScore: 0, testHighScore: score));

            _globalStore.CurrentState.HighScore.Value.Should().Be(score);
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(1f)]
        public async Task ApplySettingsDataToStoresAsync_SEVolumeの境界値が正しく保持される(float volume)
        {
            await _sut.ApplySettingsDataToStoresAsync(new SettingSaveData(bgmVolume: 1f, seVolume: volume));

            _settingStore.CurrentState.SEVolume.Value.Should().BeApproximately(volume, 1e-6f);
        }

        [Test]
        public async Task ApplyAllDataToStoresAsync_個別適用との等価性()
        {
            var saveData    = new GameSaveData(testScore: 0, testHighScore: 777);
            var settingData = new SettingSaveData(bgmVolume: 0.7f, seVolume: 0.3f);

            await _sut.ApplyGameDataToStoresAsync(saveData);
            await _sut.ApplySettingsDataToStoresAsync(settingData);

            var expectedGlobal  = _globalStore.CurrentState;
            var expectedSetting = _settingStore.CurrentState;

            SetUp();

            await _sut.ApplyAllDataToStoresAsync(saveData, settingData);

            _globalStore.CurrentState.Should().BeEquivalentTo(expectedGlobal);
            _settingStore.CurrentState.Should().BeEquivalentTo(expectedSetting);
        }
    }
}