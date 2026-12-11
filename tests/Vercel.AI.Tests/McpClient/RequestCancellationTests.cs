// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class RequestCancellationTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > request cancellation::";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send notifications/cancelled on abort and timeout when transport enables sendsCancellationNotification",
        Coverage = UpstreamCoverage.Partial,
        Note = "A CancellationToken carries no reason, so the abort case sends no reason. The timeout case checks its reason.",
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Sends_notifications_cancelled_on_abort_and_timeout_when_the_transport_enables_it()
    {
        var transport = new HangingTransport { SendsCancellationNotification = true };
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        using var abort = new CancellationTokenSource();
        var abortedCall = client.CallToolAsync(
            "hanging-tool",
            options: new McpRequestOptions { CancellationToken = abort.Token }
        );
        var abortedId = await transport.NextCallId();

        abort.Cancel();
        var aborted = await Assert.ThrowsAsync<MCPClientError>(() => abortedCall);
        Assert.Equal("Request was aborted", aborted.Message);
        var cancelledAbort = await transport.NextNotification();
        Assert.Equal("notifications/cancelled", cancelledAbort.Method);
        Assert.Equal(abortedId, cancelledAbort.Params.GetProperty("requestId").GetInt32());
        Assert.False(cancelledAbort.Params.TryGetProperty("reason", out _));

        var timedOutCall = client.CallToolAsync(
            "hanging-tool",
            options: new McpRequestOptions { Timeout = 10 }
        );
        var timedOutId = await transport.NextCallId();
        var timedOut = await Assert.ThrowsAsync<MCPClientError>(() => timedOutCall);
        Assert.Equal("Request timed out after 10ms", timedOut.Message);
        var cancelledTimeout = await transport.NextNotification();
        Assert.Equal("notifications/cancelled", cancelledTimeout.Method);
        Assert.Equal(timedOutId, cancelledTimeout.Params.GetProperty("requestId").GetInt32());
        Assert.Equal(
            "Request timed out after 10ms",
            cancelledTimeout.Params.GetProperty("reason").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not send notifications/cancelled when sendsCancellationNotification is not enabled and should ignore late responses for cancelled requests",
        Coverage = UpstreamCoverage.Partial,
        Note = "The transport owns request ids and correlation, so a late response is ignored without a tombstone and no unknown-ID protocol error exists to assert.",
        Commit = "92d5878fd74f2f236e1710398b41b6439227ce9c"
    )]
    public async Task Does_not_send_notifications_cancelled_when_the_transport_does_not_enable_it_and_ignores_late_responses()
    {
        var transport = new HangingTransport { SendsCancellationNotification = false };
        var client = await Client.CreateAsync(transport, new McpClientOptions());

        using var abort = new CancellationTokenSource();
        var call = client.CallToolAsync(
            "hanging-tool",
            options: new McpRequestOptions { CancellationToken = abort.Token }
        );
        var id = await transport.NextCallId();
        abort.Cancel();
        await Assert.ThrowsAsync<MCPClientError>(() => call);

        Assert.Empty(transport.Notifications);

        // A late response for the cancelled request is silently ignored.
        var errors = new List<Exception>();
        transport.OnError = errors.Add;
        transport.Receive("{\"jsonrpc\":\"2.0\",\"id\":" + id + ",\"result\":{\"content\":[]}}");
        Assert.Empty(errors);
    }

    private sealed class HangingTransport : IMcpCancellationTransport, IMcpServerRequestTransport
    {
        private readonly System.Collections.Concurrent.BlockingCollection<int> _ids = [];
        private readonly System.Collections.Concurrent.BlockingCollection<(
            string Method,
            JsonElement Params
        )> _notifications = [];
        private int _next;

        public bool SendsCancellationNotification { get; init; }

        public bool DropsAbortedResponses => false;

        public List<(string Method, JsonElement Params)> Notifications { get; } = [];

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public void Receive(string json) => OnMessage!(JsonDocument.Parse(json).RootElement);

        public Task<int> NextCallId() =>
            Task.Run(() =>
                _ids.TryTake(out var id, 10_000)
                    ? id
                    : throw new TimeoutException("No request id was reported.")
            );

        public Task<(string Method, JsonElement Params)> NextNotification() =>
            Task.Run(() =>
                _notifications.TryTake(out var item, 10_000)
                    ? item
                    : throw new TimeoutException("No notification was sent.")
            );

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        ) => CallAsync(method, parameters, _ => { }, cancellationToken);

        public async Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            Action<int> onRequestId,
            CancellationToken cancellationToken
        )
        {
            if (method == "initialize")
            {
                return JsonDocument
                    .Parse(
                        "{\"protocolVersion\":\""
                            + Client.LatestLegacyProtocolVersion
                            + "\",\"capabilities\":{\"tools\":{}},\"serverInfo\":{\"name\":\"mock\",\"version\":\"1.0.0\"}}"
                    )
                    .RootElement.Clone();
            }

            var id = Interlocked.Increment(ref _next);
            onRequestId(id);
            _ids.Add(id);
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException("unreachable");
        }

        public Task NotifyAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            if (method == "notifications/initialized")
            {
                return Task.CompletedTask;
            }

            Notifications.Add((method, parameters.Clone()));
            _notifications.Add((method, parameters.Clone()));
            return Task.CompletedTask;
        }
    }
}
