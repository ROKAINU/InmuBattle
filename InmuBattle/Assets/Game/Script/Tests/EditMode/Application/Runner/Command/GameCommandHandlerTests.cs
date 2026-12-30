using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using Game.Application.Runner;
using Game.Domain;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;
using NSubstitute;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class GameCommandHandlerTests
    {
        // ──────────────────────────────────────────
        // テスト用コマンド
        // GameCommand は Union パターン（abstract class）なのでサブクラスを定義する
        // ──────────────────────────────────────────
        private sealed class FakeCommandA : GameCommand { }
        private sealed class FakeCommandB : GameCommand { }

        // ──────────────────────────────────────────
        // 共通セットアップ
        // ──────────────────────────────────────────
        private LoggerBase _logger;

        [SetUp]
        public void SetUp()
        {
            _logger = Substitute.For<LoggerBase>();
        }

        // ──────────────────────────────────────────────────────────────
        // CanProcess = true のプロセッサが ProcessAsync を呼ぶ
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_CanProcessがtrueのプロセッサのProcessAsyncが呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            // GameCommand は abstract class なのでインスタンス化する
            var command   = new FakeCommandA();
            var processor = Substitute.For<IGameCommandProcessor>();
            processor.CanProcess(command).Returns(true);
            processor.ProcessAsync(command, Arg.Any<CancellationToken>())
                     .Returns(UniTask.FromResult(CommandResult.Success));

            var handler = new GameCommandHandler(new[] { processor }, _logger);
            await handler.HandleAsync(command, CancellationToken.None);

            await processor.Received(1).ProcessAsync(command, Arg.Any<CancellationToken>());
        });

        // ──────────────────────────────────────────────────────────────
        // CanProcess = false のプロセッサは ProcessAsync を呼ばない
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_CanProcessがfalseのプロセッサのProcessAsyncは呼ばれない()
            => UniTask.ToCoroutine(async () =>
        {
            var command   = new FakeCommandA();
            var processor = Substitute.For<IGameCommandProcessor>();
            processor.CanProcess(command).Returns(false);

            var handler = new GameCommandHandler(new[] { processor }, _logger);
            await handler.HandleAsync(command, CancellationToken.None);

            await processor.DidNotReceive().ProcessAsync(Arg.Any<GameCommand>(), Arg.Any<CancellationToken>());
        });

        // ──────────────────────────────────────────────────────────────
        // 複数プロセッサ：最初にマッチしたものだけ実行
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_複数プロセッサのうち最初にCanProcessがtrueのものだけ実行される()
            => UniTask.ToCoroutine(async () =>
        {
            var command = new FakeCommandA();

            var first  = Substitute.For<IGameCommandProcessor>();
            var second = Substitute.For<IGameCommandProcessor>();

            first.CanProcess(command).Returns(true);
            first.ProcessAsync(command, Arg.Any<CancellationToken>())
                 .Returns(UniTask.FromResult(CommandResult.Success));
            second.CanProcess(Arg.Any<GameCommand>()).Returns(true);

            var handler = new GameCommandHandler(new[] { first, second }, _logger);
            await handler.HandleAsync(command, CancellationToken.None);

            await first .Received(1)   .ProcessAsync(command, Arg.Any<CancellationToken>());
            await second.DidNotReceive().ProcessAsync(Arg.Any<GameCommand>(), Arg.Any<CancellationToken>());
        });

        // ──────────────────────────────────────────────────────────────
        // 対応プロセッサなし：LogWarning が呼ばれる
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_対応プロセッサがない場合LogWarningが呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            var command   = new FakeCommandA();
            var processor = Substitute.For<IGameCommandProcessor>();
            processor.CanProcess(command).Returns(false);

            var handler = new GameCommandHandler(new[] { processor }, _logger);
            await handler.HandleAsync(command, CancellationToken.None);

            _logger.Received(1).LogWarning(Arg.Is<string>(s => s.Contains("FakeCommandA")));
        });

        // ──────────────────────────────────────────────────────────────
        // プロセッサが空：LogWarning が呼ばれる
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_プロセッサが空の場合LogWarningが呼ばれる()
            => UniTask.ToCoroutine(async () =>
        {
            var command = new FakeCommandA();
            var handler = new GameCommandHandler(new IGameCommandProcessor[0], _logger);

            await handler.HandleAsync(command, CancellationToken.None);

            _logger.Received(1).LogWarning(Arg.Any<string>());
        });

        // ──────────────────────────────────────────────────────────────
        // 異なるコマンド型：それぞれの型を正しく振り分ける
        // ──────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator HandleAsync_コマンド型ごとに対応プロセッサが振り分けられる()
            => UniTask.ToCoroutine(async () =>
        {
            // それぞれ別のサブクラスのインスタンスを使う
            var commandA = new FakeCommandA();
            var commandB = new FakeCommandB();

            var processorA = Substitute.For<IGameCommandProcessor>();
            var processorB = Substitute.For<IGameCommandProcessor>();

            processorA.CanProcess(commandA).Returns(true);
            processorA.CanProcess(commandB).Returns(false);
            processorA.ProcessAsync(commandA, Arg.Any<CancellationToken>())
                      .Returns(UniTask.FromResult(CommandResult.Success));

            processorB.CanProcess(commandA).Returns(false);
            processorB.CanProcess(commandB).Returns(true);
            processorB.ProcessAsync(commandB, Arg.Any<CancellationToken>())
                      .Returns(UniTask.FromResult(CommandResult.Success));

            var handler = new GameCommandHandler(new[] { processorA, processorB }, _logger);

            await handler.HandleAsync(commandA, CancellationToken.None);
            await handler.HandleAsync(commandB, CancellationToken.None);

            await processorA.Received(1).ProcessAsync(commandA, Arg.Any<CancellationToken>());
            await processorB.Received(1).ProcessAsync(commandB, Arg.Any<CancellationToken>());
        });
    }
}