// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class SubscriptionsListenTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > subscriptions/listen::";

    private const string Commit = "5a21b583684150034ef4b8c649cab2ecce1433ee";

    private const string SubscriptionId = "io.modelcontextprotocol/subscriptionId";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send subscriptions/listen, resolve on acknowledgment, demultiplex change notifications across concurrent subscriptions, and ignore unacknowledged events",
        Coverage = UpstreamCoverage.Covered,
        Note = "Waits for the real 100ms acknowledgment timeout instead of fake timers.",
        Commit = Commit
    )]
    public async Task Should_send_subscriptions_listen_resolve_on_acknowledgment_demultiplex_change_notifications_across_concurrent_subscriptions_and_ignore_unacknowledged_events()
    {
        var transport = new ListenTransport();
        var errors = new List<Exception>();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { OnUncaughtError = errors.Add }
        );

        var globalNotifications = new List<JsonRpcNotification>();
        client.OnNotification(notification =>
        {
            globalNotifications.Add(notification);
            return Task.CompletedTask;
        });

        var sub1Events = new List<string>();
        var sub2Events = new List<string>();

        var sub1Task = client.SubscribeAsync(
            new McpSubscriptionFilter
            {
                ToolsListChanged = true,
                PromptsListChanged = true,
                ResourcesListChanged = true,
                ResourceSubscriptions = ["file:///a.txt", "file:///b.txt"],
            },
            notification =>
            {
                sub1Events.Add(Describe(notification));
                return Task.CompletedTask;
            },
            new McpRequestOptions { Timeout = 100 }
        );
        var sub2Task = client.SubscribeAsync(
            new McpSubscriptionFilter
            {
                ResourcesListChanged = true,
                ResourceSubscriptions = ["file:///c.txt"],
            },
            notification =>
            {
                sub2Events.Add(Describe(notification));
                return Task.CompletedTask;
            }
        );

        Assert.Equal(2, transport.Listens.Count);
        var request = transport.Listens[0].Parameters;
        Assert.Equal(
            "{\"toolsListChanged\":true,\"promptsListChanged\":true,\"resourcesListChanged\":true,\"resourceSubscriptions\":[\"file:///a.txt\",\"file:///b.txt\"]}",
            request.GetProperty("notifications").GetRawText()
        );
        var meta = request.GetProperty("_meta");
        Assert.Equal(
            Client.LatestProtocolVersion,
            meta.GetProperty("io.modelcontextprotocol/protocolVersion").GetString()
        );
        Assert.Equal(
            "{}",
            meta.GetProperty("io.modelcontextprotocol/clientCapabilities").GetRawText()
        );
        var clientInfo = meta.GetProperty("io.modelcontextprotocol/clientInfo");
        Assert.Equal("ai-sdk-mcp-client", clientInfo.GetProperty("name").GetString());
        Assert.Equal("1.0.0", clientInfo.GetProperty("version").GetString());

        var sub1Id = transport.Listens[0].Id;
        var sub2Id = transport.Listens[1].Id;

        // A change notification before acknowledgment must not reach the subscription callback.
        transport.Receive(
            $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/tools/list_changed\",\"params\":{{\"_meta\":{{\"{SubscriptionId}\":{sub1Id}}}}}}}"
        );
        Assert.Empty(sub1Events);
        Assert.Single(errors);

        // Acknowledge sub2 first (interleaved), then sub1 with the honored subset.
        transport.Receive(
            $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/subscriptions/acknowledged\",\"params\":{{\"notifications\":{{\"resourcesListChanged\":true,\"resourceSubscriptions\":[\"file:///c.txt\"]}},\"_meta\":{{\"{SubscriptionId}\":{sub2Id}}}}}}}"
        );
        transport.Receive(
            $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/subscriptions/acknowledged\",\"params\":{{\"notifications\":{{\"toolsListChanged\":true,\"promptsListChanged\":true,\"resourcesListChanged\":true,\"resourceSubscriptions\":[\"file:///a.txt\"]}},\"_meta\":{{\"{SubscriptionId}\":{sub1Id}}}}}}}"
        );

        var sub1 = await sub1Task.WaitAsync(TimeSpan.FromSeconds(10));
        var sub2 = await sub2Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal(sub1Id, sub1.Id);
        Assert.True(sub1.Notifications.ToolsListChanged);
        Assert.True(sub1.Notifications.PromptsListChanged);
        Assert.True(sub1.Notifications.ResourcesListChanged);
        Assert.Equal(["file:///a.txt"], sub1.Notifications.ResourceSubscriptions);
        Assert.Equal(sub2Id, sub2.Id);
        Assert.Null(sub2.Notifications.ToolsListChanged);
        Assert.True(sub2.Notifications.ResourcesListChanged);
        Assert.Equal(["file:///c.txt"], sub2.Notifications.ResourceSubscriptions);

        // Passing the initial acknowledgment timeout must not kill an already-acknowledged stream.
        await Task.Delay(300);
        Assert.False(sub1.Closed.IsCompleted);

        transport.Receive(Change("tools/list_changed", sub1Id));
        transport.Receive(Change("prompts/list_changed", sub1Id));
        transport.Receive(Change("resources/list_changed", sub2Id));
        transport.Receive(Change("resources/updated", sub1Id, "file:///a.txt"));
        transport.Receive(Change("resources/updated", sub2Id, "file:///c.txt"));

        Assert.Equal(
            [
                $"notifications/tools/list_changed {sub1Id}",
                $"notifications/prompts/list_changed {sub1Id}",
                $"notifications/resources/updated {sub1Id} file:///a.txt",
            ],
            sub1Events
        );
        Assert.Equal(
            [
                $"notifications/resources/list_changed {sub2Id}",
                $"notifications/resources/updated {sub2Id} file:///c.txt",
            ],
            sub2Events
        );
        // The global handler observes all incoming notifications (1 early + 2 ack + 5 change).
        Assert.Equal(8, globalNotifications.Count);

        // Graceful close through the terminal result.
        transport.Respond(sub1Id, "{\"resultType\":\"complete\"}");
        var graceful = await sub1.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(graceful.Graceful);
        Assert.Null(graceful.Reason);
        Assert.Null(graceful.Error);

        await sub2.CloseAsync();
        var closed = await sub2.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(closed.Graceful);
        Assert.Equal("Subscription closed by client", closed.Reason);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should handle server cancellation, abrupt disconnect, client close on stdio and HTTP, and legacy rejection",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_handle_server_cancellation_abrupt_disconnect_client_close_on_stdio_and_HTTP_and_legacy_rejection()
    {
        // 1. The legacy protocol era rejects subscriptions/listen.
        var legacyTransport = new ListenTransport(modern: false);
        var legacyClient = await Client.CreateAsync(legacyTransport);
        var legacyError = await Assert.ThrowsAsync<MCPClientError>(() =>
            legacyClient.SubscribeAsync(
                new McpSubscriptionFilter { ToolsListChanged = true },
                _ => Task.CompletedTask
            )
        );
        Assert.Equal(
            "subscriptions/listen requires MCP protocol version 2026-07-28",
            legacyError.Message
        );
        await legacyClient.CloseAsync();

        // 2. Stdio-style transport: server cancellation, client close, and abrupt disconnect.
        var transport = new ListenTransport(sendsCancellationNotification: true);
        var errors = new List<Exception>();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { OnUncaughtError = errors.Add }
        );

        // 2a. The server cancels an acknowledged subscription with notifications/cancelled.
        var cancelledTask = client.SubscribeAsync(
            new McpSubscriptionFilter { ToolsListChanged = true },
            _ => Task.CompletedTask
        );
        var cancelledId = transport.Listens[^1].Id;
        transport.Receive(Acknowledged(cancelledId, "{\"toolsListChanged\":true}"));
        var cancelledSub = await cancelledTask.WaitAsync(TimeSpan.FromSeconds(10));

        // An unknown cancellation id is ignored cleanly.
        transport.Receive(
            "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/cancelled\",\"params\":{\"requestId\":999999,\"reason\":\"unknown\"}}"
        );
        transport.Receive(
            $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/cancelled\",\"params\":{{\"requestId\":{cancelledId},\"reason\":\"server shutdown\"}}}}"
        );
        var cancelledResult = await cancelledSub.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(cancelledResult.Graceful);
        Assert.Equal("server shutdown", cancelledResult.Reason);

        // 2b. subscription.close() is idempotent, aborts the request token, and sends notifications/cancelled.
        var clientClosedTask = client.SubscribeAsync(
            new McpSubscriptionFilter { PromptsListChanged = true },
            _ => Task.CompletedTask
        );
        var clientClosed = transport.Listens[^1];
        Assert.False(clientClosed.Token.IsCancellationRequested);
        transport.Receive(Acknowledged(clientClosed.Id, "{\"promptsListChanged\":true}"));
        var clientClosedSub = await clientClosedTask.WaitAsync(TimeSpan.FromSeconds(10));
        await clientClosedSub.CloseAsync();
        await clientClosedSub.CloseAsync();

        Assert.True(clientClosed.Token.IsCancellationRequested);
        var clientClosedResult = await clientClosedSub.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(clientClosedResult.Graceful);
        Assert.Equal("Subscription closed by client", clientClosedResult.Reason);
        var cancel = Assert.Single(
            transport.Notifications,
            n => n.Method == "notifications/cancelled"
        );
        Assert.Equal(clientClosed.Id, cancel.Parameters.GetProperty("requestId").GetInt32());
        Assert.Equal(
            "Subscription closed by client",
            cancel.Parameters.GetProperty("reason").GetString()
        );

        // 2c. A response before the acknowledgment rejects subscribe().
        var prematureTask = client.SubscribeAsync(
            new McpSubscriptionFilter { ToolsListChanged = true },
            _ => Task.CompletedTask
        );
        transport.Respond(transport.Listens[^1].Id, "{\"resultType\":\"complete\"}");
        var premature = await Assert.ThrowsAsync<MCPClientError>(() => prematureTask);
        Assert.Equal("Server closed subscription before sending acknowledgment", premature.Message);

        // 2d. An abrupt transport disconnect completes Closed with { Graceful: false, Error }.
        var disconnectTask = client.SubscribeAsync(
            new McpSubscriptionFilter { ResourcesListChanged = true },
            _ => Task.CompletedTask
        );
        var disconnectId = transport.Listens[^1].Id;
        transport.Receive(Acknowledged(disconnectId, "{\"resourcesListChanged\":true}"));
        var disconnectSub = await disconnectTask.WaitAsync(TimeSpan.FromSeconds(10));
        transport.Disconnect();
        var disconnectResult = await disconnectSub.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(disconnectResult.Graceful);
        Assert.IsType<MCPClientError>(disconnectResult.Error);
        Assert.Empty(errors);

        // 3. HTTP-style transport: close() aborts the stream without sending notifications/cancelled.
        var httpTransport = new ListenTransport();
        var httpClient = await Client.CreateAsync(httpTransport);
        var httpTask = httpClient.SubscribeAsync(
            new McpSubscriptionFilter { ToolsListChanged = true },
            _ => Task.CompletedTask
        );
        var httpListen = httpTransport.Listens[^1];
        httpTransport.Receive(Acknowledged(httpListen.Id, "{\"toolsListChanged\":true}"));
        var httpSub = await httpTask.WaitAsync(TimeSpan.FromSeconds(10));
        await httpSub.CloseAsync();
        Assert.True(httpListen.Token.IsCancellationRequested);
        Assert.DoesNotContain(
            httpTransport.Notifications,
            n => n.Method == "notifications/cancelled"
        );
        await httpClient.CloseAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should abort the underlying subscription transport signal on graceful server completion",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_abort_the_underlying_subscription_transport_signal_on_graceful_server_completion()
    {
        var transport = new ListenTransport();
        var client = await Client.CreateAsync(transport);

        var subTask = client.SubscribeAsync(
            new McpSubscriptionFilter { ToolsListChanged = true },
            _ => Task.CompletedTask
        );
        var listen = transport.Listens[^1];
        Assert.False(listen.Token.IsCancellationRequested);

        transport.Receive(Acknowledged(listen.Id, "{\"toolsListChanged\":true}"));
        var sub = await subTask.WaitAsync(TimeSpan.FromSeconds(10));

        // The server sends the terminal result without closing the underlying stream.
        transport.Respond(listen.Id, "{\"resultType\":\"complete\"}");

        var result = await sub.Closed.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(result.Graceful);
        Assert.True(listen.Token.IsCancellationRequested);
    }

    private static string Acknowledged(int id, string filter) =>
        $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/subscriptions/acknowledged\",\"params\":{{\"notifications\":{filter},\"_meta\":{{\"{SubscriptionId}\":{id}}}}}}}";

    private static string Change(string method, int id, string? uri = null) =>
        $"{{\"jsonrpc\":\"2.0\",\"method\":\"notifications/{method}\",\"params\":{{{(uri is null ? "" : $"\"uri\":\"{uri}\",")}\"_meta\":{{\"{SubscriptionId}\":{id}}}}}}}";

    private static string Describe(McpSubscriptionNotification notification)
    {
        var id = notification.Params!.Meta!.Value.GetProperty(SubscriptionId).GetInt32();
        return notification.Params.Fields.TryGetValue("uri", out var uri)
            ? $"{notification.Method} {id} {uri.GetString()}"
            : $"{notification.Method} {id}";
    }

    private sealed record Listen(int Id, JsonElement Parameters, CancellationToken Token);

    private sealed record Sent(string Method, JsonElement Parameters);

    /// <summary>Port of <c>ProtocolDiscoveryTransport</c> with <c>subscriptions/listen</c> support.</summary>
    private sealed class ListenTransport(
        bool modern = true,
        bool sendsCancellationNotification = false
    )
        : IMcpCancellationTransport,
            IMcpServerRequestTransport,
            IMcpProtocolVersionDiscoveryTransport
    {
        private readonly Dictionary<int, TaskCompletionSource<JsonElement>> _pending = [];
        private int _next;

        public List<Listen> Listens { get; } = [];

        public List<Sent> Notifications { get; } = [];

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public bool SendsCancellationNotification => sendsCancellationNotification;

        public bool DropsAbortedResponses => false;

        public bool SupportsProtocolVersionDiscovery => modern;

        public bool WaitsForProtocolVersionDiscovery => false;

        public string? ProtocolVersion { get; private set; }

        public void SetProtocolVersion(string version) => ProtocolVersion = version;

        public void Receive(string json) => OnMessage!(JsonDocument.Parse(json).RootElement);

        public void Respond(int id, string result)
        {
            TaskCompletionSource<JsonElement> pending;
            lock (_pending)
            {
                pending = _pending[id];
            }

            pending.TrySetResult(JsonDocument.Parse(result).RootElement.Clone());
        }

        public void Disconnect()
        {
            lock (_pending)
            {
                foreach (var pending in _pending.Values)
                {
                    pending.TrySetException(new MCPClientError("Connection closed"));
                }
            }
        }

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task NotifyAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            Notifications.Add(new Sent(method, parameters.Clone()));
            return Task.CompletedTask;
        }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        ) => CallAsync(method, parameters, _ => { }, cancellationToken);

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            Action<int> onRequestId,
            CancellationToken cancellationToken
        )
        {
            switch (method)
            {
                case "server/discover":
                    return Task.FromResult(
                        Parse(
                            "{\"resultType\":\"complete\",\"supportedVersions\":[\""
                                + Client.LatestProtocolVersion
                                + "\"],\"capabilities\":{\"tools\":{}},\"_meta\":{\"io.modelcontextprotocol/serverInfo\":{\"name\":\"modern-test-server\",\"version\":\"1.0.0\"}}}"
                        )
                    );
                case "initialize":
                    return Task.FromResult(
                        Parse(
                            "{\"protocolVersion\":\""
                                + Client.LatestLegacyProtocolVersion
                                + "\",\"serverInfo\":{\"name\":\"legacy-test-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
                        )
                    );
                case "subscriptions/listen":
                    var id = Interlocked.Increment(ref _next);
                    onRequestId(id);
                    var pending = new TaskCompletionSource<JsonElement>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                    lock (_pending)
                    {
                        _pending[id] = pending;
                    }

                    Listens.Add(new Listen(id, parameters.Clone(), cancellationToken));
                    cancellationToken.Register(() => pending.TrySetCanceled(cancellationToken));
                    return pending.Task;
                default:
                    return Task.FromResult(Parse("{}"));
            }
        }

        private static JsonElement Parse(string json)
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }
    }
}
