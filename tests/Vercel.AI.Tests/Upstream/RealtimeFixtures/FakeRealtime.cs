// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>Port of <c>__fixtures__/fake-realtime.ts</c> <c>liveModel</c>.</summary>
public sealed class FakeRealtimeModel
    : IClientRealtimeModel,
        ICapableRealtimeModel,
        IWebSocketConfigRealtimeModel,
        IRealtimeEventChannelObserver,
        IRealtimeTaskObserver
{
    public FakeRealtimeModel() => FakeRealtime.TrackChannels();

    void IRealtimeEventChannelObserver.OnChannelCreated(Vercel.AI.RealtimeEventChannel channel) =>
        FakeRealtime.Track(channel);

    void IRealtimeTaskObserver.OnTaskStarted(Task task) => FakeRealtime.Track(task);

    /// <summary>The capabilities of <c>liveModel</c>: a continuous conversation over a WebSocket.</summary>
    public RealtimeModelV4Capabilities? Capabilities { get; set; } =
        new()
        {
            Conversation = "continuous",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Startup = "session-start",
            Finalization = "session-close",
        };

    /// <summary><c>getWebSocketConfig: vi.fn()</c>: returns no config unless a test sets a handler.</summary>
    public Func<
        string,
        string,
        RealtimeModelV4WebSocketConfig?
    > GetWebSocketConfigHandler { get; set; } = (_, _) => null;

    public RealtimeModelV4WebSocketConfig? GetWebSocketConfig(string token, string url) =>
        GetWebSocketConfigHandler(token, url);

    /// <summary>Port of <c>liveModel</c> of <c>__fixtures__/fake-webrtc.ts</c>.</summary>
    public static FakeRealtimeModel Live() =>
        new()
        {
            Capabilities = new RealtimeModelV4Capabilities
            {
                Conversation = "continuous",
                Transports = ["webrtc", "websocket"],
                Connections = ["webrtc", "server-websocket"],
                Startup = "session-start",
                Finalization = "session-close",
            },
            ParseServerEventHandler = raw => [ParseLive(raw)],
            SerializeClientEventHandler = clientEvent =>
                Task.FromResult<JsonNode?>(SerializeLive(clientEvent)),
        };

    public string Provider => "test";

    public string ModelId => "live";

    public Func<
        JsonElement,
        IReadOnlyList<RealtimeModelV4ServerEvent>
    > ParseServerEventHandler { get; set; } = raw => [EventFromRaw(raw)];

    public Func<
        Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>>
    >? CreateServerEventParserHandler { get; set; }

    public Func<
        RealtimeModelV4ClientEvent,
        Task<JsonNode?>
    > SerializeClientEventHandler { get; set; } =
        clientEvent => Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));

    public Uri BuildUri() => new("wss://example.test");

    public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw) =>
        ParseServerEventHandler(raw);

    public Func<
        JsonElement,
        IReadOnlyList<RealtimeModelV4ServerEvent>
    >? CreateServerEventParser() => CreateServerEventParserHandler?.Invoke();

    public Task<JsonNode?> SerializeClientEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    ) => SerializeClientEventHandler(clientEvent);

    public JsonNode? GetHealthCheckResponse(JsonElement raw) => null;

    public Func<RealtimeModelV4WebRTCConfig?>? GetWebRTCConfigHandler { get; set; }

    public RealtimeModelV4WebRTCConfig? GetWebRTCConfig() =>
        GetWebRTCConfigHandler != null ? GetWebRTCConfigHandler() : new("model-events");

    /// <summary>The identity parser of <c>liveModel</c>: <c>event =&gt; event as RealtimeServerEvent</c>.</summary>
    public static RealtimeModelV4ServerEvent ParseLive(JsonElement raw)
    {
        string? Str(string name) =>
            raw.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString()
                : null;
        double? Num(string name) =>
            raw.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number
                ? v.GetDouble()
                : null;
        var serverEvent = EventFromRaw(raw);
        serverEvent.SessionId = Str("sessionId");
        serverEvent.ResponseId = Str("responseId");
        serverEvent.ItemId = Str("itemId");
        serverEvent.CallId = Str("callId");
        serverEvent.Name = Str("name");
        serverEvent.Arguments = Str("arguments");
        serverEvent.Message = Str("message");
        serverEvent.DelegationMode = Str("delegationMode");
        serverEvent.Reason = Str("reason");
        serverEvent.Speaker = Str("speaker");
        serverEvent.Delta = Str("delta");
        serverEvent.StartMs = Num("startMs");
        serverEvent.EndMs = Num("endMs");
        serverEvent.DelegationId = Str("delegationId");
        serverEvent.Target = Str("target");
        serverEvent.ClientEventId = Str("clientEventId");
        serverEvent.Command = Str("command");
        serverEvent.RawType = Str("rawType");
        return serverEvent;
    }

    /// <summary>The identity serializer of <c>liveModel</c>: <c>async event =&gt; event</c>.</summary>
    public static JsonObject SerializeLive(RealtimeModelV4ClientEvent clientEvent)
    {
        var json = new JsonObject { ["type"] = clientEvent.Type };
        if (clientEvent.Type == "context-append")
        {
            json["content"] = clientEvent.Content;
            json["delegationId"] = clientEvent.DelegationId;
        }
        else if (clientEvent.Content != null)
        {
            json["content"] = clientEvent.Content;
        }

        if (clientEvent.EventId != null)
        {
            json["eventId"] = clientEvent.EventId;
        }

        return json;
    }

    /// <summary>The identity parser of the fixture: <c>event =&gt; event as RealtimeServerEvent</c>.</summary>
    public static RealtimeModelV4ServerEvent EventFromRaw(JsonElement raw)
    {
        var serverEvent = new RealtimeModelV4ServerEvent(raw.GetProperty("type").GetString()!)
        {
            Raw = raw,
        };
        if (raw.TryGetProperty("sessionId", out var sessionId))
        {
            serverEvent.SessionId = sessionId.GetString();
        }

        if (raw.TryGetProperty("delta", out var delta))
        {
            serverEvent.Delta = delta.GetString();
        }

        if (raw.TryGetProperty("delegationMode", out var delegationMode))
        {
            serverEvent.DelegationMode = delegationMode.GetString();
        }

        if (raw.TryGetProperty("command", out var command))
        {
            serverEvent.Command = command.GetString();
        }

        if (raw.TryGetProperty("clientEventId", out var clientEventId))
        {
            serverEvent.ClientEventId = clientEventId.GetString();
        }

        if (raw.TryGetProperty("reason", out var reason))
        {
            serverEvent.Reason = reason.GetString();
        }

        if (raw.TryGetProperty("usage", out var usage))
        {
            serverEvent.Usage = new RealtimeModelV4Usage
            {
                Seconds = usage.GetProperty("seconds").GetDouble(),
            };
        }

        return serverEvent;
    }
}

/// <summary>Port of <c>liveModel</c> serialization: the event as the wire carries it.</summary>
public static class FakeLiveSerializer
{
    public static JsonNode? Serialize(RealtimeModelV4ClientEvent clientEvent)
    {
        var node = new JsonObject { ["type"] = clientEvent.Type };
        if (clientEvent.EventId != null)
        {
            node["eventId"] = clientEvent.EventId;
        }

        if (clientEvent.Audio != null)
        {
            node["audio"] = clientEvent.Audio;
        }

        if (clientEvent.ItemId != null)
        {
            node["itemId"] = clientEvent.ItemId;
        }

        if (clientEvent.ContentIndex != null)
        {
            node["contentIndex"] = clientEvent.ContentIndex;
        }

        if (clientEvent.AudioEndMs != null)
        {
            node["audioEndMs"] = clientEvent.AudioEndMs;
        }

        if (clientEvent.DelegationId != null)
        {
            node["delegationId"] = clientEvent.DelegationId;
        }

        if (clientEvent.Content != null)
        {
            node["content"] = clientEvent.Content;
        }

        if (clientEvent.Item?.Text != null)
        {
            node["text"] = clientEvent.Item.Text;
        }

        if (clientEvent.Config is { } config)
        {
            var json = new JsonObject();
            if (config.Instructions != null)
            {
                json["instructions"] = config.Instructions;
            }

            if (config.InputAudioFormatType != null || config.InputAudioFormatRate != null)
            {
                json["inputAudioFormat"] = Format(
                    config.InputAudioFormatType,
                    config.InputAudioFormatRate
                );
            }

            if (config.OutputAudioFormatType != null || config.OutputAudioFormatRate != null)
            {
                json["outputAudioFormat"] = Format(
                    config.OutputAudioFormatType,
                    config.OutputAudioFormatRate
                );
            }

            if (config.Tools != null)
            {
                var tools = new JsonArray();
                foreach (var tool in config.Tools)
                {
                    tools.Add(
                        new JsonObject
                        {
                            ["type"] = "function",
                            ["name"] = tool.Name,
                            ["parameters"] = JsonNode.Parse(tool.Parameters.GetRawText()),
                        }
                    );
                }

                json["tools"] = tools;
            }

            node["config"] = json;
        }

        return node;
    }

    private static JsonObject Format(string? type, int? rate)
    {
        var format = new JsonObject();
        if (type != null)
        {
            format["type"] = type;
        }

        if (rate != null)
        {
            format["rate"] = rate;
        }

        return format;
    }
}

/// <summary>Port of the <c>flushEvents</c> and <c>deferred</c> helpers of <c>__fixtures__/fake-realtime.ts</c>.</summary>
public static class FakeRealtime
{
    // Each test has its own execution context, so each test has its own scope.
    private static readonly AsyncLocal<Scope?> CurrentScope = new();

    /// <summary>Call from a model's constructor, so that <see cref="FlushEvents"/> sees its channels.</summary>
    public static void TrackChannels() => CurrentScope.Value ??= new();

    public static void Track(Vercel.AI.RealtimeEventChannel channel) =>
        CurrentScope.Value?.Channels.Enqueue(channel);

    public static void Track(Task task) => CurrentScope.Value?.Tasks.Enqueue(task);

    /// <summary>
    /// Port of <c>flushEvents</c>. Upstream drains the microtask queue. Here the channel queues and the tasks that are not
    /// awaited run on the thread pool, so this also waits until both are done. The delays cover the work that is not
    /// tracked.
    /// </summary>
    public static async Task FlushEvents()
    {
        var scope = CurrentScope.Value;
        var progress = scope?.Progress ?? default;
        await Task.Delay(100);
        if (scope is null || !scope.Busy)
        {
            return;
        }

        // Idle turns, not elapsed time: on a loaded runner the turns are slow too, so the wait grows with the load.
        var idle = 0;
        while (scope.Busy)
        {
            var now = scope.Progress;
            if (now != progress)
            {
                progress = now;
                idle = 0;
            }
            else if (++idle >= scope.IdleLimit)
            {
                return;
            }

            await Task.Delay(10);
        }

        // The work that the last message started.
        await Task.Delay(100);
    }

    public static TaskCompletionSource<T> Deferred<T>()
    {
        var deferred = new TaskCompletionSource<T>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        TrackChannels();
        CurrentScope.Value!.Deferred.Enqueue(deferred.Task);
        return deferred;
    }

    private sealed class Scope
    {
        public ConcurrentQueue<Vercel.AI.RealtimeEventChannel> Channels { get; } = new();

        public ConcurrentQueue<Task> Deferred { get; } = new();

        public ConcurrentQueue<Task> Tasks { get; } = new();

        private int QueuedWork => Channels.Sum(c => c.QueuedWork);

        private int RunningTasks => Tasks.Count(t => !t.IsCompleted);

        public bool Busy => QueuedWork > 0 || RunningTasks > 0;

        public (int Queued, int Running, int Started) Progress =>
            (QueuedWork, RunningTasks, Tasks.Count);

        // An unresolved deferred means that the test holds work open on purpose. Then do not wait long: upstream's
        // flushEvents does not advance time, and the session has timers on the real clock.
        public int IdleLimit => Deferred.All(t => t.IsCompleted) ? 500 : 20;
    }
}
