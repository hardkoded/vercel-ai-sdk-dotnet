// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Tests.Upstream.ConnectRealtime;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ConnectRealtime.ConnectRealtimeFixtures;

namespace Vercel.AI.Tests.ConnectRealtime;

/// <summary>.NET-only behavior of <c>RealtimeConnection</c>. Upstream has no <c>it</c> for a cancellation token or <c>DisposeAsync</c>.</summary>
public sealed class ConnectRealtimeDotNetTests
{
    [Fact]
    public async Task Cancelling_the_enumerator_token_closes_the_socket()
    {
        using var cancellation = new CancellationTokenSource();
        var (connection, socket) = await OpenAsync();
        var iterator = connection.Events.GetAsyncEnumerator(cancellation.Token);
        var next = iterator.MoveNextAsync().AsTask();

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => next);
        Assert.Equal<int?>([1000], socket.Closes);
    }

    [Fact]
    public async Task A_negative_close_timeout_is_an_immediate_deadline()
    {
        var model = new TestRealtimeModel
        {
            SerializeHandler = _ =>
                new TaskCompletionSource<System.Text.Json.Nodes.JsonNode?>().Task,
            Capabilities = ConnectRealtimeFixtures.Capabilities(finalization: "session-close"),
        };
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        await connection.CloseAsync(new RealtimeConnectionCloseOptions { TimeoutMs = -5 });
        await Wait.FlushAsync();

        Assert.Equal<int?>([1000], socket.Closes);
    }

    [Fact]
    public async Task DisposeAsync_closes_the_connection()
    {
        var (connection, socket) = await OpenAsync(sendStartupEvent: false);

        await connection.DisposeAsync();

        Assert.Equal<int?>([1000], socket.Closes);
    }
}
