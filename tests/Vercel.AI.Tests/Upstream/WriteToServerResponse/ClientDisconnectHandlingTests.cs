// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.WriteToServerResponse;

public sealed class ClientDisconnectHandlingTests
{
    [UpstreamTest(
        "packages/ai/src/util/write-to-server-response.test.ts::writeToServerResponse > client disconnect handling::should cancel the stream when the client disconnects before the stream ends",
        Coverage = UpstreamCoverage.Covered
    )]
    [Fact]
    public async Task Should_cancel_the_stream_when_the_client_disconnects_before_the_stream_ends()
    {
        var response = new ServerResponse();
        var flushed = new SemaphoreSlim(0);
        response.Flush = delegate
        {
            flushed.Release();
        };
        var cancelCount = 0;
        ReadableStreamController<byte[]>? source = null;
        var stream = new ReadableStream<byte[]>(
            delegate(ReadableStreamController<byte[]> controller)
            {
                source = controller;
            },
            cancel: delegate
            {
                cancelCount++;
                return Task.CompletedTask;
            }
        );

        var write = ServerResponseWriter.WriteAsync(response, stream);

        source!.Enqueue(Encoding.UTF8.GetBytes("chunk1"));
        Assert.True(await flushed.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Single(response.WrittenChunks);

        // simulate client disconnect (premature close):
        response.Destroy();

        await write.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, cancelCount);
        Assert.Single(response.WrittenChunks);
    }

    [UpstreamTest(
        "packages/ai/src/util/write-to-server-response.test.ts::writeToServerResponse > client disconnect handling::should cancel the stream when the response is already destroyed",
        Coverage = UpstreamCoverage.Covered
    )]
    [Fact]
    public async Task Should_cancel_the_stream_when_the_response_is_already_destroyed()
    {
        var response = new ServerResponse();
        response.Destroy();
        var cancelCount = 0;
        var stream = new ReadableStream<byte[]>(
            cancel: delegate
            {
                cancelCount++;
                return Task.CompletedTask;
            }
        );

        await ServerResponseWriter.WriteAsync(response, stream).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, cancelCount);
        Assert.Empty(response.WrittenChunks);
        Assert.False(response.Ended);
    }

    [UpstreamTest(
        "packages/ai/src/util/write-to-server-response.test.ts::writeToServerResponse > client disconnect handling::should not cancel the stream when close fires after the response finished",
        Coverage = UpstreamCoverage.Covered
    )]
    [Fact]
    public async Task Should_not_cancel_the_stream_when_close_fires_after_the_response_finished()
    {
        var response = new ServerResponse();
        var cancelCount = 0;
        var stream = new ReadableStream<byte[]>(
            delegate(ReadableStreamController<byte[]> controller)
            {
                controller.Enqueue(Encoding.UTF8.GetBytes("chunk1"));
                controller.Close();
            },
            cancel: delegate
            {
                cancelCount++;
                return Task.CompletedTask;
            }
        );

        await ServerResponseWriter.WriteAsync(response, stream);

        // regular close event after the response has finished:
        response.Destroy();

        Assert.Equal(0, cancelCount);
        Assert.True(response.Ended);
        Assert.Single(response.WrittenChunks);
    }
}
