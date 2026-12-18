// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// Settings of <see cref="MetaRealtimeModel"/>. Maps to <c>MetaRealtimeModelConfig</c>. <see cref="ApiKey"/> and
/// <see cref="Headers"/> map the upstream <c>Resolvable</c>: a value, a promise or a callback all fit a function
/// that returns a task.
/// </summary>
public sealed class MetaRealtimeModelConfig
{
    /// <summary>Creates a config.</summary>
    public MetaRealtimeModelConfig(
        string provider,
        string baseUrl,
        Func<CancellationToken, Task<string>> apiKey,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers
    )
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        ApiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        Headers = headers ?? throw new ArgumentNullException(nameof(headers));
    }

    /// <summary>Provider id, for example <c>meta.realtime</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the API key, which travels in the session handshake.</summary>
    public Func<CancellationToken, Task<string>> ApiKey { get; }

    /// <summary>Resolves the request headers. They never include the key.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>
    /// .NET-only. The runtime probe that <c>isBrowserRuntime</c> reads. Upstream stubs the <c>window</c> global in its
    /// test; a .NET host has no such global.
    /// </summary>
    public ProviderValues.RuntimeProbe? RuntimeProbe { get; set; }
}

/// <summary>
/// Muse Realtime Voice over a server-owned WebSocket. The API key travels in the session handshake, so connect from a
/// trusted server and relay to clients. Maps to <c>MetaRealtimeModel</c>.
/// </summary>
public sealed class MetaRealtimeModel
    : IServerWebSocketRealtimeModel,
        IClientRealtimeModel,
        ICapableRealtimeModel
{
    private readonly MetaRealtimeModelConfig _config;

    /// <summary>Creates a realtime model.</summary>
    public MetaRealtimeModel(string modelId, MetaRealtimeModelConfig config)
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    /// <summary>The realtime model specification version. Maps to <c>specificationVersion</c>.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => _config.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>The conversation mode and the connection kinds this model supports. Maps to <c>capabilities</c>.</summary>
    public RealtimeModelV4Capabilities Capabilities { get; } =
        new()
        {
            Conversation = "turn-based",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Startup = "session-update",
            Finalization = "transport-close",
        };

    RealtimeModelV4Capabilities? ICapableRealtimeModel.Capabilities => Capabilities;

    /// <inheritdoc />
    public Uri BuildUri() =>
        throw new AiSdkException(
            "Meta realtime connects through GetServerWebSocketConfigAsync from a server."
        );

    /// <inheritdoc />
    public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken) =>
        throw new AiSdkException(
            "Meta realtime connects through GetServerWebSocketConfigAsync from a server."
        );

    /// <summary>Returns the voice endpoint and the custom and user-agent headers, never the key. Maps to <c>getServerWebSocketConfig</c>.</summary>
    public async Task<RealtimeModelV4ServerConnection> GetServerWebSocketConfigAsync(
        RealtimeModelV4SessionIntent? intent,
        CancellationToken cancellationToken
    )
    {
        AssertConversationIntent(intent);
        var baseUri = new Uri(_config.BaseUrl);
        var url =
            (baseUri.Scheme == "http" ? "ws:" : "wss:")
            + "//"
            + baseUri.Authority
            + baseUri.AbsolutePath.TrimEnd('/')
            + "/voice/realtime";
        var resolved = await _config.Headers(cancellationToken).ConfigureAwait(false);
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in resolved)
        {
            if (pair.Value != null)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return new RealtimeModelV4ServerConnection(url, headers);
    }

    /// <summary>Maps one Meta server event. Maps to <c>parseServerEvent</c>.</summary>
    public RealtimeModelV4ServerEvent ParseServerEvent(JsonElement raw) =>
        MetaRealtimeEventMapper.ParseMetaRealtimeServerEvent(raw);

    IReadOnlyList<RealtimeModelV4ServerEvent> IClientRealtimeModel.ParseServerEvent(
        JsonElement raw
    ) => [ParseServerEvent(raw)];

    /// <inheritdoc />
    public Func<
        JsonElement,
        IReadOnlyList<RealtimeModelV4ServerEvent>
    >? CreateServerEventParser() => null;

    /// <summary>
    /// <c>session-update</c> becomes the session handshake, which carries the API key: send it only as the first
    /// event, and only from the server. Maps to <c>serializeClientEvent</c>.
    /// </summary>
    public async Task<JsonNode?> SerializeClientEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    )
    {
        AssertConversationIntent(intent);
        if (clientEvent.Type != "session-update")
        {
            return MetaRealtimeEventMapper.SerializeMetaRealtimeClientEvent(clientEvent);
        }

        if (ProviderValues.IsBrowserRuntime(_config.RuntimeProbe))
        {
            throw new AiSdkException(
                "Meta realtime sessions must start on a server: the session handshake carries your Meta API key, which must never reach the browser. Open the connection with GetServerWebSocketConfigAsync() on your server and relay audio to the browser."
            );
        }

        var apiKey = await _config.ApiKey(CancellationToken.None).ConfigureAwait(false);
        return new JsonObject
        {
            ["model"] = ModelId,
            ["authorization"] = new JsonObject { ["access_token"] = apiKey },
            ["session"] = MetaRealtimeSessionConfig.Build(
                clientEvent.Config ?? new RealtimeModelV4SessionConfig()
            ),
        };
    }

    /// <summary>The model has no health check, so no response is sent. Maps to the absent <c>getHealthCheckResponse</c>.</summary>
    public JsonNode? GetHealthCheckResponse(JsonElement raw) => null;

    /// <summary>The model has no WebRTC event channel. Maps to the absent <c>getWebRTCConfig</c>.</summary>
    public RealtimeModelV4WebRTCConfig? GetWebRTCConfig() => null;

    /// <summary>Builds the <c>session</c> object of the handshake. Maps to <c>buildSessionConfig</c>.</summary>
    public JsonObject BuildSessionConfig(
        RealtimeModelV4SessionConfig config,
        RealtimeModelV4SessionIntent? intent = null
    )
    {
        AssertConversationIntent(intent);
        return MetaRealtimeSessionConfig.Build(config);
    }

    private static void AssertConversationIntent(RealtimeModelV4SessionIntent? intent)
    {
        if (intent != null && intent != RealtimeModelV4SessionIntent.Conversation)
        {
            throw new AiSdkException(
                $"Meta realtime does not support the '{intent.Value.ToString().ToLowerInvariant()}' session intent."
            );
        }
    }
}
