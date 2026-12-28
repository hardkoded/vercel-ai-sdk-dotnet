// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.WriteToServerResponse;

public sealed class BackpressureHandlingTests
{
    [UpstreamTest(
        "packages/ai/src/util/write-to-server-response.test.ts::writeToServerResponse > backpressure handling::should respect backpressure and wait for drain event",
        Coverage = UpstreamCoverage.Covered
    )]
    [Fact]
    public async Task Waits_for_drain_before_the_next_write()
    {
        var response = new ServerResponse { EnableBackpressure = true };
        var flushCounts = new List<int>();
        var flushed = new SemaphoreSlim(0);
        response.Flush = delegate(ServerResponse current)
        {
            Assert.Same(response, current);
            flushCounts.Add(current.WrittenChunks.Count);
            flushed.Release();
        };
        Action<byte[]?>? enqueue = null;
        var stream = new ReadableStream<byte[]>(
            delegate(ReadableStreamController<byte[]> controller)
            {
                controller.Enqueue(Encoding.UTF8.GetBytes("chunk1"));
                enqueue = delegate(byte[]? value)
                {
                    if (value == null)
                    {
                        controller.Close();
                    }
                    else
                    {
                        controller.Enqueue(value);
                    }
                };
            }
        );
        var write = ServerResponseWriter.WriteAsync(response, stream, 200);
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(new[] { 1 }, flushCounts);
        Assert.NotNull(enqueue);
        Action<byte[]?> push = enqueue!;
        push(Encoding.UTF8.GetBytes("chunk2"));
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(2, response.WrittenChunks.Count);
        Assert.Equal(new[] { 1, 2 }, flushCounts);
        push(Encoding.UTF8.GetBytes("chunk3"));
        await Task.Yield();
        Assert.Equal(2, response.WriteCallCount);
        response.SimulateDrain();
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(new[] { 1, 2, 3 }, flushCounts);
        push(null);
        await write;
        Assert.True(response.Ended);
        Assert.True(response.DrainCount >= 1);
        Assert.Equal(3, response.WrittenChunks.Count);
    }

    [UpstreamTest(
        "packages/ai/src/util/write-to-server-response.test.ts::writeToServerResponse > backpressure handling::should stop waiting for drain when the client disconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    [Fact]
    public async Task Should_stop_waiting_for_drain_when_the_client_disconnects()
    {
        var response = new ServerResponse { EnableBackpressure = true };
        var flushed = new SemaphoreSlim(0);
        response.Flush = delegate
        {
            flushed.Release();
        };
        var cancelCount = 0;
        var stream = new ReadableStream<byte[]>(
            delegate(ReadableStreamController<byte[]> controller)
            {
                controller.Enqueue(Encoding.UTF8.GetBytes("chunk1"));
                controller.Enqueue(Encoding.UTF8.GetBytes("chunk2"));
                // stream stays open
            },
            cancel: delegate
            {
                cancelCount++;
                return Task.CompletedTask;
            }
        );

        var write = ServerResponseWriter.WriteAsync(response, stream);

        // second write signals backpressure; now waiting for drain:
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal(2, response.WriteCallCount);

        // simulate client disconnect while waiting for drain:
        response.Destroy();

        await write.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, cancelCount);
        Assert.Equal(2, response.WriteCallCount);
    }
}
