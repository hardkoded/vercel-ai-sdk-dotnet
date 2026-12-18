// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ConnectRealtime.ConnectRealtimeFixtures;
using Connect = Vercel.AI.ConnectRealtime;

namespace Vercel.AI.Tests.Upstream.ConnectRealtime;

/// <summary>Port of <c>connect-realtime.test.ts</c> &gt; <c>connectRealtime</c> &gt; <c>connecting</c>.</summary>
public sealed class ConnectRealtimeConnectingTests
{
    private const string Prefix =
        "packages/ai/src/realtime/connect-realtime.test.ts::connectRealtime > connecting::";
    private const string Commit = "56dde4b9f9513d7854c79b74469c4eae514506f7";

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [UpstreamTest(
        Prefix + "rejects models without server-owned connections %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "Case 0 is a model without GetServerWebSocketConfigAsync."
    )]
    public async Task Rejects_models_without_server_owned_connections(int scenario)
    {
        IRealtimeModel model =
            scenario == 0
                ? new ClientOnlyRealtimeModel(new TestRealtimeModel())
                : new TestRealtimeModel
                {
                    Capabilities = Capabilities(connections: ["client-secret-websocket"]),
                };

        var error = await Assert.ThrowsAsync<UnsupportedFunctionalityException>(() =>
            Connect.ConnectAsync(Options(model, new Sockets()))
        );
        Assert.Contains(
            "server-owned WebSocket connections for test.realtime realtime model test-model",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects when the socket closes before opening",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_when_the_socket_closes_before_opening()
    {
        var sockets = new Sockets();
        var connecting = Connect.ConnectAsync(Options(new TestRealtimeModel(), sockets));
        await Wait.UntilAsync(() => sockets.Count > 0);
        sockets.Last.OnError?.Invoke(null);
        sockets.Last.ServerClose(1006);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => connecting);
        Assert.Contains("Realtime WebSocket failed to connect", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects when the signal is already aborted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "A CancellationToken has no reason, so the rejection is an OperationCanceledException instead of the 'stop' error."
    )]
    public async Task Rejects_when_the_signal_is_already_aborted()
    {
        using var controller = new CancellationTokenSource();
        controller.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Connect.ConnectAsync(
                Options(new TestRealtimeModel(), new Sockets(), abortSignal: controller.Token)
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the connection when the signal aborts after opening",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "A CancellationToken has no reason, so the iterator throws an OperationCanceledException instead of the 'session timed out' error."
    )]
    public async Task Closes_the_connection_when_the_signal_aborts_after_opening()
    {
        using var controller = new CancellationTokenSource();
        var (connection, socket) = await OpenAsync(abortSignal: controller.Token);

        controller.Cancel();
        await Wait.FlushAsync();

        Assert.Equal<int?>([1000], socket.Closes);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CollectAsync(connection.Events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects and closes when the startup event fails to serialize",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_and_closes_when_the_startup_event_fails_to_serialize()
    {
        var model = new TestRealtimeModel
        {
            SerializeHandler = _ => throw new InvalidOperationException("bad config"),
        };
        var sockets = new Sockets();
        var connecting = Connect.ConnectAsync(
            Options(model, sockets, new RealtimeModelV4SessionConfig())
        );
        await Wait.UntilAsync(() => sockets.Count > 0);
        var socket = sockets.Last;
        socket.Open();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => connecting);
        Assert.Contains("bad config", error.Message);
        await Wait.FlushAsync();
        Assert.Equal<int?>([1000], socket.Closes);
    }
}
