// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ConnectRealtime.ConnectRealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.ConnectRealtime;

/// <summary>Port of <c>connect-realtime.test.ts</c> &gt; <c>connectRealtime</c> &gt; <c>close</c>.</summary>
public sealed class ConnectRealtimeCloseTests
{
    private const string Prefix =
        "packages/ai/src/realtime/connect-realtime.test.ts::connectRealtime > close::";
    private const string Commit = "56dde4b9f9513d7854c79b74469c4eae514506f7";

    private static TestRealtimeModel SessionCloseModel(
        TestRealtimeModel? model = null,
        IReadOnlyList<string>? connections = null
    )
    {
        model ??= new TestRealtimeModel();
        model.Capabilities = Capabilities(finalization: "session-close", connections: connections);
        return model;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the socket for models without session-close finalization",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Closes_the_socket_for_models_without_session_close_finalization()
    {
        var (connection, socket) = await OpenAsync(sendStartupEvent: false);
        await connection.CloseAsync();

        Assert.Empty(socket.Sent);
        Assert.Equal<int?>([1000], socket.Closes);
        Assert.Empty(await CollectAsync(connection.Events));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends session-close and waits for the provider to close",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_session_close_and_waits_for_the_provider_to_close()
    {
        var model = SessionCloseModel(connections: ["server-websocket"]);
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        var closing = connection.CloseAsync();
        await Wait.FlushAsync();
        Assert.Equal(
            ["""{"wire":"session-close","event":{"type":"session-close"}}"""],
            socket.Sent
        );
        Assert.False(closing.IsCompleted);

        socket.Message(Json("""{"final":true}"""));
        await Wait.FlushAsync();
        socket.ServerClose(1000);
        await closing;

        Assert.Empty(socket.Closes);
        var events = await CollectAsync(connection.Events);
        var single = Assert.Single(events);
        Assert.Equal("parsed", single.RawType);
        Assert.Equal("""{"final":true}""", RawText(single));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a dropped transport after requesting direct closure",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Accepts_a_dropped_transport_after_requesting_direct_closure()
    {
        var (connection, socket) = await OpenAsync();
        var closing = connection.CloseAsync();
        socket.ServerClose(1006);
        await closing;
        Assert.Empty(await CollectAsync(connection.Events));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "shares the first close deadline and rejects new sends during shutdown",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Shares_the_first_close_deadline_and_rejects_new_sends_during_shutdown()
    {
        var (connection, socket) = await OpenAsync(SessionCloseModel(), sendStartupEvent: false);
        var closing = connection.CloseAsync();
        Assert.Same(
            closing,
            connection.CloseAsync(new RealtimeConnectionCloseOptions { TimeoutMs = 0 })
        );

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            connection.SendAsync(
                new RealtimeModelV4ClientEvent("session-update")
                {
                    Config = new RealtimeModelV4SessionConfig(),
                }
            )
        );
        Assert.Contains("not open", error.Message);
        await Wait.FlushAsync();
        Assert.Single(socket.Sent);
        socket.ServerClose(1000);
        await closing;
        Assert.Empty(await CollectAsync(connection.Events));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports abnormal closure during finalization",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_abnormal_closure_during_finalization()
    {
        var (connection, socket) = await OpenAsync(SessionCloseModel());
        var closing = connection.CloseAsync();
        await Wait.FlushAsync();
        socket.ServerClose(1011, "finalization failed");
        await closing;

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CollectAsync(connection.Events)
        );
        Assert.Contains("finalization failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports a failed finalization send without waiting for timeout",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_a_failed_finalization_send_without_waiting_for_timeout()
    {
        var model = SessionCloseModel();
        model.SerializeHandler = _ => throw new InvalidOperationException("cannot finalize");
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        await connection.CloseAsync();
        await Wait.FlushAsync();
        Assert.Equal<int?>([1000], socket.Closes);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CollectAsync(connection.Events)
        );
        Assert.Contains("cannot finalize", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "bounds finalization even behind a stalled send",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Bounds_finalization_even_behind_a_stalled_send()
    {
        var model = SessionCloseModel();
        model.SerializeHandler = _ =>
            new TaskCompletionSource<System.Text.Json.Nodes.JsonNode?>().Task;
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        _ = connection.SendAsync(
            new RealtimeModelV4ClientEvent("session-update")
            {
                Config = new RealtimeModelV4SessionConfig(),
            }
        );
        await connection.CloseAsync(new RealtimeConnectionCloseOptions { TimeoutMs = 5 });
        await Wait.FlushAsync();

        Assert.Equal<int?>([1000], socket.Closes);
        var error = await Assert.ThrowsAsync<TimeoutException>(() =>
            CollectAsync(connection.Events)
        );
        Assert.Contains("timed out", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "forces the close when the provider does not close in time",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Forces_the_close_when_the_provider_does_not_close_in_time()
    {
        var model = SessionCloseModel(connections: ["server-websocket"]);
        var (connection, socket) = await OpenAsync(model);

        var closing = connection.CloseAsync(new RealtimeConnectionCloseOptions { TimeoutMs = 300 });
        socket.Message(Json("""{"final":true}"""));
        await closing;
        await Wait.FlushAsync();

        Assert.Equal<int?>([1000], socket.Closes);
        var iterator = Iterator(connection);
        var first = await iterator.NextAsync();
        Assert.Equal("""{"final":true}""", RawText(first!));
        var error = await Assert.ThrowsAsync<TimeoutException>(() => iterator.NextAsync());
        Assert.Contains("timed out", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "resolves immediately when already closed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Resolves_immediately_when_already_closed()
    {
        var (connection, socket) = await OpenAsync();
        socket.ServerClose(1000);
        await Wait.FlushAsync();
        await connection.CloseAsync();
        Assert.Empty(socket.Closes);
    }
}
