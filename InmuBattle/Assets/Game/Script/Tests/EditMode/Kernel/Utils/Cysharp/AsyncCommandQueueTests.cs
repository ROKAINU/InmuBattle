#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;

namespace Game.Kernel.Utils.Cysharp.EditTests
{
    [TestFixture]
    public sealed class AsyncCommandQueueTests
    {
        // ---------------------------------------------------------------
        // Enqueue / TryDequeue
        // ---------------------------------------------------------------

        [Test]
        public void Enqueue_SingleItem_TryDequeueReturnsTrue()
        {
            var queue = new AsyncCommandQueue<int>();

            queue.Enqueue(42);

            var result = queue.TryDequeue(out var value);

            result.Should().BeTrue();
            value.Should().Be(42);
        }

        [Test]
        public void Enqueue_MultipleItems_TryDequeuePreservesFifoOrder()
        {
            var queue = new AsyncCommandQueue<int>();

            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            var results = new List<int>();
            while (queue.TryDequeue(out var v))
                results.Add(v);

            results.Should().Equal(1, 2, 3);
        }

        [Test]
        public void TryDequeue_EmptyQueue_ReturnsFalse()
        {
            var queue = new AsyncCommandQueue<string>();

            var result = queue.TryDequeue(out var value);

            result.Should().BeFalse();
            value.Should().BeNull();
        }

        [Test]
        public void TryDequeue_AfterAllItemsConsumed_ReturnsFalse()
        {
            var queue = new AsyncCommandQueue<int>();
            queue.Enqueue(99);
            queue.TryDequeue(out _);

            var result = queue.TryDequeue(out var value);

            result.Should().BeFalse();
            value.Should().Be(default(int));
        }

        // ---------------------------------------------------------------
        // Clear
        // ---------------------------------------------------------------

        [Test]
        public void Clear_NonEmptyQueue_TryDequeueReturnsFalse()
        {
            var queue = new AsyncCommandQueue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);

            queue.Clear();

            queue.TryDequeue(out _).Should().BeFalse();
        }

        [Test]
        public void Clear_EmptyQueue_DoesNotThrow()
        {
            var queue = new AsyncCommandQueue<int>();

            Action act = () => queue.Clear();

            act.Should().NotThrow();
        }

        // ---------------------------------------------------------------
        // NextAsync – item already queued
        // ---------------------------------------------------------------

        [Test]
        public void NextAsync_ItemAlreadyEnqueued_ReturnsImmediately()
        {
            var queue = new AsyncCommandQueue<int>();
            queue.Enqueue(7);

            var task = queue.NextAsync(CancellationToken.None);

            // UniTask が同期完了しているはずなので Status で確認
            task.Status.Should().Be(UniTaskStatus.Succeeded);
            task.GetAwaiter().GetResult().Should().Be(7);
        }

        [Test]
        public void NextAsync_MultipleItemsQueued_DrainsInFifoOrder()
        {
            var queue = new AsyncCommandQueue<string>();
            queue.Enqueue("a");
            queue.Enqueue("b");
            queue.Enqueue("c");

            var r1 = queue.NextAsync(CancellationToken.None).GetAwaiter().GetResult();
            var r2 = queue.NextAsync(CancellationToken.None).GetAwaiter().GetResult();
            var r3 = queue.NextAsync(CancellationToken.None).GetAwaiter().GetResult();

            new[] { r1, r2, r3 }.Should().Equal("a", "b", "c");
        }

        // ---------------------------------------------------------------
        // NextAsync – awaits then receives item
        // ---------------------------------------------------------------

        [Test]
        public async Task NextAsync_EnqueueAfterAwait_ResolvesWithEnqueuedValue()
        {
            var queue = new AsyncCommandQueue<int>();

            var task = queue.NextAsync(CancellationToken.None);

            queue.Enqueue(123);

            var result = await task;

            result.Should().Be(123);
        }

        [Test]
        public async Task NextAsync_MultipleEnqueuesAfterAwait_ReceivesFirstEnqueued()
        {
            var queue = new AsyncCommandQueue<int>();

            var task = queue.NextAsync(CancellationToken.None);

            queue.Enqueue(10);
            queue.Enqueue(20);

            var received = await task;

            received.Should().Be(10);

            queue.TryDequeue(out var remaining);
            remaining.Should().Be(20);
        }

        // ---------------------------------------------------------------
        // NextAsync – cancellation
        // ---------------------------------------------------------------

        [Test]
        public void NextAsync_CancelledBeforeEnqueue_ThrowsOperationCanceledException()
        {
            var queue = new AsyncCommandQueue<int>();
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Action act = () => queue.NextAsync(cts.Token).AsTask().GetAwaiter().GetResult();

            act.Should().Throw<OperationCanceledException>();
        }

        [Test]
        public void NextAsync_CancelledWhileAwaiting_ThrowsOperationCanceledException()
        {
            var queue = new AsyncCommandQueue<int>();
            using var cts = new CancellationTokenSource();

            Exception? caught = null;
            var waitTask = UniTask.RunOnThreadPool(async () =>
            {
                try { await queue.NextAsync(cts.Token); }
                catch (OperationCanceledException e) { caught = e; }
            });

            Thread.Sleep(50);
            cts.Cancel();
            waitTask.AsTask().Wait(TimeSpan.FromSeconds(5));

            caught.Should().BeOfType<OperationCanceledException>();
        }

        [Test]
        public void NextAsync_CancelledWhileAwaiting_QueueRemainsUsable()
        {
            var queue = new AsyncCommandQueue<int>();
            using var cts = new CancellationTokenSource();

            var waitTask = UniTask.RunOnThreadPool(async () =>
            {
                try { await queue.NextAsync(cts.Token); }
                catch (OperationCanceledException) { /* expected */ }
            });

            Thread.Sleep(50);
            cts.Cancel();
            waitTask.AsTask().Wait(TimeSpan.FromSeconds(5));

            // キャンセル後もキューは正常に機能する
            queue.Enqueue(999);
            using var cts2 = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var value = queue.NextAsync(cts2.Token).GetAwaiter().GetResult();
            value.Should().Be(999);
        }

        // ---------------------------------------------------------------
        // Edge cases – struct / reference types
        // ---------------------------------------------------------------

        [Test]
        public void Enqueue_StructCommand_RoundTripsCorrectly()
        {
            var queue = new AsyncCommandQueue<(int Id, string Label)>();

            queue.Enqueue((1, "hello"));
            queue.TryDequeue(out var value);

            value.Should().Be((1, "hello"));
        }

        [Test]
        public void Enqueue_NullableReferenceType_AllowsNull()
        {
            var queue = new AsyncCommandQueue<string?>();

            queue.Enqueue(null);

            queue.TryDequeue(out var value).Should().BeTrue();
            value.Should().BeNull();
        }

        [Test]
        public void EnqueueMany_ThenClear_ThenEnqueueAgain_WorksCorrectly()
        {
            var queue = new AsyncCommandQueue<int>();
            for (int i = 0; i < 100; i++) queue.Enqueue(i);

            queue.Clear();

            queue.Enqueue(42);
            queue.TryDequeue(out var value).Should().BeTrue();
            value.Should().Be(42);
            queue.TryDequeue(out _).Should().BeFalse();
        }
    }
}