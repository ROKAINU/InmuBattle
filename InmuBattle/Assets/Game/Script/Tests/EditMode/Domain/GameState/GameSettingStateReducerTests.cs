using FluentAssertions;
using Game.Domain;
using NUnit.Framework;

namespace Game.Domain.EditTests
{
    [TestFixture]
    public class GameSettingStateReducerTests
    {
        // ──────────────────────────────────────────
        // Initialize
        // ──────────────────────────────────────────

        [Test]
        public void Initialize_常にDefaultStateを返す()
        {
            var anyState = new GameSettingState(new AudioVolume(0.1f), new AudioVolume(0.9f));

            var result = GameSettingStateReducer.Initialize()(anyState);

            result.Should().Be(GameSettingState.Default);
        }

        [Test]
        public void Initialize_入力がDefaultでも同じDefaultを返す()
        {
            var result = GameSettingStateReducer.Initialize()(GameSettingState.Default);

            result.Should().Be(GameSettingState.Default);
        }

        // ──────────────────────────────────────────
        // SetBGMVolume
        // ──────────────────────────────────────────

        [Test]
        public void SetBGMVolume_BGMVolumeのみ更新される()
        {
            var initial = new GameSettingState(new AudioVolume(0.5f), new AudioVolume(0.5f));
            var newBGM  = new AudioVolume(0.8f);

            var result = GameSettingStateReducer.SetBGMVolume(newBGM)(initial);

            result.BGMVolume.Value.Should().BeApproximately(0.8f, 0.0001f);
            result.SEVolume.Value .Should().BeApproximately(0.5f, 0.0001f); // 変わらない
        }

        [Test]
        public void SetBGMVolume_0fを設定できる()
        {
            var result = GameSettingStateReducer.SetBGMVolume(new AudioVolume(0f))(GameSettingState.Default);

            result.BGMVolume.Value.Should().BeApproximately(0f, 0.0001f);
        }

        [Test]
        public void SetBGMVolume_1fを設定できる()
        {
            var result = GameSettingStateReducer.SetBGMVolume(new AudioVolume(1f))(GameSettingState.Default);

            result.BGMVolume.Value.Should().BeApproximately(1f, 0.0001f);
        }

        // ──────────────────────────────────────────
        // SetSEVolume
        // ──────────────────────────────────────────

        [Test]
        public void SetSEVolume_SEVolumeのみ更新される()
        {
            var initial = new GameSettingState(new AudioVolume(0.5f), new AudioVolume(0.5f));
            var newSE   = new AudioVolume(0.2f);

            var result = GameSettingStateReducer.SetSEVolume(newSE)(initial);

            result.SEVolume.Value .Should().BeApproximately(0.2f, 0.0001f);
            result.BGMVolume.Value.Should().BeApproximately(0.5f, 0.0001f); // 変わらない
        }

        [Test]
        public void SetSEVolume_0fを設定できる()
        {
            var result = GameSettingStateReducer.SetSEVolume(new AudioVolume(0f))(GameSettingState.Default);

            result.SEVolume.Value.Should().BeApproximately(0f, 0.0001f);
        }

        [Test]
        public void SetSEVolume_1fを設定できる()
        {
            var result = GameSettingStateReducer.SetSEVolume(new AudioVolume(1f))(GameSettingState.Default);

            result.SEVolume.Value.Should().BeApproximately(1f, 0.0001f);
        }

        // ──────────────────────────────────────────
        // AudioVolume クランプ
        // ──────────────────────────────────────────

        [Test]
        public void AudioVolume_1f超はクランプされ1fになる()
        {
            var vol = new AudioVolume(2f);
            vol.Value.Should().BeApproximately(1f, 0.0001f);
        }

        [Test]
        public void AudioVolume_負値はクランプされ0fになる()
        {
            var vol = new AudioVolume(-1f);
            vol.Value.Should().BeApproximately(0f, 0.0001f);
        }

        // ──────────────────────────────────────────
        // 不変性（immutability）
        // ──────────────────────────────────────────

        [Test]
        public void SetBGMVolume_元のStateは変更されない()
        {
            var initial = GameSettingState.Default;

            GameSettingStateReducer.SetBGMVolume(new AudioVolume(0.9f))(initial);

            initial.BGMVolume.Value.Should().BeApproximately(0.5f, 0.0001f);
        }

        [Test]
        public void SetSEVolume_元のStateは変更されない()
        {
            var initial = GameSettingState.Default;

            GameSettingStateReducer.SetSEVolume(new AudioVolume(0.9f))(initial);

            initial.SEVolume.Value.Should().BeApproximately(0.5f, 0.0001f);
        }
    }
}