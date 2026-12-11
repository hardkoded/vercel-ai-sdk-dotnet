// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Text.Json;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.McpClient;

public sealed class ProgressNotificationsTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-client.test.ts::MCPClient > progress notifications::";

    private const string Commit = "92d16a9b38b09858686ff15c8db375aa8921bed3";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [UpstreamTest(
        Prefix
            + "should attach _meta.progressToken in %s era, route matching notifications, and ignore unknown or completed tokens",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_attach_meta_progressToken_in_era_route_matching_notifications_and_ignore_unknown_or_completed_tokens(
        bool modern
    )
    {
        var errors = new ConcurrentQueue<Exception>();
        var transport = new ProgressTransport(modern);
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { OnUncaughtError = errors.Enqueue }
        );

        var globalNotifications = new List<JsonRpcNotification>();
        client.OnNotification(notification =>
        {
            globalNotifications.Add(notification);
            return Task.CompletedTask;
        });

        var progressEvents = new List<ProgressNotificationParams>();
        var call = client.CallToolAsync(
            "progress-tool",
            options: new McpRequestOptions { OnProgress = progressEvents.Add }
        );

        var sent = await transport.NextToolCall();
        var meta = sent.Parameters.GetProperty("_meta");
        var progressToken = meta.GetProperty("progressToken").GetInt64();
        Assert.Equal(sent.RequestId, progressToken);
        if (modern)
        {
            Assert.Equal(
                Client.LatestProtocolVersion,
                meta.GetProperty("io.modelcontextprotocol/protocolVersion").GetString()
            );
        }

        // Matching progress notification is routed to onProgress and onNotification
        transport.Receive(Progress(progressToken.ToString(), 1, 2, "halfway"));

        // Unknown token is ignored by progress handler without error
        transport.Receive(Progress("\"unknown-token\"", 1));

        // Complete the tool call
        sent.Complete(
            (modern ? "{\"resultType\":\"complete\"," : "{")
                + "\"content\":[{\"type\":\"text\",\"text\":\"done\"}]}"
        );

        var result = await call;
        Assert.Equal("done", result.GetProperty("content")[0].GetProperty("text").GetString());

        // Late progress for already-completed token is ignored
        transport.Receive(Progress(progressToken.ToString(), 2, 2, "too-late"));

        var received = Assert.Single(progressEvents);
        Assert.Equal(progressToken, received.ProgressToken.NumberValue);
        Assert.Equal(1, received.Progress);
        Assert.Equal(2, received.Total);
        Assert.Equal("halfway", received.Message);
        Assert.Equal(3, globalNotifications.Count);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should reset timeout on matching progress updates on modern callTool while enforcing maxTotalTimeout",
        Coverage = UpstreamCoverage.Covered,
        Note = "Uses real timers with longer intervals instead of fake timers.",
        Commit = Commit
    )]
    public async Task Should_reset_timeout_on_matching_progress_updates_on_modern_callTool_while_enforcing_maxTotalTimeout()
    {
        var transport = new ProgressTransport(modern: true);
        var client = await Client.CreateAsync(transport);

        // 1. Progress resets timeout so a call longer than `timeout` succeeds
        var receivedProgress = new ConcurrentQueue<double>();
        var succeedingCall = client.CallToolAsync(
            "long-tool",
            options: new McpRequestOptions
            {
                Timeout = 400,
                MaxTotalTimeout = 1500,
                ResetTimeoutOnProgress = true,
                OnProgress = progress => receivedProgress.Enqueue(progress.Progress),
            }
        );
        var first = await transport.NextToolCall();
        var firstToken = first.ProgressToken;

        await Task.Delay(280);
        transport.Receive(Progress(firstToken, 1, 3));
        await Task.Delay(280);
        transport.Receive(Progress(firstToken, 2, 3));
        await Task.Delay(280);
        first.Complete(
            "{\"resultType\":\"complete\",\"content\":[{\"type\":\"text\",\"text\":\"finished\"}]}"
        );

        var finished = await succeedingCall;
        Assert.Equal(
            "finished",
            finished.GetProperty("content")[0].GetProperty("text").GetString()
        );
        Assert.Equal([1d, 2d], receivedProgress.ToArray());

        // 2. Continuous progress still hits maxTotalTimeout
        var boundedCall = client.CallToolAsync(
            "unbounded-tool",
            options: new McpRequestOptions
            {
                Timeout = 400,
                MaxTotalTimeout = 1000,
                ResetTimeoutOnProgress = true,
                OnProgress = _ => { },
            }
        );
        var second = await transport.NextToolCall();
        var bounded = Assert.ThrowsAsync<MCPClientError>(() => boundedCall);
        for (var step = 1; step <= 4; step++)
        {
            await Task.Delay(280);
            transport.Receive(Progress(second.ProgressToken, step));
        }

        Assert.Equal("Request timed out after 1000ms", (await bounded).Message);

        // 3. Zero timeouts reject cleanly without sending
        var sentBeforeZero = transport.ToolCallCount;
        var zeroTimeout = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync(
                "zero-timeout",
                options: new McpRequestOptions
                {
                    Timeout = 0,
                    ResetTimeoutOnProgress = true,
                    OnProgress = _ => { },
                }
            )
        );
        Assert.Contains("Request timed out after 0ms", zeroTimeout.Message);
        var zeroMax = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.CallToolAsync(
                "zero-max-timeout",
                options: new McpRequestOptions
                {
                    Timeout = 100,
                    MaxTotalTimeout = 0,
                    ResetTimeoutOnProgress = true,
                    OnProgress = _ => { },
                }
            )
        );
        Assert.Contains("Request timed out after 0ms", zeroMax.Message);
        Assert.Equal(sentBeforeZero, transport.ToolCallCount);
    }

    private static string Progress(
        string token,
        double progress,
        double? total = null,
        string? message = null
    ) =>
        "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/progress\",\"params\":{\"progressToken\":"
        + token
        + ",\"progress\":"
        + progress.ToString(System.Globalization.CultureInfo.InvariantCulture)
        + (
            total is { } t
                ? ",\"total\":" + t.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : ""
        )
        + (message is null ? "" : ",\"message\":\"" + message + "\"")
        + "}}";

    private static string Progress(JsonElement token, double progress, double? total = null) =>
        Progress(token.GetRawText(), progress, total);

    private static JsonElement ParseClone(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private sealed class ToolCall(JsonElement parameters, int requestId)
    {
        private readonly TaskCompletionSource<JsonElement> _result = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        public JsonElement Parameters { get; } = parameters;

        public int RequestId { get; } = requestId;

        public JsonElement ProgressToken =>
            Parameters.GetProperty("_meta").GetProperty("progressToken");

        public Task<JsonElement> Result => _result.Task;

        public void Complete(string json) => _result.TrySetResult(ParseClone(json));
    }

    private sealed class ProgressTransport(bool modern)
        : IMcpProtocolVersionDiscoveryTransport,
            IMcpServerRequestTransport,
            IMcpRequestIdTransport
    {
        private int _lastId;
        public bool SendsCancellationNotification => true;

        public bool DropsAbortedResponses => false;

        public int ReserveRequestId() => Interlocked.Increment(ref _lastId);

        public Task NotifyAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        ) => Task.CompletedTask;

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            Action<int> onRequestId,
            CancellationToken cancellationToken
        )
        {
            onRequestId(ReserveRequestId());
            return CallAsync(method, parameters, cancellationToken);
        }

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            IReadOnlyDictionary<string, string>? headers,
            int requestId,
            CancellationToken cancellationToken
        ) => CallCoreAsync(method, parameters, requestId, cancellationToken);

        private readonly BlockingCollection<ToolCall> _calls = [];
        private int _toolCallCount;

        public int ToolCallCount => Volatile.Read(ref _toolCallCount);

        public bool SupportsProtocolVersionDiscovery => true;

        public bool WaitsForProtocolVersionDiscovery => false;

        public string? ProtocolVersion { get; private set; }

        public Action<JsonElement>? OnMessage { get; set; }

        public Action<Exception>? OnError { get; set; }

        public void SetProtocolVersion(string version) => ProtocolVersion = version;

        public void Receive(string json) => OnMessage!(ParseClone(json));

        public Task<ToolCall> NextToolCall() =>
            Task.Run(() =>
                _calls.TryTake(out var call, 10_000)
                    ? call
                    : throw new TimeoutException("No tools/call was sent.")
            );

        public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        ) => CallCoreAsync(method, parameters, 0, cancellationToken);

        private async Task<JsonElement> CallCoreAsync(
            string method,
            JsonElement parameters,
            int requestId,
            CancellationToken cancellationToken
        )
        {
            switch (method)
            {
                case "server/discover":
                    if (!modern)
                    {
                        throw new MCPClientError("Method not found", code: -32601);
                    }

                    return Parse(
                        "{\"resultType\":\"complete\",\"supportedVersions\":[\""
                            + Client.LatestProtocolVersion
                            + "\"],\"capabilities\":{\"tools\":{}},\"_meta\":{\"io.modelcontextprotocol/serverInfo\":{\"name\":\"modern-test-server\",\"version\":\"1.0.0\"}}}"
                    );
                case "initialize":
                    return Parse(
                        "{\"protocolVersion\":\""
                            + Client.LatestLegacyProtocolVersion
                            + "\",\"serverInfo\":{\"name\":\"legacy-test-server\",\"version\":\"1.0.0\"},\"capabilities\":{\"tools\":{}}}"
                    );
                case "tools/call":
                    Interlocked.Increment(ref _toolCallCount);
                    var call = new ToolCall(parameters.Clone(), requestId);
                    _calls.Add(call);
                    return await call.Result.WaitAsync(cancellationToken);
                default:
                    return Parse("{}");
            }
        }

        private static JsonElement Parse(string json)
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }
    }
}
