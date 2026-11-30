// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.RealtimeFixtures;

/// <summary>Port of <c>__fixtures__/fake-realtime.ts</c> <c>liveModel</c>.</summary>
public sealed class FakeRealtimeModel
    : IClientRealtimeModel,
        ICapableRealtimeModel,
        IWebSocketConfigRealtimeModel
{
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
        clientEvent => Task.FromResult<JsonNode?>(new JsonObject { ["type"] = clientEvent.Type });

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

/// <summary>Port of the <c>flushEvents</c> and <c>deferred</c> helpers of <c>__fixtures__/fake-realtime.ts</c>.</summary>
public static class FakeRealtime
{
    public static Task FlushEvents() => Task.Delay(100);

    public static TaskCompletionSource<T> Deferred<T>() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}
