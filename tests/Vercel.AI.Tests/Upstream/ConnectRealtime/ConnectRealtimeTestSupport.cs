// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using Connect = Vercel.AI.ConnectRealtime;

namespace Vercel.AI.Tests.Upstream.ConnectRealtime;

/// <summary>Port of the <c>MockWebSocket</c> bookkeeping of <c>connect-realtime.test.ts</c>.</summary>
internal sealed class Sockets
{
    private readonly object _gate = new();
    private readonly List<MockWebSocket> _instances = [];

    public MockWebSocket Last
    {
        get
        {
            lock (_gate)
            {
                return _instances[^1];
            }
        }
    }

    public int Count
    {
        get
        {
            lock (_gate)
            {
                return _instances.Count;
            }
        }
    }

    /// <summary>Maps to <c>webSocket = MockWebSocket</c>. A closed socket reports the close asynchronously, as the upstream mock does.</summary>
    public WebSocketFactory Factory =>
        (url, protocols, headers) =>
        {
            var socket = new MockWebSocket(url, protocols, headers);
            socket.CloseHook = () =>
            {
                var code = socket.Closes.Count > 0 ? socket.Closes[^1] : null;
                _ = Task.Run(async () =>
                {
                    await Task.Delay(1);
                    socket.ServerClose(code ?? 1005);
                });
            };
            lock (_gate)
            {
                _instances.Add(socket);
            }

            return socket;
        };
}

/// <summary>Port of <c>createModel</c> of <c>connect-realtime.test.ts</c>.</summary>
internal sealed class TestRealtimeModel
    : IClientRealtimeModel,
        IServerWebSocketRealtimeModel,
        ICapableRealtimeModel
{
    private readonly List<RealtimeModelV4SessionIntent?> _intents = [];

    public RealtimeModelV4Capabilities? Capabilities { get; set; } =
        new()
        {
            Conversation = "turn-based",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
        };

    public Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>> ParseHandler { get; set; } =
        raw => [Custom("parsed", raw)];

    public Func<
        Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>>
    >? CreateParserHandler { get; set; }

    public Func<RealtimeModelV4ClientEvent, Task<JsonNode?>> SerializeHandler { get; set; } =
        clientEvent => Task.FromResult<JsonNode?>(Wire(clientEvent));

    public Func<JsonElement, JsonNode?>? HealthCheckHandler { get; set; }

    public IReadOnlyList<RealtimeModelV4SessionIntent?> Intents
    {
        get
        {
            lock (_intents)
            {
                return [.. _intents];
            }
        }
    }

    public string Provider => "test.realtime";

    public string ModelId => "test-model";

    public static RealtimeModelV4ServerEvent Custom(string rawType, JsonElement raw) =>
        new("custom") { RawType = rawType, Raw = raw };

    /// <summary>Maps to the default <c>serializeClientEvent</c>: <c>{ wire: event.type, event }</c>.</summary>
    public static JsonNode Wire(RealtimeModelV4ClientEvent clientEvent)
    {
        var inner = new JsonObject { ["type"] = clientEvent.Type };
        if (clientEvent.Config is { } config)
        {
            var configNode = new JsonObject();
            if (config.Instructions is not null)
            {
                configNode["instructions"] = config.Instructions;
            }

            inner["config"] = configNode;
        }

        return new JsonObject { ["wire"] = clientEvent.Type, ["event"] = inner };
    }

    public Uri BuildUri() => new("wss://example.com/live");

    public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<RealtimeModelV4ServerConnection> GetServerWebSocketConfigAsync(
        RealtimeModelV4SessionIntent? intent,
        CancellationToken cancellationToken
    )
    {
        lock (_intents)
        {
            _intents.Add(intent);
        }

        return Task.FromResult(
            new RealtimeModelV4ServerConnection(
                "wss://example.com/live",
                new Dictionary<string, string> { ["x-api-key"] = "secret" },
                ["proto"]
            )
        );
    }

    public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw) =>
        ParseHandler(raw);

    public Func<
        JsonElement,
        IReadOnlyList<RealtimeModelV4ServerEvent>
    >? CreateServerEventParser() => CreateParserHandler?.Invoke();

    public Task<JsonNode?> SerializeClientEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    ) => SerializeHandler(clientEvent);

    public JsonNode? GetHealthCheckResponse(JsonElement raw) => HealthCheckHandler?.Invoke(raw);

    public RealtimeModelV4WebRTCConfig? GetWebRTCConfig() => null;
}

/// <summary>Maps to <c>createModel({ getServerWebSocketConfig: undefined })</c>.</summary>
internal sealed class ClientOnlyRealtimeModel(TestRealtimeModel inner)
    : IClientRealtimeModel,
        ICapableRealtimeModel
{
    public RealtimeModelV4Capabilities? Capabilities => inner.Capabilities;

    public string Provider => inner.Provider;

    public string ModelId => inner.ModelId;

    public Uri BuildUri() => inner.BuildUri();

    public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken) =>
        inner.ConnectAsync(cancellationToken);

    public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw) =>
        inner.ParseServerEvent(raw);

    public Func<
        JsonElement,
        IReadOnlyList<RealtimeModelV4ServerEvent>
    >? CreateServerEventParser() => inner.CreateServerEventParser();

    public Task<JsonNode?> SerializeClientEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    ) => inner.SerializeClientEventAsync(clientEvent, intent);

    public JsonNode? GetHealthCheckResponse(JsonElement raw) => inner.GetHealthCheckResponse(raw);

    public RealtimeModelV4WebRTCConfig? GetWebRTCConfig() => inner.GetWebRTCConfig();
}

internal static class ConnectRealtimeFixtures
{
    public static RealtimeModelV4Capabilities Capabilities(
        string conversation = "turn-based",
        string? startup = null,
        string? finalization = null,
        IReadOnlyList<string>? connections = null
    ) =>
        new()
        {
            Conversation = conversation,
            Transports = ["websocket"],
            Connections = connections,
            Startup = startup,
            Finalization = finalization,
        };

    public static ConnectRealtimeOptions Options(
        IRealtimeModel model,
        Sockets sockets,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        bool sendStartupEvent = true,
        RealtimeModelV4SessionIntent? intent = null,
        CancellationToken abortSignal = default
    ) =>
        new(model)
        {
            SessionConfig = sessionConfig,
            SendStartupEvent = sendStartupEvent,
            Intent = intent,
            WebSocket = sockets.Factory,
            AbortSignal = abortSignal,
        };

    /// <summary>Maps to <c>open</c>: connects, opens the socket and resolves the connection.</summary>
    public static async Task<(RealtimeConnection Connection, MockWebSocket Socket)> OpenAsync(
        TestRealtimeModel? model = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        bool sendStartupEvent = true,
        RealtimeModelV4SessionIntent? intent = null,
        CancellationToken abortSignal = default
    )
    {
        var sockets = new Sockets();
        var connecting = Connect.ConnectAsync(
            Options(
                model ?? new TestRealtimeModel(),
                sockets,
                sessionConfig,
                sendStartupEvent,
                intent,
                abortSignal
            )
        );
        await Wait.UntilAsync(() => sockets.Count > 0);
        var socket = sockets.Last;
        socket.Open();
        return (await connecting, socket);
    }

    /// <summary>Maps to <c>collect</c>.</summary>
    public static async Task<List<RealtimeModelV4ServerEvent>> CollectAsync(
        IAsyncEnumerable<RealtimeModelV4ServerEvent> events
    )
    {
        var result = new List<RealtimeModelV4ServerEvent>();
        await foreach (var serverEvent in events)
        {
            result.Add(serverEvent);
        }

        return result;
    }

    public static JsonNode Json(string text) => JsonNode.Parse(text)!;

    public static string RawText(RealtimeModelV4ServerEvent serverEvent) =>
        serverEvent.Raw!.Value.GetRawText();

    public static RealtimeEventQueue.Enumerator Iterator(RealtimeConnection connection) =>
        (RealtimeEventQueue.Enumerator)connection.Events.GetAsyncEnumerator();
}
