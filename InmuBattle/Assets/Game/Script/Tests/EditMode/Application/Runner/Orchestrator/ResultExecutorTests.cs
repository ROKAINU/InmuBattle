#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Domain;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NUnit.Framework;

namespace Game.Application.EditTests
{
    [TestFixture]
    public class ResultExecutorTests
    {
        private IEventPublisher<ResultStartedMessage> _publisher = null!;
        private ResultExecutor                        _sut = null!;

        [SetUp]
        public void SetUp()
        {
            _publisher = Substitute.For<IEventPublisher<ResultStartedMessage>>();
            _publisher
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);

            _sut = new ResultExecutor(_publisher);
        }

        // ──────────────────────────────────────────────────────────────
        // 正常系
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_PublishAsyncが1回呼ばれる()
        {
            await _sut.ExecuteAsync(CancellationToken.None).AsTask();

            await _publisher.Received(1)
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_正常終了時に例外を投げない()
        {
            Func<Task> act = () => _sut.ExecuteAsync(CancellationToken.None).AsTask();

            await act.Should().NotThrowAsync();
        }

        // ──────────────────────────────────────────────────────────────
        // キャンセル
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_OperationCanceled_例外が外に漏れない()
        {
            _publisher
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>())
                .ThrowsAsync(new OperationCanceledException());

            Func<Task> act = () => _sut.ExecuteAsync(CancellationToken.None).AsTask();

            await act.Should().NotThrowAsync();
        }

        [Test]
        public async Task ExecuteAsync_OperationCanceled_PublishAsyncは1回呼ばれている()
        {
            _publisher
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>())
                .ThrowsAsync(new OperationCanceledException());

            await _sut.ExecuteAsync(CancellationToken.None).AsTask();

            await _publisher.Received(1)
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>());
        }

        // ──────────────────────────────────────────────────────────────
        // その他例外（仕様の明示）
        // ──────────────────────────────────────────────────────────────

        [Test]
        public async Task ExecuteAsync_その他例外は外に漏れる()
        {
            _publisher
                .PublishAsync(Arg.Any<ResultStartedMessage>(), Arg.Any<CancellationToken>())
                .ThrowsAsync(new Exception("unexpected"));

            Func<Task> act = () => _sut.ExecuteAsync(CancellationToken.None).AsTask();

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("unexpected");
        }
    }
}