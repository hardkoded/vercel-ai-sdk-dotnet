// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>
/// Settings of <see cref="GoogleInteractionsRealtimeModel"/>. Maps to <c>GoogleInteractionsRealtimeModelConfig</c>,
/// which is <c>GoogleRealtimeModelConfig</c> plus <c>conversation</c>.
/// </summary>
public sealed class GoogleInteractionsRealtimeModelConfig
{
    /// <summary>Creates a config.</summary>
    public GoogleInteractionsRealtimeModelConfig(
        string provider,
        string baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers
    )
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        Headers = headers ?? throw new ArgumentNullException(nameof(headers));
    }

    /// <summary>Provider id, for example <c>google.realtime</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the request headers, including the credential.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>Conversation semantics. Defaults to <see cref="GoogleInteractionsRealtimeConversation.TurnBased"/>.</summary>
    public GoogleInteractionsRealtimeConversation? Conversation { get; set; }
}

/// <summary>
/// Realtime model for the Gemini Live Interactions API (<c>/interactions/live</c>). Server-side WebSocket
/// connections only. Holds per-connection serializer state (the first <c>session-update</c> creates the interaction,
/// and <c>session-close</c> completes it), so use one instance per connection. Maps to
/// <c>GoogleInteractionsRealtimeModel</c>.
/// </summary>
public sealed class GoogleInteractionsRealtimeModel
    : IServerWebSocketRealtimeModel,
        IClientRealtimeModel,
        ICapableRealtimeModel
{
    private readonly GoogleInteractionsRealtimeModelConfig _config;
    private readonly GoogleInteractionsRealtimeConversation _conversation;
    private readonly GoogleInteractionsRealtimeSerializer _serializer;
    private readonly GoogleInteractionsRealtimeParser _parser;
    private readonly ConcurrentDictionary<string, string> _callNames = new(StringComparer.Ordinal);

    /// <summary>Creates a realtime model.</summary>
    public GoogleInteractionsRealtimeModel(
        string modelId,
        GoogleInteractionsRealtimeModelConfig config
    )
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _conversation = config.Conversation ?? GoogleInteractionsRealtimeConversation.TurnBased;
        if (
            _conversation != GoogleInteractionsRealtimeConversation.TurnBased
            && _conversation != GoogleInteractionsRealtimeConversation.Continuous
        )
        {
            throw new InvalidArgumentException(
                "conversation",
                _conversation,
                "Google realtime conversation must be \"continuous\" or \"turn-based\"."
            );
        }

        Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation =
                _conversation == GoogleInteractionsRealtimeConversation.Continuous
                    ? "continuous"
                    : "turn-based",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Startup = "session-update",
            Finalization = "session-close",
        };
        _serializer = new GoogleInteractionsRealtimeSerializer(modelId, _conversation, _callNames);
        _parser = new GoogleInteractionsRealtimeParser(_conversation, _callNames);
    }

    /// <summary>Creates a realtime model that takes its base URL and headers from <paramref name="provider"/>.</summary>
    public GoogleInteractionsRealtimeModel(
        GoogleProvider provider,
        string modelId,
        GoogleInteractionsRealtimeConversation? conversation = null
    )
        : this(
            modelId,
            new GoogleInteractionsRealtimeModelConfig(
                (provider ?? throw new ArgumentNullException(nameof(provider))).ModelProvider
                    + ".realtime",
                provider.Options.BaseUrl,
                async cancellationToken =>
                    await provider.HeadersAsync(cancellationToken).ConfigureAwait(false)
            )
            {
                Conversation = conversation,
            }
        ) { }

    /// <inheritdoc />
    public string Provider => _config.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>
    /// Conversation mode and the supported transport, connection, startup and finalization. Maps to <c>capabilities</c>.
    /// </summary>
    public RealtimeModelV4Capabilities Capabilities { get; }

    RealtimeModelV4Capabilities? ICapableRealtimeModel.Capabilities => Capabilities;

    /// <inheritdoc />
    public Uri BuildUri()
    {
        return new Uri(GetInteractionsWebSocketUrl(_config.BaseUrl));
    }

    /// <summary>
    /// Always throws <see cref="AiSdkException"/>: this model does not open a session. Use
    /// <see cref="GetServerWebSocketConfigAsync"/> and the server-owned event mapping instead.
    /// </summary>
    public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken)
    {
        throw new AiSdkException(
            "Gemini Live Interactions WebSocket sessions are not opened by this port. Use GetServerWebSocketConfigAsync and map events with this model instead."
        );
    }

    /// <inheritdoc />
    public async Task<RealtimeModelV4ServerConnection> GetServerWebSocketConfigAsync(
        RealtimeModelV4SessionIntent? intent,
        CancellationToken cancellationToken
    )
    {
        AssertConversationIntent(intent);
        var headers = await _config.Headers(cancellationToken).ConfigureAwait(false);
        var defined = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in headers)
        {
            if (pair.Value != null)
            {
                defined[pair.Key] = pair.Value;
            }
        }

        return new RealtimeModelV4ServerConnection(
            GetInteractionsWebSocketUrl(_config.BaseUrl),
            defined
        );
    }

    /// <summary>Maps one server message with this model's shared parser. Maps to <c>parseServerEvent</c>.</summary>
    public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw)
    {
        return _parser.Parse(raw);
    }

    /// <summary>
    /// Creates a parser with its own turn and usage state, sharing this model's call names. Maps to
    /// <c>createServerEventParser</c>.
    /// </summary>
    public Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>> CreateServerEventParser()
    {
        var parser = new GoogleInteractionsRealtimeParser(_conversation, _callNames);
        return raw => parser.Parse(raw);
    }

    /// <summary>Serializes a client event with this model's serializer. Maps to <c>serializeClientEvent</c>.</summary>
    public JsonObject? SerializeClientEvent(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    )
    {
        AssertConversationIntent(intent);
        return _serializer.Serialize(clientEvent);
    }

    /// <inheritdoc />
    public Task<JsonNode?> SerializeClientEventAsync(
        RealtimeModelV4ClientEvent clientEvent,
        RealtimeModelV4SessionIntent? intent = null
    )
    {
        return Task.FromResult<JsonNode?>(SerializeClientEvent(clientEvent, intent));
    }

    /// <summary>The model has no health check, so no response is sent. Maps to the absent <c>getHealthCheckResponse</c>.</summary>
    public JsonNode? GetHealthCheckResponse(JsonElement raw)
    {
        return null;
    }

    /// <summary>The model has no WebRTC event channel. Maps to the absent <c>getWebRTCConfig</c>.</summary>
    public RealtimeModelV4WebRTCConfig? GetWebRTCConfig()
    {
        return null;
    }

    /// <summary>Builds the <c>interaction.create</c> payload for a normalized session config. Maps to <c>buildSessionConfig</c>.</summary>
    public JsonObject BuildSessionConfig(
        RealtimeModelV4SessionConfig config,
        RealtimeModelV4SessionIntent? intent = null
    )
    {
        AssertConversationIntent(intent);
        return GoogleInteractionsRealtimeEventMapper.BuildGoogleInteractionsRealtimeCreate(
            config,
            ModelId,
            _conversation
        );
    }

    private static string GetInteractionsWebSocketUrl(string baseUrl)
    {
        var url = new UriBuilder(new Uri(baseUrl, UriKind.Absolute));
        url.Scheme = url.Scheme == "http" ? "ws" : "wss";
        url.Path = url.Path.TrimEnd('/') + "/interactions/live";
        return url.Uri.ToString();
    }

    private static void AssertConversationIntent(RealtimeModelV4SessionIntent? intent)
    {
        if (intent != null && intent != RealtimeModelV4SessionIntent.Conversation)
        {
            throw new AiSdkException(
                "Gemini Live Interactions API does not support the '"
                    + intent.Value.ToString().ToLowerInvariant()
                    + "' session intent."
            );
        }
    }
}
