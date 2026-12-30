#nullable enable
using FluentAssertions;
using Game.Domain;
using Game.Infrastructure;
using NUnit.Framework;
using System;

namespace Game.Infrastructure.EditTests
{
    [TestFixture]
    public class InputActionTests
    {
        // -------------------------------------------------------
        // テスト用コマンド
        // GameCommand は Union パターン（abstract class）なのでサブクラスをインスタンス化する
        // -------------------------------------------------------

        // -------------------------------------------------------
        // 正常系：コンストラクタのデフォルト値
        // -------------------------------------------------------
        [Test]
        public void Constructor_デフォルト引数_DelaySecondsが0_1になる()
        {
            var action = new InputAction(new GameCommand.PauseCommand());

            action.DelaySeconds.Should().BeApproximately(0.1f, 1e-6f);
        }

        [Test]
        public void Constructor_デフォルト引数_RepeatCountが1になる()
        {
            var action = new InputAction(new GameCommand.PauseCommand());

            action.RepeatCount.Should().Be(1);
        }

        [Test]
        public void Constructor_デフォルト引数_Commandが正しく保持される()
        {
            var cmd    = new GameCommand.ResumeCommand();
            var action = new InputAction(cmd);

            // Union パターンなので参照同一性で確認する
            action.Command.Should().BeSameAs(cmd);
        }

        // -------------------------------------------------------
        // 正常系：全引数明示
        // -------------------------------------------------------
        [Test]
        public void Constructor_全引数指定_各プロパティが正しく保持される()
        {
            var cmd    = new GameCommand.AddScoreCommand(10);
            var action = new InputAction(cmd, delaySeconds: 0.5f, repeatCount: 3);

            action.Command.Should().BeSameAs(cmd);
            action.DelaySeconds.Should().BeApproximately(0.5f, 1e-6f);
            action.RepeatCount.Should().Be(3);
        }

        // -------------------------------------------------------
        // 正常系：境界値
        // -------------------------------------------------------
        [Test]
        public void Constructor_DelaySeconds_0は許容される()
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), delaySeconds: 0f);

            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_DelaySeconds_0のとき値が保持される()
        {
            var action = new InputAction(new GameCommand.PauseCommand(), delaySeconds: 0f);

            action.DelaySeconds.Should().BeApproximately(0f, 1e-6f);
        }

        [Test]
        public void Constructor_RepeatCount_1は許容される()
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), repeatCount: 1);

            act.Should().NotThrow();
        }

        [Test]
        public void Constructor_RepeatCount_大きな値も保持される()
        {
            var action = new InputAction(new GameCommand.PauseCommand(), repeatCount: int.MaxValue);

            action.RepeatCount.Should().Be(int.MaxValue);
        }

        [Test]
        public void Constructor_DelaySeconds_大きな値も保持される()
        {
            var action = new InputAction(new GameCommand.PauseCommand(), delaySeconds: float.MaxValue);

            action.DelaySeconds.Should().Be(float.MaxValue);
        }

        // -------------------------------------------------------
        // 異常系：DelaySeconds が負
        // -------------------------------------------------------
        [Test]
        public void Constructor_DelaySecondsが負_ArgumentExceptionをスロー()
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), delaySeconds: -0.001f);

            act.Should().Throw<ArgumentException>()
               .WithParameterName("delaySeconds");
        }

        [TestCase(-0.001f)]
        [TestCase(-1f)]
        [TestCase(float.MinValue)]
        public void Constructor_DelaySecondsが負のケース_ArgumentExceptionをスロー(float delay)
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), delaySeconds: delay);

            act.Should().Throw<ArgumentException>()
               .WithParameterName("delaySeconds");
        }

        // -------------------------------------------------------
        // 異常系：RepeatCount が 0 以下
        // -------------------------------------------------------
        [Test]
        public void Constructor_RepeatCountが0_ArgumentExceptionをスロー()
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), repeatCount: 0);

            act.Should().Throw<ArgumentException>()
               .WithParameterName("repeatCount");
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(int.MinValue)]
        public void Constructor_RepeatCountが0以下のケース_ArgumentExceptionをスロー(int count)
        {
            Action act = () => new InputAction(new GameCommand.PauseCommand(), repeatCount: count);

            act.Should().Throw<ArgumentException>()
               .WithParameterName("repeatCount");
        }

        // -------------------------------------------------------
        // 異常系：複合（両方不正）
        // -------------------------------------------------------
        [Test]
        public void Constructor_DelaySecondsとRepeatCount両方不正_DelaySecondsのArgumentExceptionが先にスロー()
        {
            // コンストラクタ内の検証順序（delaySeconds → repeatCount）を担保する
            Action act = () => new InputAction(new GameCommand.PauseCommand(), delaySeconds: -1f, repeatCount: 0);

            act.Should().Throw<ArgumentException>()
               .WithParameterName("delaySeconds");
        }

        // -------------------------------------------------------
        // readonly struct の値セマンティクス
        // Command は参照型（abstract class）なので同一インスタンスで比較する
        // -------------------------------------------------------
        [Test]
        public void Struct_同じコマンドインスタンスと同じ数値を持つ2つのインスタンスは等値になる()
        {
            var cmd = new GameCommand.PauseCommand();
            var a   = new InputAction(cmd, 0.2f, 2);
            var b   = new InputAction(cmd, 0.2f, 2);

            a.Should().Be(b);
        }

        [Test]
        public void Struct_異なるDelaySecondsを持つインスタンスは等値にならない()
        {
            var cmd = new GameCommand.PauseCommand();
            var a   = new InputAction(cmd, 0.1f, 1);
            var b   = new InputAction(cmd, 0.2f, 1);

            a.Should().NotBe(b);
        }

        [Test]
        public void Struct_異なるRepeatCountを持つインスタンスは等値にならない()
        {
            var cmd = new GameCommand.PauseCommand();
            var a   = new InputAction(cmd, 0.1f, 1);
            var b   = new InputAction(cmd, 0.1f, 2);

            a.Should().NotBe(b);
        }

        [Test]
        public void Struct_コピーは元のインスタンスと等値になる()
        {
            var original = new InputAction(new GameCommand.AddScoreCommand(5), 0.3f, 5);
            var copy     = original;

            copy.Should().Be(original);
        }
    }
}