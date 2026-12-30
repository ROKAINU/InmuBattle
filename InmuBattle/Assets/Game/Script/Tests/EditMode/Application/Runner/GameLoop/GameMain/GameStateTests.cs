using System.Collections.Generic;
using FluentAssertions;
using Game.Application.Runner;
using NUnit.Framework;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class GameStateTests
    {
        // ──────────────────────────────────────────────────────────────
        // 初期状態
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void Constructor_指定したStateで初期化される()
        {
            var state = new GameState(GameState.State.Playing);
            state.CurrentState.Should().Be(GameState.State.Playing);
        }

        [Test]
        public void Constructor_Pausedで初期化できる()
        {
            var state = new GameState(GameState.State.Paused);
            state.CurrentState.Should().Be(GameState.State.Paused);
        }

        [Test]
        public void Constructor_TransitionHistoryは空()
        {
            var state = new GameState(GameState.State.Playing);
            state.TransitionHistory.Should().BeEmpty();
        }

        // ──────────────────────────────────────────────────────────────
        // CanTransition
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void CanTransition_Playing_からPausedへは可能()
        {
            var state = new GameState(GameState.State.Playing);
            state.CanTransition(GameState.State.Paused).Should().BeTrue();
        }

        [Test]
        public void CanTransition_Paused_からPlayingへは可能()
        {
            var state = new GameState(GameState.State.Paused);
            state.CanTransition(GameState.State.Playing).Should().BeTrue();
        }

        [Test]
        public void CanTransition_Playing_からPlayingへは不可()
        {
            var state = new GameState(GameState.State.Playing);
            state.CanTransition(GameState.State.Playing).Should().BeFalse();
        }

        [Test]
        public void CanTransition_Paused_からPausedへは不可()
        {
            var state = new GameState(GameState.State.Paused);
            state.CanTransition(GameState.State.Paused).Should().BeFalse();
        }

        // ──────────────────────────────────────────────────────────────
        // ChangeState：正常遷移
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ChangeState_許可された遷移はtrueを返す()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Paused).Should().BeTrue();
        }

        [Test]
        public void ChangeState_遷移後にCurrentStateが更新される()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Paused);
            state.CurrentState.Should().Be(GameState.State.Paused);
        }

        [Test]
        public void ChangeState_Playing_から_Paused_から_Playing_と往復できる()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Paused);
            state.ChangeState(GameState.State.Playing);
            state.CurrentState.Should().Be(GameState.State.Playing);
        }

        // ──────────────────────────────────────────────────────────────
        // ChangeState：不正遷移
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ChangeState_不許可の遷移はfalseを返す()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Playing).Should().BeFalse();
        }

        [Test]
        public void ChangeState_不許可の遷移後もCurrentStateは変わらない()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Playing);
            state.CurrentState.Should().Be(GameState.State.Playing);
        }

        // ──────────────────────────────────────────────────────────────
        // TransitionHistory
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ChangeState_正常遷移はHistoryに記録される()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Paused);

            state.TransitionHistory.Should().ContainSingle()
                .Which.Should().Be((GameState.State.Playing, GameState.State.Paused));
        }

        [Test]
        public void ChangeState_不正遷移はHistoryに記録されない()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Playing); // 不正

            state.TransitionHistory.Should().BeEmpty();
        }

        [Test]
        public void ChangeState_複数遷移が順番通りに記録される()
        {
            var state = new GameState(GameState.State.Playing);
            state.ChangeState(GameState.State.Paused);
            state.ChangeState(GameState.State.Playing);

            state.TransitionHistory.Should().HaveCount(2);
            state.TransitionHistory[0].Should().Be((GameState.State.Playing, GameState.State.Paused));
            state.TransitionHistory[1].Should().Be((GameState.State.Paused,  GameState.State.Playing));
        }

        // ──────────────────────────────────────────────────────────────
        // イベント：OnStateEntered
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void OnStateEntered_正常遷移で発火する()
        {
            var state    = new GameState(GameState.State.Playing);
            var entered  = new List<GameState.State>();
            state.OnStateEntered += s => entered.Add(s);

            state.ChangeState(GameState.State.Paused);

            entered.Should().ContainSingle().Which.Should().Be(GameState.State.Paused);
        }

        [Test]
        public void OnStateEntered_不正遷移では発火しない()
        {
            var state   = new GameState(GameState.State.Playing);
            var entered = new List<GameState.State>();
            state.OnStateEntered += s => entered.Add(s);

            state.ChangeState(GameState.State.Playing);

            entered.Should().BeEmpty();
        }

        // ──────────────────────────────────────────────────────────────
        // イベント：OnStateExited
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void OnStateExited_正常遷移で発火する()
        {
            var state   = new GameState(GameState.State.Playing);
            var exited  = new List<GameState.State>();
            state.OnStateExited += s => exited.Add(s);

            state.ChangeState(GameState.State.Paused);

            exited.Should().ContainSingle().Which.Should().Be(GameState.State.Playing);
        }

        [Test]
        public void OnStateExited_不正遷移では発火しない()
        {
            var state  = new GameState(GameState.State.Playing);
            var exited = new List<GameState.State>();
            state.OnStateExited += s => exited.Add(s);

            state.ChangeState(GameState.State.Playing);

            exited.Should().BeEmpty();
        }

        // ──────────────────────────────────────────────────────────────
        // イベント：OnStateChanged
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void OnStateChanged_正常遷移でfromとtoが正しく渡される()
        {
            var state   = new GameState(GameState.State.Playing);
            var changes = new List<(GameState.State from, GameState.State to)>();
            state.OnStateChanged += (f, t) => changes.Add((f, t));

            state.ChangeState(GameState.State.Paused);

            changes.Should().ContainSingle()
                .Which.Should().Be((GameState.State.Playing, GameState.State.Paused));
        }

        [Test]
        public void OnStateChanged_不正遷移では発火しない()
        {
            var state   = new GameState(GameState.State.Playing);
            var changes = new List<(GameState.State, GameState.State)>();
            state.OnStateChanged += (f, t) => changes.Add((f, t));

            state.ChangeState(GameState.State.Playing);

            changes.Should().BeEmpty();
        }

        // ──────────────────────────────────────────────────────────────
        // イベント発火順序
        // ──────────────────────────────────────────────────────────────

        [Test]
        public void ChangeState_イベント発火順はChanged_Exited_Enteredの順()
        {
            var state = new GameState(GameState.State.Playing);
            var log   = new List<string>();

            state.OnStateChanged += (_, _) => log.Add("Changed");
            state.OnStateExited  += _       => log.Add("Exited");
            state.OnStateEntered += _       => log.Add("Entered");

            state.ChangeState(GameState.State.Paused);

            log.Should().Equal("Exited", "Changed", "Entered");
        }
    }
}