#nullable enable
using NUnit.Framework;
using FluentAssertions;
using Game.Domain;

namespace Game.Domain.EditTests
{
    // ============================================================
    // RemainingTime Tests
    // ============================================================

    [TestFixture]
    public class RemainingTimeTests
    {
        // --------------------------------------------------------
        // コンストラクタ
        // --------------------------------------------------------

        [Test]
        public void Constructor_正の値_そのまま保持()
        {
            new RemainingTime(10f).Value.Should().Be(10f);
        }

        [Test]
        public void Constructor_ゼロ_そのまま保持()
        {
            new RemainingTime(0f).Value.Should().Be(0f);
        }

        [Test]
        public void Constructor_負の値_ゼロに丸められる()
        {
            new RemainingTime(-1f).Value.Should().Be(0f);
        }

        // --------------------------------------------------------
        // Subtract
        // --------------------------------------------------------

        [Test]
        public void Subtract_正の値_残り時間が減る()
        {
            new RemainingTime(10f).Subtract(3f).Value.Should().BeApproximately(7f, 1e-5f);
        }

        [Test]
        public void Subtract_ゼロ_残り時間が変わらない()
        {
            new RemainingTime(10f).Subtract(0f).Value.Should().BeApproximately(10f, 1e-5f);
        }

        [Test]
        public void Subtract_残り時間を超える値_ゼロに丸められる()
        {
            new RemainingTime(5f).Subtract(10f).Value.Should().Be(0f);
        }

        [Test]
        public void Subtract_ちょうど残り時間と同じ値_ゼロになる()
        {
            new RemainingTime(5f).Subtract(5f).Value.Should().Be(0f);
        }

        [Test]
        public void Subtract_すでにゼロ_ゼロのまま()
        {
            new RemainingTime(0f).Subtract(1f).Value.Should().Be(0f);
        }
    }

    // ============================================================
    // GameMainStateReducer Tests
    // ============================================================

    [TestFixture]
    public class GameMainStateReducerTests
    {
        // --------------------------------------------------------
        // Initialize
        // --------------------------------------------------------

        [Test]
        public void Initialize_どんな状態からでもDefaultに戻る()
        {
            var state = new GameMainState(new RemainingTime(0f));

            var result = GameMainStateReducer.Initialize()(state);

            result.RemainingTime.Value.Should().Be(GameMainState.Default.RemainingTime.Value);
        }

        // --------------------------------------------------------
        // DecreaseRemainingTime - 基本動作
        // --------------------------------------------------------

        [Test]
        public void DecreaseRemainingTime_正常なdeltaTime_残り時間が減る()
        {
            var state = new GameMainState(new RemainingTime(10f));

            var result = GameMainStateReducer.DecreaseRemainingTime(1f)(state);

            result.RemainingTime.Value.Should().BeApproximately(9f, 1e-5f);
        }

        [Test]
        public void DecreaseRemainingTime_ゼロ_残り時間が変わらない()
        {
            var state = new GameMainState(new RemainingTime(10f));

            var result = GameMainStateReducer.DecreaseRemainingTime(0f)(state);

            result.RemainingTime.Value.Should().BeApproximately(10f, 1e-5f);
        }

        [Test]
        public void DecreaseRemainingTime_残り時間を超えるdeltaTime_ゼロに丸められる()
        {
            var state = new GameMainState(new RemainingTime(3f));

            var result = GameMainStateReducer.DecreaseRemainingTime(5f)(state);

            result.RemainingTime.Value.Should().Be(0f);
        }

        [Test]
        public void DecreaseRemainingTime_ちょうど残り時間と同じdeltaTime_ゼロになる()
        {
            var state = new GameMainState(new RemainingTime(3f));

            var result = GameMainStateReducer.DecreaseRemainingTime(3f)(state);

            result.RemainingTime.Value.Should().Be(0f);
        }

        // --------------------------------------------------------
        // DecreaseRemainingTime - 境界値・ゲームルールとの整合性
        // --------------------------------------------------------

        [Test]
        public void DecreaseRemainingTime_すでにゼロ_ゼロのまま()
        {
            var state = new GameMainState(new RemainingTime(0f));

            var result = GameMainStateReducer.DecreaseRemainingTime(1f)(state);

            result.RemainingTime.Value.Should().Be(0f);
        }

        [Test]
        public void DecreaseRemainingTime_複数フレーム累積_正しく減算される()
        {
            var state = new GameMainState(new RemainingTime(3f));

            state = GameMainStateReducer.DecreaseRemainingTime(1f)(state);
            state = GameMainStateReducer.DecreaseRemainingTime(1f)(state);
            state = GameMainStateReducer.DecreaseRemainingTime(1f)(state);

            state.RemainingTime.Value.Should().BeApproximately(0f, 1e-5f);
        }

        [Test]
        public void DecreaseRemainingTime_小さいdeltaTimeを多数回_累積誤差が許容範囲内()
        {
            var state = new GameMainState(new RemainingTime(1f));

            // 0.016f × 62 ≈ 0.992f（60fps 想定）
            for (int i = 0; i < 62; i++)
                state = GameMainStateReducer.DecreaseRemainingTime(0.016f)(state);

            state.RemainingTime.Value.Should().BeApproximately(0f, 0.01f);
        }

        // --------------------------------------------------------
        // 不変性：元の state が変更されていないこと
        // --------------------------------------------------------

        [Test]
        public void DecreaseRemainingTime_元のstateは変更されない()
        {
            var original = new GameMainState(new RemainingTime(10f));

            _ = GameMainStateReducer.DecreaseRemainingTime(5f)(original);

            original.RemainingTime.Value.Should().BeApproximately(10f, 1e-5f);
        }
    }
}