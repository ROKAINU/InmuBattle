#nullable enable
using System;
using NUnit.Framework;
using FluentAssertions;
using Game.Domain;

namespace Game.Domain.EditTests
{
    // ============================================================
    // Score Tests
    // ============================================================

    [TestFixture]
    public class ScoreTests
    {
        // --------------------------------------------------------
        // コンストラクタ：負の値は 0 に丸められる
        // --------------------------------------------------------

        [Test]
        public void Constructor_正の値_そのまま保持()
        {
            new Score(50).Value.Should().Be(50);
        }

        [Test]
        public void Constructor_ゼロ_そのまま保持()
        {
            new Score(0).Value.Should().Be(0);
        }

        [Test]
        public void Constructor_負の値_ゼロに丸められる()
        {
            new Score(-1).Value.Should().Be(0);
        }

        [Test]
        public void Constructor_大きな負の値_ゼロに丸められる()
        {
            new Score(int.MinValue).Value.Should().Be(0);
        }

        // --------------------------------------------------------
        // Zero
        // --------------------------------------------------------

        [Test]
        public void Zero_Valueがゼロ()
        {
            Score.Zero.Value.Should().Be(0);
        }

        // --------------------------------------------------------
        // Add
        // --------------------------------------------------------

        [Test]
        public void Add_正の値_加算される()
        {
            new Score(10).Add(5).Value.Should().Be(15);
        }

        [Test]
        public void Add_ゼロ_変わらない()
        {
            new Score(10).Add(0).Value.Should().Be(10);
        }

        [Test]
        public void Add_負の値でゼロ未満になる_ゼロに丸められる()
        {
            new Score(5).Add(-10).Value.Should().Be(0);
        }

        [Test]
        public void Add_負の値でちょうどゼロになる_ゼロになる()
        {
            new Score(10).Add(-10).Value.Should().Be(0);
        }
    }

    // ============================================================
    // GameGlobalStateReducer Tests
    // ============================================================

    [TestFixture]
    public class GameGlobalStateReducerTests
    {
        // --------------------------------------------------------
        // Initialize
        // --------------------------------------------------------

        [Test]
        public void Initialize_どんな状態からでもDefaultに戻る()
        {
            var state = new GameGlobalState(new Score(100), new Score(200));

            var result = GameGlobalStateReducer.Initialize()(state);

            result.CurrentScore.Value.Should().Be(0);
            result.HighScore.Value.Should().Be(0);
        }

        // --------------------------------------------------------
        // AddScore - CurrentScore
        // --------------------------------------------------------

        [Test]
        public void AddScore_正の値_CurrentScoreが加算される()
        {
            var result = GameGlobalStateReducer.AddScore(10)(GameGlobalState.Default);

            result.CurrentScore.Value.Should().Be(10);
        }

        [Test]
        public void AddScore_複数回_CurrentScoreが累積される()
        {
            var state = GameGlobalState.Default;
            state = GameGlobalStateReducer.AddScore(10)(state);
            state = GameGlobalStateReducer.AddScore(5)(state);

            state.CurrentScore.Value.Should().Be(15);
        }

        [Test]
        public void AddScore_ゼロ_CurrentScoreが変わらない()
        {
            var state = new GameGlobalState(new Score(50), new Score(50));

            var result = GameGlobalStateReducer.AddScore(0)(state);

            result.CurrentScore.Value.Should().Be(50);
        }

        [Test]
        public void AddScore_負の値でゼロ未満になる_CurrentScoreはゼロに丸められる()
        {
            var result = GameGlobalStateReducer.AddScore(-10)(GameGlobalState.Default);

            result.CurrentScore.Value.Should().Be(0);
        }

        // --------------------------------------------------------
        // AddScore - HighScore
        // --------------------------------------------------------

        [Test]
        public void AddScore_CurrentScoreがHighScoreを超える_HighScoreが更新される()
        {
            var state = new GameGlobalState(new Score(50), new Score(50));

            var result = GameGlobalStateReducer.AddScore(10)(state);

            result.HighScore.Value.Should().Be(60);
        }

        [Test]
        public void AddScore_CurrentScoreがHighScore以下_HighScoreは変わらない()
        {
            var state = new GameGlobalState(new Score(10), new Score(100));

            var result = GameGlobalStateReducer.AddScore(5)(state);

            result.HighScore.Value.Should().Be(100);
        }

        [Test]
        public void AddScore_CurrentScoreがHighScoreとちょうど同じ_HighScoreは変わらない()
        {
            var state = new GameGlobalState(new Score(90), new Score(100));

            var result = GameGlobalStateReducer.AddScore(10)(state);

            result.HighScore.Value.Should().Be(100);
        }

        // --------------------------------------------------------
        // ClearScore
        // --------------------------------------------------------

        [Test]
        public void ClearScore_CurrentScoreがゼロになる()
        {
            var state = new GameGlobalState(new Score(100), new Score(200));

            var result = GameGlobalStateReducer.ClearScore()(state);

            result.CurrentScore.Value.Should().Be(0);
        }

        [Test]
        public void ClearScore_HighScoreは変わらない()
        {
            var state = new GameGlobalState(new Score(100), new Score(200));

            var result = GameGlobalStateReducer.ClearScore()(state);

            result.HighScore.Value.Should().Be(200);
        }

        [Test]
        public void ClearScore_すでにゼロ_変わらない()
        {
            var result = GameGlobalStateReducer.ClearScore()(GameGlobalState.Default);

            result.CurrentScore.Value.Should().Be(0);
            result.HighScore.Value.Should().Be(0);
        }

        // --------------------------------------------------------
        // Reducer の不変性：元の state が変更されていないこと
        // --------------------------------------------------------

        [Test]
        public void AddScore_元のstateは変更されない()
        {
            var original = new GameGlobalState(new Score(10), new Score(10));

            _ = GameGlobalStateReducer.AddScore(99)(original);

            original.CurrentScore.Value.Should().Be(10);
            original.HighScore.Value.Should().Be(10);
        }

        [Test]
        public void ClearScore_元のstateは変更されない()
        {
            var original = new GameGlobalState(new Score(100), new Score(200));

            _ = GameGlobalStateReducer.ClearScore()(original);

            original.CurrentScore.Value.Should().Be(100);
        }
    }
}