// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>Sends one JSON-RPC call and returns the result object.</summary>
public interface IMcpTransport
{
    /// <summary>Calls <paramref name="method"/> and returns the JSON-RPC result.</summary>
    Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    );
}

/// <summary>
/// A transport the client starts and closes. <see cref="McpClient"/> calls <see cref="StartAsync"/> when it initializes and
/// <see cref="CloseAsync"/> when it closes or when initialization fails. Maps to the <c>start</c> and <c>close</c> members of upstream's
/// <c>MCPTransport</c>. It is a separate interface because <see cref="IMcpTransport"/> cannot gain members on netstandard2.0.
/// </summary>
public interface IMcpLifecycleTransport : IMcpTransport
{
    /// <summary>Starts the transport. Maps to <c>start()</c>.</summary>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>Closes the transport. Maps to <c>close()</c>.</summary>
    Task CloseAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// A transport that delivers the messages the server sends and accepts the client's replies, so the client can answer server requests such
/// as <c>ping</c> and <c>elicitation/create</c>. Maps to the <c>onmessage</c>, <c>onerror</c> and <c>send</c> members of upstream's
/// <c>MCPTransport</c>. It is a separate interface because <see cref="IMcpTransport"/> cannot gain members on netstandard2.0.
/// </summary>
public interface IMcpServerRequestTransport : IMcpTransport
{
    /// <summary>Called with each JSON-RPC message the server sends. The client sets it. Maps to <c>onmessage</c>.</summary>
    Action<JsonElement>? OnMessage { get; set; }

    /// <summary>Called with transport errors. The client sets it. Maps to <c>onerror</c>.</summary>
    Action<Exception>? OnError { get; set; }

    /// <summary>Sends one JSON-RPC message to the server. Maps to <c>send()</c>.</summary>
    Task SendAsync(JsonElement message, CancellationToken cancellationToken = default);
}

/// <summary>
/// A transport that mirrors <c>x-mcp-header</c> tool parameters into request headers on <c>tools/call</c>, for the
/// modern protocol. Maps to the <c>supportsMcpToolParameterHeaders</c> member of upstream's <c>MCPTransport</c>. It is a
/// separate interface because <see cref="IMcpTransport"/> cannot gain members on netstandard2.0.
/// </summary>
public interface IMcpToolParameterHeadersTransport : IMcpTransport
{
    /// <summary>True when the transport mirrors tool parameter headers into requests.</summary>
    bool SupportsMcpToolParameterHeaders { get; }

    /// <summary>Calls <paramref name="method"/>, sending <paramref name="headers"/> on the request when set.</summary>
    Task<JsonElement> CallWithHeadersAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        CancellationToken cancellationToken
    );
}

/// <summary>Options that bound or cancel one MCP request. Maps to <c>RequestOptions</c>.</summary>
public sealed class McpRequestOptions
{
    /// <summary>Cancels the request. Maps to <c>signal</c>.</summary>
    public CancellationToken CancellationToken { get; set; }

    /// <summary>Milliseconds the request may take before it fails with an <see cref="MCPClientError"/>. Maps to <c>timeout</c>.</summary>
    public int? Timeout { get; set; }

    /// <summary>Upper bound in milliseconds for the whole request. The smaller of it and <see cref="Timeout"/> applies. Maps to <c>maxTotalTimeout</c>.</summary>
    public int? MaxTotalTimeout { get; set; }

    /// <summary>
    /// Called with each <c>notifications/progress</c> notification the server sends for this request. Setting it attaches a unique
    /// <c>_meta.progressToken</c> to the request. Maps to <c>onProgress</c>.
    /// </summary>
    public Action<ProgressNotificationParams>? OnProgress { get; set; }

    /// <summary>
    /// True restarts the <see cref="Timeout"/> timer on each progress update for this request. <see cref="MaxTotalTimeout"/> still bounds
    /// the whole request. Needs <see cref="OnProgress"/>. Maps to <c>resetTimeoutOnProgress</c>.
    /// </summary>
    public bool ResetTimeoutOnProgress { get; set; }
}

/// <summary>A token that ties <c>notifications/progress</c> notifications to a request. A string or an integer. Maps to <c>ProgressToken</c>.</summary>
public sealed class ProgressToken : IEquatable<ProgressToken>
{
    /// <summary>Creates a string token.</summary>
    public ProgressToken(string value) =>
        StringValue = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Creates an integer token.</summary>
    public ProgressToken(long value) => NumberValue = value;

    /// <summary>The value of a string token, otherwise null.</summary>
    public string? StringValue { get; }

    /// <summary>The value of an integer token, otherwise null.</summary>
    public long? NumberValue { get; }

    /// <inheritdoc />
    public bool Equals(ProgressToken? other) =>
        other is not null && StringValue == other.StringValue && NumberValue == other.NumberValue;

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as ProgressToken);

    /// <inheritdoc />
    public override int GetHashCode() =>
        StringValue is { } text ? text.GetHashCode() : NumberValue.GetHashCode();

    /// <inheritdoc />
    public override string ToString() =>
        StringValue ?? NumberValue!.Value.ToString(CultureInfo.InvariantCulture);

    internal JsonNode ToJsonNode() =>
        StringValue is { } text ? JsonValue.Create(text)! : JsonValue.Create(NumberValue!.Value);
}

/// <summary>The <c>params</c> of a <c>notifications/progress</c> notification. Maps to <c>ProgressNotificationParams</c>.</summary>
public sealed class ProgressNotificationParams
{
    /// <summary>Creates the parameters from their properties.</summary>
    public ProgressNotificationParams(
        ProgressToken progressToken,
        double progress,
        double? total = null,
        string? message = null,
        JsonElement? meta = null
    )
    {
        ProgressToken = progressToken ?? throw new ArgumentNullException(nameof(progressToken));
        Progress = progress;
        Total = total;
        Message = message;
        Meta = meta;
    }

    /// <summary>The token of the request the notification belongs to.</summary>
    public ProgressToken ProgressToken { get; }

    /// <summary>The progress so far.</summary>
    public double Progress { get; }

    /// <summary>The total, when known.</summary>
    public double? Total { get; }

    /// <summary>A human-readable status, when the server sent one.</summary>
    public string? Message { get; }

    /// <summary>The <c>_meta</c> object, when the server sent one.</summary>
    public JsonElement? Meta { get; }

    /// <summary>Reads the parameters. Returns false unless the token and a numeric progress are present and any <c>total</c> is numeric, <c>message</c> a string and <c>_meta</c> an object.</summary>
    internal static bool TryParse(JsonElement element, out ProgressNotificationParams? parameters)
    {
        parameters = null;
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty("progressToken", out var tokenElement)
            || !element.TryGetProperty("progress", out var progressElement)
            || progressElement.ValueKind != JsonValueKind.Number
        )
        {
            return false;
        }

        ProgressToken token;
        if (tokenElement.ValueKind == JsonValueKind.String)
        {
            token = new ProgressToken(tokenElement.GetStringValue()!);
        }
        else if (
            tokenElement.ValueKind == JsonValueKind.Number
            && tokenElement.TryGetInt64(out var id)
        )
        {
            token = new ProgressToken(id);
        }
        else
        {
            return false;
        }

        double? total = null;
        if (element.TryGetProperty("total", out var totalElement))
        {
            if (totalElement.ValueKind != JsonValueKind.Number)
            {
                return false;
            }

            total = totalElement.GetDouble();
        }

        string? message = null;
        if (element.TryGetProperty("message", out var messageElement))
        {
            if (messageElement.ValueKind != JsonValueKind.String)
            {
                return false;
            }

            message = messageElement.GetStringValue();
        }

        JsonElement? meta = null;
        if (element.TryGetProperty("_meta", out var metaElement))
        {
            if (metaElement.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            meta = metaElement.Clone();
        }

        parameters = new ProgressNotificationParams(
            token,
            progressElement.GetDouble(),
            total,
            message,
            meta
        );
        return true;
    }
}

/// <summary>A <c>notifications/progress</c> notification. Maps to <c>ProgressNotification</c>.</summary>
public sealed class ProgressNotification
{
    /// <summary>Creates a notification.</summary>
    public ProgressNotification(ProgressNotificationParams parameters) =>
        Params = parameters ?? throw new ArgumentNullException(nameof(parameters));

    /// <summary>The method, always <c>notifications/progress</c>.</summary>
    public string Method => "notifications/progress";

    /// <summary>The notification parameters.</summary>
    public ProgressNotificationParams Params { get; }
}

/// <summary>
/// A transport that can probe the server with <c>server/discover</c> before legacy initialization.
/// Maps to the <c>supportsProtocolVersionDiscovery</c> and <c>waitsForProtocolVersionDiscovery</c> members of upstream's
/// <c>MCPTransport</c>. It is a separate interface because <see cref="IMcpTransport"/> cannot gain members on netstandard2.0.
/// </summary>
public interface IMcpProtocolVersionDiscoveryTransport : IMcpTransport
{
    /// <summary>True when the client may probe with <c>server/discover</c>.</summary>
    bool SupportsProtocolVersionDiscovery { get; }

    /// <summary>True when the client waits for the discovery response, with no timeout and no fallback after a network error.</summary>
    bool WaitsForProtocolVersionDiscovery { get; }

    /// <summary>
    /// The protocol version the transport announces, for example in the <c>mcp-protocol-version</c> header.
    /// Maps to <c>MCPTransport.protocolVersion</c>. It is get-only so a transport can keep it in its own state.
    /// </summary>
    string? ProtocolVersion { get; }

    /// <summary>
    /// Sets the protocol version negotiated during discovery or initialization.
    /// The client calls it instead of writing <see cref="ProtocolVersion"/>. Maps to <c>MCPTransport.setProtocolVersion</c>.
    /// </summary>
    void SetProtocolVersion(string version);
}

/// <summary>
/// A transport that can send a JSON-RPC notification, which has no id and gets no response.
/// The client sends <c>notifications/initialized</c> through it after <c>initialize</c>. It is a separate interface because
/// <see cref="IMcpTransport"/> cannot gain members on netstandard2.0.
/// </summary>
public interface IMcpNotificationTransport : IMcpTransport
{
    /// <summary>Sends the notification <paramref name="method"/>.</summary>
    Task NotifyAsync(string method, JsonElement parameters, CancellationToken cancellationToken);
}

/// <summary>
/// A transport that tells the client how an aborted or timed-out request is cancelled on the wire. Maps to the
/// <c>sendsCancellationNotification</c> and <c>dropsAbortedResponses</c> members of upstream's <c>MCPTransport</c>. It is a separate
/// interface because <see cref="IMcpTransport"/> cannot gain members on netstandard2.0. Transports that own the request id report
/// it through <c>onRequestId</c>, since the client needs it for <c>notifications/cancelled</c>.
/// </summary>
public interface IMcpCancellationTransport : IMcpNotificationTransport
{
    /// <summary>
    /// True when the client sends a best-effort <c>notifications/cancelled</c> notification when an in-flight request is aborted or
    /// times out. Maps to <c>sendsCancellationNotification</c>.
    /// </summary>
    bool SendsCancellationNotification { get; }

    /// <summary>
    /// True when the transport guarantees that an aborted request delivers no late response. Maps to <c>dropsAbortedResponses</c>.
    /// </summary>
    bool DropsAbortedResponses { get; }

    /// <summary>
    /// Calls <paramref name="method"/> like <c>IMcpTransport.CallAsync</c> and reports the JSON-RPC id of the request
    /// through <c>onRequestId</c> before it is sent.
    /// </summary>
    Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        Action<int> onRequestId,
        CancellationToken cancellationToken
    );
}

/// <summary>
/// A transport that sends a request under a JSON-RPC id the client picked, so the client can use the id as the
/// <c>_meta.progressToken</c> of the request. Maps to upstream's client, which owns the request ids and sets
/// <c>progressToken: messageId</c>. It is a separate interface because <see cref="IMcpTransport"/> cannot gain members on
/// netstandard2.0. A transport that does not implement it keeps its own ids, and the client falls back to its own progress tokens.
/// </summary>
public interface IMcpRequestIdTransport : IMcpCancellationTransport
{
    /// <summary>Reserves the id of the next request. The client passes it back to <see cref="CallAsync(string, JsonElement, IReadOnlyDictionary{string, string}?, int, CancellationToken)"/>.</summary>
    int ReserveRequestId();

    /// <summary>
    /// Calls <paramref name="method"/> under <paramref name="requestId"/>, which <see cref="ReserveRequestId"/> returned.
    /// <paramref name="headers"/> are sent on the request when the transport mirrors tool parameter headers, and ignored otherwise.
    /// </summary>
    Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        int requestId,
        CancellationToken cancellationToken
    );
}

/// <summary>
/// The <c>params</c> of a JSON-RPC notification. Maps to upstream's <c>NotificationParams</c>: an extensible object with an optional
/// object-valued <c>_meta</c>.
/// </summary>
public sealed class JsonRpcNotificationParams
{
    /// <summary>Creates the parameters from their properties.</summary>
    public JsonRpcNotificationParams(IReadOnlyDictionary<string, JsonElement> fields)
    {
        Fields = fields ?? throw new ArgumentNullException(nameof(fields));
        Meta =
            fields.TryGetValue("_meta", out var meta) && meta.ValueKind == JsonValueKind.Object
                ? meta
                : null;
    }

    /// <summary>The <c>_meta</c> object, when the server sent one. Maps to <c>_meta</c>.</summary>
    public JsonElement? Meta { get; }

    /// <summary>Every property of the parameters, <c>_meta</c> and extension fields included.</summary>
    public IReadOnlyDictionary<string, JsonElement> Fields { get; }
}

/// <summary>A JSON-RPC notification the server sent. Maps to upstream's <c>JSONRPCNotification</c>.</summary>
public sealed class JsonRpcNotification
{
    /// <summary>Creates a notification.</summary>
    public JsonRpcNotification(string method, JsonRpcNotificationParams? parameters = null)
    {
        Method = method;
        Params = parameters;
    }

    /// <summary>The notification method, for example <c>notifications/message</c>.</summary>
    public string Method { get; }

    /// <summary>The notification parameters, when the server sent them.</summary>
    public JsonRpcNotificationParams? Params { get; }
}

/// <summary>Options of <see cref="McpClient.ConnectAsync(IMcpTransport, McpClientOptions, CancellationToken)"/>. Maps to <c>MCPClientConfig</c>.</summary>
public sealed class McpClientOptions
{
    /// <summary>
    /// Whether transports that support stateless protocol discovery probe with <c>server/discover</c> before falling back
    /// to legacy initialization. Disable it for legacy servers that require <c>initialize</c> to be the first request. Default true.
    /// </summary>
    public bool ProtocolVersionDiscovery { get; set; } = true;

    /// <summary>
    /// Explicit schemas per tool name. Only the listed tools are returned, as typed tools. Null discovers every tool.
    /// Maps to the <c>schemas</c> option of <c>client.tools()</c>.
    /// </summary>
    public IReadOnlyDictionary<string, McpToolSchema>? Schemas { get; set; }

    /// <summary>
    /// Maximum number of retries for transient MCP tool call failures. Set to 0 to disable retries.
    /// Retries only apply to <c>tools/call</c> requests. JSON-RPC application errors, such as invalid params, are not retried.
    /// A result with <c>isError</c> is a successful call and is not retried. A failed call may already have run on the server, so transient
    /// failures are retried only for tools annotated with <c>ReadOnlyHint</c> or <c>IdempotentHint</c>. All other calls, including direct
    /// <c>CallToolAsync</c> calls, are retried only when the connection was refused. Maps to <c>maxRetries</c>. Default 0.
    /// </summary>
    public int? MaxRetries { get; set; }

    /// <summary>
    /// Experimental events: choose a private durable store or a managed adapter, not both.
    /// Maps to <c>experimental_events</c>.
    /// </summary>
    public McpEventsConfig? Events { get; set; }

    /// <summary>Name of the client, sent in <c>clientInfo</c> and in the metadata of its tools. Maps to <c>clientName</c>. Default <c>ai-sdk-mcp-client</c>.</summary>
    public string? ClientName { get; set; }

    /// <summary>Deprecated name of the client. Use <see cref="ClientName"/>, which wins when both are set. Maps to the deprecated <c>name</c>.</summary>
    [Obsolete("Use ClientName instead.")]
    public string? Name { get; set; }

    /// <summary>Version of the client, sent in <c>clientInfo</c>. Maps to <c>version</c>. Default <c>1.0.0</c>.</summary>
    public string? Version { get; set; }

    /// <summary>Client capabilities to advertise during initialization, such as <see cref="McpApps.ClientCapabilities"/>. Maps to <c>capabilities</c>.</summary>
    public McpClientCapabilities? Capabilities { get; set; }

    /// <summary>
    /// Options that bound or cancel transport startup and the <c>initialize</c> request. When they time out, initialization throws an
    /// <see cref="MCPClientError"/> and the client closes the transport. Maps to <c>initializationOptions</c>.
    /// </summary>
    public McpRequestOptions? InitializationOptions { get; set; }

    /// <summary>Called with errors the client cannot return to a caller, such as a failing elicitation handler. Maps to <c>onUncaughtError</c>.</summary>
    public Action<Exception>? OnUncaughtError { get; set; }

    /// <summary>
    /// A previously stored initialize result. When set, the client starts the transport and resumes from it without sending
    /// <c>initialize</c> or <c>server/discover</c>. Maps to <c>initialInitializeResult</c>.
    /// </summary>
    public McpInitializeResult? InitialInitializeResult { get; set; }
}

/// <summary>The schemas of one MCP tool. Maps to an entry of the <c>schemas</c> option of <c>client.tools()</c>.</summary>
public sealed class McpToolSchema
{
    /// <summary>Creates the schemas with the JSON Schema of the tool input.</summary>
    public McpToolSchema(string inputSchema)
    {
        InputSchema = inputSchema ?? throw new ArgumentNullException(nameof(inputSchema));
    }

    /// <summary>JSON Schema of the tool input.</summary>
    public string InputSchema { get; }

    /// <summary>
    /// JSON Schema of the tool output. When set, the tool returns the <c>structuredContent</c> of the result, or the JSON
    /// in its first text content, validated against it. Without it the tool returns the call-tool result.
    /// </summary>
    public string? OutputSchema { get; set; }
}

/// <summary>
/// The name, version and optional title of an MCP client or server. Maps to upstream's <c>Configuration</c>.
/// </summary>
public sealed class McpConfiguration
{
    /// <summary>Creates a configuration.</summary>
    public McpConfiguration(string name, string version, string? title = null)
    {
        Name = name;
        Version = version;
        Title = title;
    }

    /// <summary>The name.</summary>
    public string Name { get; }

    /// <summary>The version.</summary>
    public string Version { get; }

    /// <summary>The human-readable title, if the server sent one.</summary>
    public string? Title { get; }
}

/// <summary>The result of the <c>initialize</c> request, or its <c>server/discover</c> equivalent. Maps to upstream's <c>InitializeResult</c>.</summary>
public sealed class McpInitializeResult
{
    /// <summary>Creates a result.</summary>
    public McpInitializeResult(
        string protocolVersion,
        JsonElement capabilities,
        McpConfiguration serverInfo,
        string? instructions = null
    )
    {
        ProtocolVersion = protocolVersion;
        Capabilities = capabilities;
        ServerInfo = serverInfo;
        Instructions = instructions;
    }

    /// <summary>The negotiated protocol version.</summary>
    public string ProtocolVersion { get; }

    /// <summary>The server capabilities.</summary>
    public JsonElement Capabilities { get; }

    /// <summary>The server name and version.</summary>
    public McpConfiguration ServerInfo { get; }

    /// <summary>The server instructions, if any.</summary>
    public string? Instructions { get; }
}

/// <summary>An MCP client. It connects to a server, keeps what the server announced, and adapts MCP tools to <see cref="Tool"/>.</summary>
public sealed partial class McpClient
{
    /// <summary>Latest MCP protocol version. Maps to <c>LATEST_PROTOCOL_VERSION</c>.</summary>
    public const string LatestProtocolVersion = "2026-07-28";

    /// <summary>Latest legacy MCP protocol version. Maps to <c>LATEST_LEGACY_PROTOCOL_VERSION</c>.</summary>
    public const string LatestLegacyProtocolVersion = "2025-11-25";

    private const int DefaultMaxToolCallRetries = 0;
    private const int MaxInputRequiredRounds = 10;

    // Upper bound for the tool-list pages that ListToolsAsync fetches automatically. Maps to MAX_AUTOMATIC_TOOL_PAGES.
    private const int MaxAutomaticToolPages = 100;
    private const int InputRequiredRetryDelay = 250;
    private const int DefaultProtocolDiscoveryTimeoutMilliseconds = 1000;
    private const string DefaultClientName = "ai-sdk-mcp-client";
    private const string DefaultClientVersion = "1.0.0";

    private static readonly string[] SupportedProtocolVersions =
    [
        LatestProtocolVersion,
        LatestLegacyProtocolVersion,
        "2025-06-18",
        "2025-03-26",
        "2024-11-05",
    ];

    private readonly IMcpTransport _transport;
    private readonly McpClientOptions _options;
    private readonly CancellationTokenSource _closeSource = new();
    private readonly int _maxRetries;
    private readonly ConcurrentDictionary<
        string,
        IReadOnlyList<McpToolHeaders.Binding>
    > _toolHeaderBindings = new(StringComparer.Ordinal);
    private bool _isModern;
    private string _protocolVersion = LatestLegacyProtocolVersion;
    private JsonElement _serverCapabilities = JsonDocument.Parse("{}").RootElement.Clone();
    private McpConfiguration _serverInfo = new(string.Empty, string.Empty);
    private McpInitializeResult? _initializeResult;
    private string? _serverInstructions;
    private Func<McpElicitationRequest, Task<McpElicitResult>>? _elicitationRequestHandler;
    private readonly object _notificationGate = new();
    private readonly ConcurrentDictionary<int, SubscriptionEntry> _subscriptions = new();
    private Func<JsonRpcNotification, Task>[] _notificationHandlers = [];
    private readonly ConcurrentDictionary<ProgressToken, ProgressHandler> _progressHandlers = new();
    private long _progressTokenCounter;

    private McpClient(IMcpTransport transport, McpClientOptions options)
    {
        var events = options.Events;
        if (
            events?.Adapter is not null
            && (events.Store is not null || events.ValidateArguments is not null)
        )
        {
            throw new MCPClientError(
                "Configure experimental_events with either an adapter or a store, not both. Managed adapters own argument validation."
            );
        }

        var operations = events?.Adapter?.CreateAdapter(
            new McpEventAdapterContext(
                transport switch
                {
                    HttpMcpTransport http => new McpEventAdapterTransport(
                        "http",
                        http.Endpoint.ToString()
                    ),
                    SseMcpTransport sse => new McpEventAdapterTransport("sse", sse.Url.ToString()),
                    _ => new McpEventAdapterTransport("custom"),
                }
            )
        );
        if (events?.Adapter is not null)
        {
            McpEventsAdapter.ValidateMcpEventOperations(operations);
        }

        _transport = transport;
        _options = options;
        if (transport is IMcpServerRequestTransport serverRequests)
        {
            serverRequests.OnError = OnError;
            serverRequests.OnMessage = message =>
            {
                if (message.TryGetProperty("method", out _))
                {
                    if (message.TryGetProperty("id", out _))
                    {
                        _ = OnRequestMessageAsync(serverRequests, message);
                    }
                    else
                    {
                        OnNotificationMessage(message);
                    }
                }
            };
        }

        _maxRetries = PrepareMaxRetries(options.MaxRetries);
        var directEvents = McpEvents.CreateMcpEvents(
            RequestEventAsync,
            events?.Store,
            events?.ValidateArguments
        );
        Events = directEvents;
        if (operations is not null)
        {
            ManagedEvents = McpEventsAdapter.CreateManagedMcpEvents(
                operations,
                directEvents.ListAsync
            );
        }
    }

    /// <summary>Experimental event discovery and webhook subscription lifecycle. Maps to <c>experimental_events</c>.</summary>
    public IMcpEvents Events { get; }

    /// <summary>
    /// The managed event operations, when <see cref="McpClientOptions.Events"/> configured an adapter; otherwise null.
    /// Maps to <c>experimental_events</c> of a <c>ManagedMCPClient</c>.
    /// </summary>
    public ManagedMcpEvents? ManagedEvents { get; }

    /// <summary>The server name and version from initialization or discovery. Maps to <c>serverInfo</c>.</summary>
    public McpConfiguration ServerInfo => _serverInfo;

    /// <summary>The result of initialization or discovery. Maps to <c>initializeResult</c>.</summary>
    public McpInitializeResult InitializeResult =>
        _initializeResult
        ?? new McpInitializeResult(_protocolVersion, _serverCapabilities, _serverInfo, null);

    /// <summary>The server instructions from initialization or discovery, if any. Maps to <c>instructions</c>.</summary>
    public string? Instructions => _serverInstructions;

    /// <summary>Connects to the server and returns its tools: initializes, then calls <c>tools/list</c>.</summary>
    public static Task<IReadOnlyList<Tool>> ConnectAsync(
        IMcpTransport transport,
        CancellationToken cancellationToken = default
    ) => ConnectAsync(transport, new McpClientOptions(), cancellationToken);

    /// <summary>
    /// Probes with <c>server/discover</c> when <see cref="McpClientOptions.ProtocolVersionDiscovery"/> and the transport allow it,
    /// otherwise calls <c>initialize</c>. Then calls <c>tools/list</c>.
    /// </summary>
    public static async Task<IReadOnlyList<Tool>> ConnectAsync(
        IMcpTransport transport,
        McpClientOptions options,
        CancellationToken cancellationToken = default
    )
    {
        var client = await CreateAsync(transport, options, cancellationToken).ConfigureAwait(false);
        return await client
            .ListToolsAsync(options.Schemas, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a client and initializes it: probes with <c>server/discover</c> when
    /// <see cref="McpClientOptions.ProtocolVersionDiscovery"/> and the transport allow it, otherwise calls
    /// <c>initialize</c> and sends <c>notifications/initialized</c>. Maps to <c>createMCPClient</c>.
    /// </summary>
    public static async Task<McpClient> CreateAsync(
        IMcpTransport transport,
        McpClientOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        if (transport is null)
        {
            throw new ArgumentNullException(nameof(transport));
        }

        var client = new McpClient(transport, options ?? new McpClientOptions());
        await client.InitAsync(cancellationToken).ConfigureAwait(false);
        return client;
    }

    /// <summary>Maps <c>tools/list</c> onto SDK tools without initializing. Execution calls <c>tools/call</c>.</summary>
    public static Task<IReadOnlyList<Tool>> ListToolsAsync(
        IMcpTransport transport,
        CancellationToken cancellationToken = default
    )
    {
        if (transport is null)
        {
            throw new ArgumentNullException(nameof(transport));
        }

        return new McpClient(transport, new McpClientOptions()).ListToolsAsync(cancellationToken);
    }

    /// <summary>Maps <c>tools/list</c> onto SDK tools. Execution calls <c>tools/call</c>.</summary>
    public Task<IReadOnlyList<Tool>> ListToolsAsync(
        CancellationToken cancellationToken = default
    ) => ListToolsAsync(schemas: null, cancellationToken);

    /// <summary>
    /// Maps <c>tools/list</c> onto SDK tools. With <paramref name="schemas"/>, only the listed tools are returned,
    /// typed by their schemas. Maps to <c>client.tools({ schemas })</c>.
    /// </summary>
    public async Task<IReadOnlyList<Tool>> ListToolsAsync(
        IReadOnlyDictionary<string, McpToolSchema>? schemas,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        var definitions = new List<McpTool>();
        var requestedCursors = new HashSet<string>(StringComparer.Ordinal);
        var pageCount = 1;
        var page = await ListToolDefinitionsAsync(null, options, cancellationToken)
            .ConfigureAwait(false);
        definitions.AddRange(page.Tools);

        while (page.NextCursor is { } cursor)
        {
            // A server that hands back a cursor it already received never makes progress.
            if (requestedCursors.Contains(cursor))
            {
                throw new MCPClientError("Repeated MCP tools pagination cursor");
            }

            if (pageCount >= MaxAutomaticToolPages)
            {
                throw new MCPClientError(
                    $"MCP tools pagination exceeded {MaxAutomaticToolPages} pages. "
                        + "Paginate manually with ListToolDefinitionsAsync(cursor) and ToolsFromDefinitions()."
                );
            }

            requestedCursors.Add(cursor);
            pageCount++;
            page = await ListToolDefinitionsAsync(cursor, options, cancellationToken)
                .ConfigureAwait(false);
            definitions.AddRange(page.Tools);
        }

        return ToolsFromDefinitions(new McpListToolsResult(definitions), schemas);
    }

    /// <summary>
    /// Fetches one page of tool definitions, without creating tools. Cache the result, for example with
    /// <see cref="McpListToolsResult.ToJson"/>, and create tools from it later with <see cref="ToolsFromDefinitions"/>.
    /// Maps to <c>listTools()</c>.
    /// </summary>
    public async Task<McpListToolsResult> ListToolDefinitionsAsync(
        string? cursor = null,
        McpRequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        AssertToolsCapability();
        var request = new JsonObject();
        if (cursor is not null)
        {
            request["cursor"] = cursor;
        }

        using var requestParameters = JsonStrings.ParseDocument(request.StringifyJson());
        var listed = await RequestAsync(
                "tools/list",
                requestParameters.RootElement,
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return PrepareToolDefinitions(McpListToolsResult.FromJson(listed), cursor is null);
    }

    private bool ToolParameterHeadersSupported =>
        _isModern
        && _transport
            is IMcpToolParameterHeadersTransport { SupportsMcpToolParameterHeaders: true };

    /// <summary>
    /// Collects the <c>x-mcp-header</c> bindings of each tool and drops tools whose annotations are invalid, reporting
    /// each dropped tool through <see cref="OnError"/>. Maps to <c>prepareToolDefinitions</c>.
    /// </summary>
    private McpListToolsResult PrepareToolDefinitions(
        McpListToolsResult definitions,
        bool resetHeaderBindings
    )
    {
        if (!ToolParameterHeadersSupported)
        {
            return definitions;
        }

        if (resetHeaderBindings)
        {
            _toolHeaderBindings.Clear();
        }

        var tools = new List<McpTool>();
        foreach (var definition in definitions.Tools)
        {
            var result = McpToolHeaders.GetBindings(definition.InputSchema);
            if (!result.Success)
            {
                OnError(
                    new MCPClientError(
                        "Ignoring MCP tool \"" + definition.Name + "\": " + result.Error
                    )
                );
                continue;
            }

            _toolHeaderBindings[definition.Name] = result.Bindings;
            tools.Add(definition);
        }

        return new McpListToolsResult(tools, definitions.NextCursor);
    }

    private IReadOnlyDictionary<string, string>? GetToolRequestHeaders(
        string method,
        JsonElement parameters
    )
    {
        if (
            !ToolParameterHeadersSupported
            || method != "tools/call"
            || parameters.ValueKind != JsonValueKind.Object
            || !parameters.TryGetProperty("name", out var nameElement)
            || nameElement.ValueKind != JsonValueKind.String
        )
        {
            return null;
        }

        var name = nameElement.GetStringValue()!;
        if (
            !_toolHeaderBindings.TryGetValue(name, out var bindings)
            || bindings.Count == 0
            || !parameters.TryGetProperty("arguments", out var arguments)
            || arguments.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        try
        {
            return McpToolHeaders.CreateHeaders(bindings, arguments);
        }
        catch (Exception error)
        {
            throw new MCPClientError(
                "Failed to create MCP headers for tool \"" + name + "\"",
                cause: error
            );
        }
    }

    /// <summary>
    /// Creates tools from tool definitions, without fetching them from the server. Calling a tool sends <c>tools/call</c>.
    /// With <paramref name="schemas"/>, only the listed tools are returned, typed by their schemas. Maps to <c>toolsFromDefinitions()</c>.
    /// </summary>
    public IReadOnlyList<Tool> ToolsFromDefinitions(
        McpListToolsResult definitions,
        IReadOnlyDictionary<string, McpToolSchema>? schemas = null
    )
    {
        if (definitions is null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        definitions = PrepareToolDefinitions(definitions, resetHeaderBindings: false);
        var tools = new List<Tool>();
        foreach (var definition in definitions.Tools)
        {
            var toolName = definition.Name;
            JsonNode? outputSchema = null;
            McpToolSchema? toolSchema = null;
            if (schemas is not null)
            {
                if (!schemas.TryGetValue(toolName, out toolSchema))
                {
                    continue;
                }

                outputSchema = toolSchema.OutputSchema is null
                    ? null
                    : JsonStrings.ParseNode(toolSchema.OutputSchema);
            }

            var repeatable = IsRepeatableTool(definition.Annotations);
            var tool = McpTools.CreateMcpToolDefinition(
                definition,
                ClientName,
                (arguments, token) =>
                    CallToolAsync(toolName, arguments, outputSchema, repeatable, token),
                toolSchema?.InputSchema
            );
            if (outputSchema is not null)
            {
                using var outputDocument = JsonStrings.ParseDocument(outputSchema.StringifyJson());
                tool.OutputSchema = outputDocument.RootElement.Clone();
            }

            tools.Add(tool);
        }

        return tools;
    }

    private async Task<JsonElement> RequestEventAsync(
        string method,
        JsonObject? parameters,
        CancellationToken cancellationToken
    )
    {
        if (
            _initializeResult is not null
            && !_serverCapabilities.TryGetProperty("events", out _)
            && !(
                _serverCapabilities.TryGetProperty("extensions", out var extensions)
                && extensions.ValueKind == JsonValueKind.Object
                && extensions.TryGetProperty(
                    McpEventTypes.McpEventsExtensionName,
                    out var extension
                )
                && extension.ValueKind != JsonValueKind.Null
            )
        )
        {
            throw new MCPClientError("Server does not support events");
        }

        using var document = JsonStrings.ParseDocument((parameters ?? []).StringifyJson());
        return await RequestAsync(method, document.RootElement, cancellationToken)
            .ConfigureAwait(false);
    }

    private void AssertToolsCapability()
    {
        if (_initializeResult is not null && !_serverCapabilities.TryGetProperty("tools", out _))
        {
            throw new MCPClientError("Server does not support tools");
        }
    }

    private async Task InitAsync(CancellationToken cancellationToken)
    {
        var options = _options.InitializationOptions;
        var timeout = options is null ? null : GetEffectiveTimeout(options);
        using var timeoutSource = new CancellationTokenSource();
        if (timeout is { } milliseconds)
        {
            timeoutSource.CancelAfter(milliseconds);
        }

        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            options?.CancellationToken ?? default,
            timeoutSource.Token
        );
        var token = linked.Token;
        try
        {
            token.ThrowIfCancellationRequested();
            if (_transport is IMcpLifecycleTransport lifecycle)
            {
                await WaitForAbortAsync(lifecycle.StartAsync(token), token).ConfigureAwait(false);
            }

            if (_options.InitialInitializeResult is { } initial)
            {
                ApplyInitializeResult(initial);
                return;
            }

            await InitializeAsync(token).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (_transport is IMcpLifecycleTransport lifecycle)
            {
                try
                {
                    await WaitForAbortAsync(lifecycle.CloseAsync(token), token)
                        .ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // Cleanup is best effort, like upstream's empty catch.
                }
            }

            if (timeoutSource.IsCancellationRequested)
            {
                throw new MCPClientError(
                    "MCP client initialization timed out after " + timeout + "ms",
                    cause: error
                );
            }

            if (options?.CancellationToken.IsCancellationRequested == true)
            {
                throw new MCPClientError("MCP client initialization was aborted", cause: error);
            }

            throw;
        }
    }

    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (
            _options.ProtocolVersionDiscovery
            && _transport
                is IMcpProtocolVersionDiscoveryTransport
                {
                    SupportsProtocolVersionDiscovery: true
                } discoverable
            && await TryProtocolDiscoveryAsync(discoverable, cancellationToken)
                .ConfigureAwait(false)
        )
        {
            return;
        }

        _isModern = false;
        _protocolVersion = LatestLegacyProtocolVersion;
        SetTransportProtocolVersion(_protocolVersion);

        var init = new JsonObject
        {
            ["protocolVersion"] = LatestLegacyProtocolVersion,
            ["capabilities"] = _options.Capabilities?.ToJson() ?? new JsonObject(),
            ["clientInfo"] = CreateClientInfo(),
        };
        using var parameters = JsonStrings.ParseDocument(init.StringifyJson());
        var result = await RequestAsync("initialize", parameters.RootElement, cancellationToken)
            .ConfigureAwait(false);
        ApplyInitializeResult(result);

        // Complete initialization handshake.
        if (_transport is IMcpNotificationTransport notifier)
        {
            using var empty = JsonDocument.Parse("{}");
            await notifier
                .NotifyAsync("notifications/initialized", empty.RootElement, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Registers the handler for <c>elicitation/create</c> requests from the server. Advertise
    /// <see cref="McpClientCapabilities.Elicitation"/> so servers send them. Maps to <c>onElicitationRequest</c>.
    /// The upstream <c>schema</c> argument, which only accepts <c>ElicitationRequestSchema</c>, has no C# counterpart.
    /// </summary>
    public void OnElicitationRequest(Func<McpElicitationRequest, Task<McpElicitResult>> handler) =>
        _elicitationRequestHandler = handler ?? throw new ArgumentNullException(nameof(handler));

    /// <summary>Closes the transport the client started. Maps to <c>close()</c>.</summary>
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        _closeSource.Cancel();
        if (_transport is IMcpLifecycleTransport lifecycle)
        {
            await lifecycle.CloseAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static JsonElement ToElement(JsonObject message)
    {
        using var document = JsonStrings.ParseDocument(message.StringifyJson());
        return document.RootElement.Clone();
    }

    private static JsonObject ErrorResponse(JsonElement id, int code, string message) =>
        new()
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id.ToNode(),
            ["error"] = new JsonObject { ["code"] = code, ["message"] = message },
        };

    /// <summary>Answers a request the server sent. Maps to <c>onRequestMessage</c>.</summary>
    private async Task OnRequestMessageAsync(
        IMcpServerRequestTransport transport,
        JsonElement request
    )
    {
        try
        {
            var id = request.GetProperty("id");
            var method = request.GetProperty("method").GetStringValue();
            if (method == "ping")
            {
                await transport
                    .SendAsync(
                        ToElement(
                            new JsonObject
                            {
                                ["jsonrpc"] = "2.0",
                                ["id"] = id.ToNode(),
                                ["result"] = new JsonObject(),
                            }
                        )
                    )
                    .ConfigureAwait(false);
                return;
            }

            if (method != "elicitation/create")
            {
                await transport
                    .SendAsync(
                        ToElement(
                            ErrorResponse(id, -32601, $"Unsupported request method: {method}")
                        )
                    )
                    .ConfigureAwait(false);
                return;
            }

            var handler = _elicitationRequestHandler;
            if (handler is null)
            {
                await transport
                    .SendAsync(
                        ToElement(
                            ErrorResponse(id, -32601, "No elicitation handler registered on client")
                        )
                    )
                    .ConfigureAwait(false);
                return;
            }

            McpElicitationRequest? parsed = null;
            var problem = "params is required";
            if (
                !request.TryGetProperty("params", out var parameters)
                || !McpElicitationRequest.TryParse(parameters, out parsed, out problem)
            )
            {
                await transport
                    .SendAsync(
                        ToElement(
                            ErrorResponse(id, -32602, $"Invalid elicitation request: {problem}")
                        )
                    )
                    .ConfigureAwait(false);
                return;
            }

            try
            {
                var result = await handler(parsed!).ConfigureAwait(false);
                await transport
                    .SendAsync(
                        ToElement(
                            new JsonObject
                            {
                                ["jsonrpc"] = "2.0",
                                ["id"] = id.ToNode(),
                                ["result"] = result.ToJson(),
                            }
                        )
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error)
            {
                await transport
                    .SendAsync(ToElement(ErrorResponse(id, -32603, error.Message)))
                    .ConfigureAwait(false);
                OnError(error);
            }
        }
        catch (Exception error)
        {
            OnError(error);
        }
    }

    private void OnError(Exception error) => _options.OnUncaughtError?.Invoke(error);

    /// <summary>
    /// Registers a handler for incoming JSON-RPC notifications from the server. Dispose the result to unsubscribe. Errors a handler
    /// throws go to <see cref="McpClientOptions.OnUncaughtError"/>. Maps to <c>onNotification</c>.
    /// </summary>
    public IDisposable OnNotification(Func<JsonRpcNotification, Task> handler)
    {
        if (handler is null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        lock (_notificationGate)
        {
            // Like upstream's Set, registering the same handler twice keeps one registration.
            if (Array.IndexOf(_notificationHandlers, handler) < 0)
            {
                _notificationHandlers = [.. _notificationHandlers, handler];
            }
        }

        return new NotificationSubscription(this, handler);
    }

    private void RemoveNotificationHandler(Func<JsonRpcNotification, Task> handler)
    {
        lock (_notificationGate)
        {
            var index = Array.IndexOf(_notificationHandlers, handler);
            if (index >= 0)
            {
                var copy = _notificationHandlers.ToList();
                copy.RemoveAt(index);
                _notificationHandlers = [.. copy];
            }
        }
    }

    private void OnNotificationMessage(JsonElement message)
    {
        var notification = new JsonRpcNotification(
            message.GetProperty("method").GetStringValue() ?? string.Empty,
            message.TryGetProperty("params", out var parameters)
            && parameters.ValueKind == JsonValueKind.Object
                ? new JsonRpcNotificationParams(
                    parameters.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone())
                )
                : null
        );
        if (
            notification.Method == "notifications/progress"
            && message.TryGetProperty("params", out var progressParameters)
            && ProgressNotificationParams.TryParse(progressParameters, out var progress)
            && _progressHandlers.TryGetValue(progress!.ProgressToken, out var entry)
        )
        {
            entry.ResetTimeout?.Invoke();
            try
            {
                entry.OnProgress(progress);
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                ReportHandlerError(error);
            }
        }

        RouteSubscriptionNotification(notification);
        DispatchNotification(notification);
    }

    private sealed record ProgressHandler(
        Action<ProgressNotificationParams> OnProgress,
        Action? ResetTimeout
    );

    private void DispatchNotification(JsonRpcNotification notification)
    {
        Func<JsonRpcNotification, Task>[] handlers;
        lock (_notificationGate)
        {
            handlers = _notificationHandlers;
        }

        foreach (var handler in handlers)
        {
            try
            {
                var task = handler(notification);
                _ = task?.ContinueWith(
                    finished => ReportHandlerError(finished.Exception!.GetBaseException()),
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted
                        | TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default
                );
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                ReportHandlerError(error);
            }
        }
    }

    private void ReportHandlerError(Exception error)
    {
        try
        {
            OnError(error);
        }
        catch (Exception) when (error is not OutOfMemoryException)
        {
            // An error callback that throws must not stop the other handlers.
        }
    }

    private void SendCancellationNotification(int? requestId, string? reason)
    {
        if (
            requestId is not { } id
            || _closeSource.IsCancellationRequested
            || _transport
                is not IMcpCancellationTransport { SendsCancellationNotification: true } notifier
        )
        {
            return;
        }

        var parameters = new JsonObject { ["requestId"] = id };
        if (!string.IsNullOrEmpty(reason))
        {
            parameters["reason"] = reason;
        }

        using var document = JsonStrings.ParseDocument(parameters.StringifyJson());
        try
        {
            var task = notifier.NotifyAsync(
                "notifications/cancelled",
                document.RootElement.Clone(),
                CancellationToken.None
            );
            // Best effort: a failure to deliver the cancellation is ignored.
            _ = task.ContinueWith(
                static finished => _ = finished.Exception,
                TaskContinuationOptions.OnlyOnFaulted
            );
        }
        catch (Exception) when (parameters is not null)
        {
            // A transport that throws synchronously must not replace the caller's cancellation or timeout.
        }
    }

    private sealed class NotificationSubscription(
        McpClient client,
        Func<JsonRpcNotification, Task> handler
    ) : IDisposable
    {
        public void Dispose() => client.RemoveNotificationHandler(handler);
    }

    private static int? GetEffectiveTimeout(McpRequestOptions options) =>
        GetEffectiveTimeout(options.Timeout, options.MaxTotalTimeout);

    private static int? GetEffectiveTimeout(int? timeout, int? maxTotalTimeout) =>
        (timeout, maxTotalTimeout) switch
        {
            (null, var max) => max,
            (var timeoutValue, null) => timeoutValue,
            var (timeoutValue, max) => Math.Min(timeoutValue!.Value, max!.Value),
        };

    private static async Task WaitForAbortAsync(Task task, CancellationToken cancellationToken)
    {
        var aborted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using var registration = cancellationToken.Register(() => aborted.TrySetResult(true));
        if (await Task.WhenAny(task, aborted.Task).ConfigureAwait(false) == task)
        {
            await task.ConfigureAwait(false);
            return;
        }

        // The transport may still fail later. Observe it so it is not unobserved.
        _ = task.ContinueWith(
            static finished => _ = finished.Exception,
            TaskContinuationOptions.OnlyOnFaulted
        );
        throw new OperationCanceledException(cancellationToken);
    }

    private static async Task<T> WaitForAbortAsync<T>(
        Task<T> task,
        CancellationToken cancellationToken
    )
    {
        await WaitForAbortAsync((Task)task, cancellationToken).ConfigureAwait(false);
        return await task.ConfigureAwait(false);
    }

    private JsonObject CreateClientInfo() =>
        new() { ["name"] = ClientName, ["version"] = _options.Version ?? DefaultClientVersion };

#pragma warning disable CS0618 // The deprecated Name is still honored, like upstream.
    private string ClientName => _options.ClientName ?? _options.Name ?? DefaultClientName;
#pragma warning restore CS0618

    private async Task<bool> TryProtocolDiscoveryAsync(
        IMcpProtocolVersionDiscoveryTransport transport,
        CancellationToken cancellationToken
    )
    {
        _isModern = true;
        _protocolVersion = LatestProtocolVersion;
        SetTransportProtocolVersion(_protocolVersion);
        using var timeout = transport.WaitsForProtocolVersionDiscovery
            ? null
            : CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout?.CancelAfter(DefaultProtocolDiscoveryTimeoutMilliseconds);
        try
        {
            using var empty = JsonDocument.Parse("{}");
            JsonElement result;
            try
            {
                result = await RequestAsync(
                        "server/discover",
                        empty.RootElement,
                        timeout?.Token ?? cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException)
                when (timeout is { IsCancellationRequested: true }
                    && !cancellationToken.IsCancellationRequested
                )
            {
                throw new MCPClientError(
                    "Request timed out after " + DefaultProtocolDiscoveryTimeoutMilliseconds + "ms"
                );
            }

            ApplyDiscoverResult(result);
            return true;
        }
        catch (MCPClientError error) when (error.Code is -32020 or -32021 or -32022)
        {
            if (
                error.Code == -32022
                && TryGetSupportedVersions(error.Data, out var supportedVersions)
            )
            {
                if (
                    !supportedVersions.Contains(_protocolVersion)
                    && supportedVersions.Any(version =>
                        string.CompareOrdinal(version, LatestLegacyProtocolVersion) <= 0
                        && SupportedProtocolVersions.Contains(version)
                    )
                )
                {
                    throw new MCPClientError(
                        "MCP server rejected protocol version "
                            + _protocolVersion
                            + " during discovery. Server-supported versions: "
                            + string.Join(", ", supportedVersions)
                            + ". The client does not automatically switch to legacy initialization after this error. "
                            + "If this is a known legacy server, set ProtocolVersionDiscovery to false to use initialize.",
                        code: error.Code,
                        statusCode: error.StatusCode,
                        url: error.Url,
                        responseBody: error.ResponseBody,
                        data: error.Data,
                        cause: error
                    );
                }
            }

            throw;
        }
        catch (Exception exception)
            when (transport.WaitsForProtocolVersionDiscovery && exception is not MCPClientError)
        {
            throw;
        }
        catch (MCPClientError)
        {
            return false;
        }
    }

    private void ApplyDiscoverResult(JsonElement result)
    {
        var supported =
            result.TryGetProperty("supportedVersions", out var versions)
            && versions.ValueKind == JsonValueKind.Array
                ? versions.EnumerateArray().Select(v => v.GetStringValue()).ToList()
                : throw new MCPClientError("Server sent invalid server/discover result.");
        if (!supported.Contains(_protocolVersion))
        {
            throw new MCPClientError(
                "Server does not support the requested protocol version: " + _protocolVersion
            );
        }

        if (
            result.TryGetProperty("_meta", out var meta)
            && meta.ValueKind == JsonValueKind.Object
            && meta.TryGetProperty("io.modelcontextprotocol/serverInfo", out var info)
            && TryReadConfiguration(info, out var serverInfo)
        )
        {
            _serverInfo = serverInfo;
        }

        _serverCapabilities = result.TryGetProperty("capabilities", out var capabilities)
            ? capabilities.Clone()
            : _serverCapabilities;
        _serverInstructions = ReadInstructions(result);
        _initializeResult = new McpInitializeResult(
            _protocolVersion,
            _serverCapabilities,
            _serverInfo,
            _serverInstructions
        );
    }

    private void ApplyInitializeResult(McpInitializeResult result)
    {
        if (!SupportedProtocolVersions.Contains(result.ProtocolVersion))
        {
            throw new MCPClientError(
                "Server's protocol version is not supported: " + result.ProtocolVersion
            );
        }

        _serverCapabilities = result.Capabilities.Clone();
        _isModern = false;
        _protocolVersion = result.ProtocolVersion;
        _serverInfo = result.ServerInfo;
        _initializeResult = result;
        SetTransportProtocolVersion(result.ProtocolVersion);
        _serverInstructions = result.Instructions;
    }

    private void ApplyInitializeResult(JsonElement result)
    {
        if (
            result.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("protocolVersion", out var version)
            || version.ValueKind != JsonValueKind.String
            || !result.TryGetProperty("capabilities", out var capabilities)
            || capabilities.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("serverInfo", out var info)
            || !TryReadConfiguration(info, out var serverInfo)
        )
        {
            throw new MCPClientError("Server sent invalid initialize result");
        }

        var protocolVersion = version.GetStringValue()!;
        if (!SupportedProtocolVersions.Contains(protocolVersion))
        {
            throw new MCPClientError(
                "Server's protocol version is not supported: " + protocolVersion
            );
        }

        _serverCapabilities = capabilities.Clone();
        _isModern = false;
        _protocolVersion = protocolVersion;
        _serverInfo = serverInfo;
        _serverInstructions = ReadInstructions(result);
        _initializeResult = new McpInitializeResult(
            protocolVersion,
            _serverCapabilities,
            serverInfo,
            _serverInstructions
        );
        SetTransportProtocolVersion(protocolVersion);
    }

    private static bool TryReadConfiguration(
        JsonElement element,
        out McpConfiguration configuration
    )
    {
        configuration = null!;
        if (
            element.ValueKind != JsonValueKind.Object
            || !element.TryGetProperty("name", out var name)
            || name.ValueKind != JsonValueKind.String
            || !element.TryGetProperty("version", out var version)
            || version.ValueKind != JsonValueKind.String
        )
        {
            return false;
        }

        var title =
            element.TryGetProperty("title", out var titleElement)
            && titleElement.ValueKind == JsonValueKind.String
                ? titleElement.GetStringValue()
                : null;
        configuration = new McpConfiguration(
            name.GetStringValue()!,
            version.GetStringValue()!,
            title
        );
        return true;
    }

    private static string? ReadInstructions(JsonElement result) =>
        result.TryGetProperty("instructions", out var instructions)
        && instructions.ValueKind == JsonValueKind.String
            ? instructions.GetStringValue()
            : null;

    private void SetTransportProtocolVersion(string version)
    {
        if (_transport is IMcpProtocolVersionDiscoveryTransport versioned)
        {
            versioned.SetProtocolVersion(version);
        }
    }

    /// <summary>
    /// Sends one request and answers the <c>input_required</c> rounds of the server with the elicitation handler. Maps to <c>request</c>.
    /// </summary>
    private async Task<JsonElement> RequestAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken,
        McpRequestOptions? options = null
    )
    {
        options?.CancellationToken.ThrowIfCancellationRequested();

        // The total bound spans every round. Each round has its own timeout, which a progress update restarts when asked.
        using var maxTotalSource = new CancellationTokenSource();
        if (options?.MaxTotalTimeout is { } maxTotal)
        {
            StartTimeout(maxTotalSource, maxTotal);
        }

        var resetTimeout = options is { ResetTimeoutOnProgress: true, Timeout: not null };
        var next = parameters;
        for (var round = 0; ; round++)
        {
            using var timeoutSource = new CancellationTokenSource();
            if (options?.Timeout is { } milliseconds)
            {
                StartTimeout(timeoutSource, milliseconds);
            }

            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                options?.CancellationToken ?? default,
                timeoutSource.Token,
                maxTotalSource.Token,
                _closeSource.Token
            );
            var token = linked.Token;
            int? requestId = null;
            int? reservedId = null;
            ProgressToken? progressToken = null;
            try
            {
                if (options?.OnProgress is { } onProgress)
                {
                    // Upstream sets progressToken to the request message id. A transport that takes the id from the client does the same.
                    if (_transport is IMcpRequestIdTransport idTransport)
                    {
                        reservedId = idTransport.ReserveRequestId();
                        requestId = reservedId;
                    }

                    progressToken = new ProgressToken(
                        reservedId ?? Interlocked.Increment(ref _progressTokenCounter)
                    );
                    _progressHandlers[progressToken] = new ProgressHandler(
                        onProgress,
                        resetTimeout
                            ? () => RestartTimeout(timeoutSource, options!.Timeout!.Value)
                            : null
                    );
                    next = WithProgressToken(next, progressToken);
                }

                token.ThrowIfCancellationRequested();
                var result = await RequestOnceAsync(
                        method,
                        next,
                        token,
                        allowInputRequired: true,
                        onRequestId: id => requestId = id,
                        reservedRequestId: reservedId
                    )
                    .ConfigureAwait(false);
                if (!IsInputRequired(result))
                {
                    return result;
                }

                if (resetTimeout)
                {
                    // The server answered, so the input phase gets a full timeout, like upstream.
                    RestartTimeout(timeoutSource, options!.Timeout!.Value);
                }

                next = await ContinueInputRequiredAsync(parameters, result, round, token)
                    .ConfigureAwait(false);
            }
            catch (Exception error)
                when ((
                        maxTotalSource.IsCancellationRequested
                        || timeoutSource.IsCancellationRequested
                    )
                    && !cancellationToken.IsCancellationRequested
                    && options?.CancellationToken.IsCancellationRequested != true
                )
            {
                var timedOut = new MCPClientError(
                    "Request timed out after "
                        + (
                            maxTotalSource.IsCancellationRequested
                                ? options?.MaxTotalTimeout
                                : options?.Timeout
                        )
                        + "ms",
                    cause: error
                );
                SendCancellationNotification(requestId, timedOut.Message);
                throw timedOut;
            }
            catch (Exception error)
                when (options?.CancellationToken.IsCancellationRequested == true
                    && !cancellationToken.IsCancellationRequested
                )
            {
                SendCancellationNotification(requestId, null);
                throw new MCPClientError("Request was aborted", cause: error);
            }
            catch (Exception error)
                when (_closeSource.IsCancellationRequested
                    && !cancellationToken.IsCancellationRequested
                )
            {
                throw new MCPClientError("Connection closed", cause: error);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                SendCancellationNotification(requestId, null);
                throw;
            }
            finally
            {
                if (progressToken is not null)
                {
                    _progressHandlers.TryRemove(progressToken, out _);
                }
            }
        }
    }

    /// <summary>Starts the timer of a request. A zero or negative timeout fails at once, before anything is sent.</summary>
    private static void StartTimeout(CancellationTokenSource source, int milliseconds)
    {
        if (milliseconds <= 0)
        {
            source.Cancel();
            return;
        }

        source.CancelAfter(milliseconds);
    }

    /// <summary>Restarts the timer of a request. A request that already timed out or finished stays as it is.</summary>
    private static void RestartTimeout(CancellationTokenSource source, int milliseconds)
    {
        try
        {
            if (!source.IsCancellationRequested)
            {
                StartTimeout(source, milliseconds);
            }
        }
        catch (ObjectDisposedException)
        {
            // The request finished while the progress update arrived.
        }
    }

    /// <summary>Adds <c>_meta.progressToken</c> to the parameters. The token is the request id for a transport that takes ids from the client, and the client's own counter otherwise.</summary>
    private static JsonElement WithProgressToken(JsonElement parameters, ProgressToken token)
    {
        var prepared = parameters.ToNode() as JsonObject ?? new JsonObject();
        var meta = prepared["_meta"] as JsonObject ?? new JsonObject();
        meta["progressToken"] = token.ToJsonNode();
        prepared["_meta"] = meta;
        using var document = JsonStrings.ParseDocument(prepared.StringifyJson());
        return document.RootElement.Clone();
    }

    private static bool IsInputRequired(JsonElement result) =>
        result.ValueKind == JsonValueKind.Object
        && result.TryGetProperty("resultType", out var resultType)
        && resultType.ValueKind == JsonValueKind.String
        && resultType.GetStringValue() == "input_required";

    /// <summary>
    /// Validates an <c>input_required</c> result, asks the elicitation handler for each input request and builds the parameters of the
    /// next round from the original ones. Maps to the <c>input_required</c> branch of <c>request</c>.
    /// </summary>
    private async Task<JsonElement> ContinueInputRequiredAsync(
        JsonElement original,
        JsonElement result,
        int round,
        CancellationToken cancellationToken
    )
    {
        const string ProcessFailure = "Failed to process server response";
        JsonElement? inputRequests = null;
        string? requestState = null;
        if (
            result.TryGetProperty("inputRequests", out var requests)
            && requests.ValueKind != JsonValueKind.Null
        )
        {
            // z.record(z.string(), RequestSchema).optional(): null is not undefined.
            if (requests.ValueKind != JsonValueKind.Object)
            {
                throw new MCPClientError(ProcessFailure);
            }

            foreach (var pair in requests.EnumerateObject())
            {
                if (
                    pair.Value.ValueKind != JsonValueKind.Object
                    || !pair.Value.TryGetProperty("method", out var requestMethod)
                    || requestMethod.ValueKind != JsonValueKind.String
                    || (
                        pair.Value.TryGetProperty("params", out var requestParams)
                        && requestParams.ValueKind
                            is not (JsonValueKind.Object or JsonValueKind.Null)
                    )
                )
                {
                    throw new MCPClientError(ProcessFailure);
                }
            }

            inputRequests = requests;
        }

        if (result.TryGetProperty("requestState", out var state))
        {
            if (state.ValueKind != JsonValueKind.String)
            {
                throw new MCPClientError(ProcessFailure);
            }

            requestState = state.GetStringValue();
        }

        if (inputRequests is null && requestState is null)
        {
            throw new MCPClientError(ProcessFailure);
        }

        if (round == MaxInputRequiredRounds)
        {
            throw new MCPClientError(
                "Request still requires input after " + MaxInputRequiredRounds + " rounds"
            );
        }

        var responses = new JsonObject();
        if (inputRequests is { } pending)
        {
            foreach (var pair in pending.EnumerateObject())
            {
                cancellationToken.ThrowIfCancellationRequested();
                var inputRequest = pair.Value;
                var inputMethod = inputRequest.GetProperty("method").GetStringValue();
                inputRequest.TryGetProperty("params", out var inputParams);
                if (
                    inputMethod != "elicitation/create"
                    || (
                        inputParams.ValueKind == JsonValueKind.Object
                        && inputParams.TryGetProperty("mode", out var mode)
                        && mode.ValueKind != JsonValueKind.Null
                        && !(
                            mode.ValueKind == JsonValueKind.String
                            && mode.GetStringValue() == "form"
                        )
                    )
                )
                {
                    throw new MCPClientError(
                        "Unsupported input request: "
                            + inputMethod
                            + ". Only form elicitation is supported."
                    );
                }

                var handler = _elicitationRequestHandler;
                if (handler is null)
                {
                    throw new MCPClientError(
                        "Server requested input, but no handler is registered. Use OnElicitationRequest to handle elicitation."
                    );
                }

                if (
                    !McpElicitationRequest.TryParse(inputParams, out var elicitation, out _)
                    || elicitation!.RequestedSchema.ValueKind != JsonValueKind.Object
                    || !elicitation.RequestedSchema.TryGetProperty("type", out var schemaType)
                    || schemaType.ValueKind != JsonValueKind.String
                    || schemaType.GetStringValue() != "object"
                )
                {
                    throw new MCPClientError(ProcessFailure);
                }

                McpElicitResult answer;
                try
                {
                    answer = await WaitForAbortAsync(handler(elicitation), cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception error)
                    when (error is not (MCPClientError or OperationCanceledException))
                {
                    throw new MCPClientError(ProcessFailure, cause: error);
                }

                responses[pair.Name] = answer.ToJson();
            }
        }

        var hasResponses = responses.Count > 0;
        if (!hasResponses)
        {
            await Task.Delay(InputRequiredRetryDelay, cancellationToken).ConfigureAwait(false);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Rebuild from the original request so state and answers never leak from an earlier round into a later one.
        var rebuilt = original.ToNode() as JsonObject ?? new JsonObject();
        if (hasResponses)
        {
            rebuilt["inputResponses"] = responses;
        }

        if (requestState is not null)
        {
            rebuilt["requestState"] = requestState;
        }

        using var document = JsonStrings.ParseDocument(rebuilt.StringifyJson());
        return document.RootElement.Clone();
    }

    private Task<JsonElement> CallTransportAsync(
        string method,
        JsonElement parameters,
        Action<int>? onRequestId,
        CancellationToken cancellationToken,
        int? reservedRequestId = null
    ) =>
        reservedRequestId is { } reserved && _transport is IMcpRequestIdTransport idTransport
            ? idTransport.CallAsync(method, parameters, null, reserved, cancellationToken)
        : onRequestId is not null
        && _transport
            is IMcpCancellationTransport { SendsCancellationNotification: true } cancellable
            ? cancellable.CallAsync(method, parameters, onRequestId, cancellationToken)
        : _transport.CallAsync(method, parameters, cancellationToken);

    /// <summary>Sends one request. A modern server gets the protocol metadata and must answer with a <c>resultType</c>. Maps to <c>requestOnce</c>.</summary>
    private async Task<JsonElement> RequestOnceAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken,
        bool allowInputRequired = false,
        Action<int>? onRequestId = null,
        int? reservedRequestId = null
    )
    {
        var toolHeaders = GetToolRequestHeaders(method, parameters);
        JsonElement result;
        if (!_isModern)
        {
            result = await CallTransportAsync(
                    method,
                    parameters,
                    onRequestId,
                    cancellationToken,
                    reservedRequestId
                )
                .ConfigureAwait(false);
        }
        else
        {
            var prepared = parameters.ToNode() as JsonObject ?? new JsonObject();
            var meta = prepared["_meta"] as JsonObject ?? new JsonObject();
            meta["io.modelcontextprotocol/protocolVersion"] = _protocolVersion;
            meta["io.modelcontextprotocol/clientCapabilities"] = _options.Capabilities?.ToJson()
                ?? new JsonObject();
            meta["io.modelcontextprotocol/clientInfo"] = CreateClientInfo();
            prepared["_meta"] = meta;
            using var document = JsonStrings.ParseDocument(prepared.StringifyJson());
            result =
                toolHeaders is not null
                && reservedRequestId is { } reservedWithHeaders
                && _transport is IMcpRequestIdTransport headerIdTransport
                    ? await headerIdTransport
                        .CallAsync(
                            method,
                            document.RootElement,
                            toolHeaders,
                            reservedWithHeaders,
                            cancellationToken
                        )
                        .ConfigureAwait(false)
                : toolHeaders is not null
                && _transport is IMcpToolParameterHeadersTransport headerTransport
                    ? await headerTransport
                        .CallWithHeadersAsync(
                            method,
                            document.RootElement,
                            toolHeaders,
                            cancellationToken
                        )
                        .ConfigureAwait(false)
                : await CallTransportAsync(
                        method,
                        document.RootElement,
                        onRequestId,
                        cancellationToken,
                        reservedRequestId
                    )
                    .ConfigureAwait(false);
            if (
                result.ValueKind != JsonValueKind.Object
                || !result.TryGetProperty("resultType", out var resultType)
                || resultType.ValueKind == JsonValueKind.Null
            )
            {
                throw new MCPClientError("Modern MCP result is missing resultType");
            }
        }

        if (!allowInputRequired && IsInputRequired(result))
        {
            throw new MCPClientError(
                "Input-required results are not supported for "
                    + method
                    + " on protocol "
                    + _protocolVersion
            );
        }

        return result;
    }

    private static int PrepareMaxRetries(int? maxRetries)
    {
        if (maxRetries is null)
        {
            return DefaultMaxToolCallRetries;
        }

        if (maxRetries < 0)
        {
            throw new MCPClientError("maxRetries must be >= 0");
        }

        return maxRetries.Value;
    }

    private static bool IsRequestNotSentError(Exception error)
    {
        // The connection was never opened, so the server cannot have received the request.
        // Maps the ConnectionRefused, FailedToOpenSocket and ECONNREFUSED codes. Only the error itself counts, not its cause.
        return error is SocketException { SocketErrorCode: SocketError.ConnectionRefused };
    }

    private static bool IsRepeatableTool(McpToolAnnotations? annotations) =>
        annotations?.ReadOnlyHint == true || annotations?.IdempotentHint == true;

    private static bool IsRetryableMcpToolCallError(Exception error)
    {
        if (error is MCPClientError { StatusCode: { } statusCode })
        {
            return statusCode is 408 or 409 or 429 or >= 500;
        }

        if (error is MCPClientError { Code: not null })
        {
            return false;
        }

        // Maps the ConnectionRefused, ConnectionClosed, ECONNRESET, ECONNREFUSED, ETIMEDOUT and EPIPE codes.
        return error is SocketException or IOException;
    }

    private Task<JsonElement> CallToolWithRetryAsync(
        bool repeatable,
        Func<Task<JsonElement>> execute,
        CancellationToken cancellationToken
    )
    {
        if (_maxRetries == 0)
        {
            return execute();
        }

        return ExponentialBackoff.RetryAsync(
            execute,
            error =>
                Task.FromResult(
                    IsRetryableMcpToolCallError(error)
                        && (repeatable || IsRequestNotSentError(error))
                ),
            new RetryOptions
            {
                MaxRetries = _maxRetries,
                CreateRetryError = (message, _, errors) =>
                    new MCPClientError(message, cause: errors[errors.Count - 1]),
            },
            cancellationToken
        );
    }

    /// <summary>Calls <c>tools/call</c> and returns the normalized result, including tools only the app can see. Maps to <c>callTool</c>.</summary>
    public Task<JsonElement> CallToolAsync(
        string name,
        JsonElement? arguments = null,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        // Without a tool definition, assume that repeating the call is not safe.
        return CallToolInternalAsync(
            name,
            arguments,
            repeatable: false,
            cancellationToken,
            options
        );
    }

    private async Task<JsonElement> CallToolInternalAsync(
        string name,
        JsonElement? arguments,
        bool repeatable,
        CancellationToken cancellationToken,
        McpRequestOptions? options = null
    )
    {
        var parameters = new JsonObject
        {
            ["name"] = name,
            ["arguments"] = arguments is { } value ? value.ToNode() : new JsonObject(),
        };
        using var document = JsonStrings.ParseDocument(parameters.StringifyJson());
        var result = await CallToolWithRetryAsync(
                repeatable,
                () => RequestAsync("tools/call", document.RootElement, cancellationToken, options),
                cancellationToken
            )
            .ConfigureAwait(false);
        return CallToolResults.Normalize(result);
    }

    /// <summary>Calls <c>resources/read</c>. Maps to <c>readResource</c>.</summary>
    public async Task<McpReadResourceResult> ReadResourceAsync(
        string uri,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/read",
                new JsonObject { ["uri"] = uri },
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return McpReadResourceResult.FromJson(result);
    }

    /// <summary>Calls <c>resources/list</c>. Maps to <c>listResources</c>.</summary>
    public async Task<McpListResourcesResult> ListResourcesAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/list",
                CursorParameters(cursor),
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return McpListResourcesResult.FromJson(result);
    }

    /// <summary>Calls <c>resources/templates/list</c>. Maps to <c>listResourceTemplates</c>.</summary>
    public async Task<McpListResourceTemplatesResult> ListResourceTemplatesAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/templates/list",
                CursorParameters(cursor),
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return McpListResourceTemplatesResult.FromJson(result);
    }

    /// <summary>Calls <c>prompts/list</c>. Maps to <c>listPrompts</c>.</summary>
    public async Task<McpListPromptsResult> ListPromptsAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        AssertCapability("prompts", "prompts");
        var result = await RequestObjectAsync(
                "prompts/list",
                CursorParameters(cursor),
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return McpListPromptsResult.FromJson(result);
    }

    /// <summary>Calls <c>prompts/get</c>. Maps to <c>getPrompt</c>.</summary>
    public async Task<McpGetPromptResult> GetPromptAsync(
        string name,
        IReadOnlyDictionary<string, JsonElement>? arguments = null,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        AssertCapability("prompts", "prompts");
        var parameters = new JsonObject { ["name"] = name };
        if (arguments is not null)
        {
            var values = new JsonObject();
            foreach (var pair in arguments)
            {
                values[pair.Key] = pair.Value.ToNode();
            }

            parameters["arguments"] = values;
        }

        var result = await RequestObjectAsync("prompts/get", parameters, cancellationToken, options)
            .ConfigureAwait(false);
        return McpGetPromptResult.FromJson(result);
    }

    /// <summary>Calls <c>completion/complete</c>. Maps to <c>complete</c>.</summary>
    public async Task<McpCompleteResult> CompleteAsync(
        McpCompleteParams parameters,
        CancellationToken cancellationToken = default,
        McpRequestOptions? options = null
    )
    {
        if (parameters is null)
        {
            throw new ArgumentNullException(nameof(parameters));
        }

        AssertCapability("completions", "completions");
        var result = await RequestObjectAsync(
                "completion/complete",
                parameters.ToJson(),
                cancellationToken,
                options
            )
            .ConfigureAwait(false);
        return McpCompleteResult.FromJson(result);
    }

    private static JsonObject CursorParameters(string? cursor)
    {
        var parameters = new JsonObject();
        if (cursor is not null)
        {
            parameters["cursor"] = cursor;
        }

        return parameters;
    }

    private async Task<JsonElement> RequestObjectAsync(
        string method,
        JsonObject parameters,
        CancellationToken cancellationToken,
        McpRequestOptions? options = null
    )
    {
        using var document = JsonStrings.ParseDocument(parameters.StringifyJson());
        return await RequestAsync(method, document.RootElement, cancellationToken, options)
            .ConfigureAwait(false);
    }

    private void AssertCapability(string capability, string label)
    {
        if (_initializeResult is not null && !_serverCapabilities.TryGetProperty(capability, out _))
        {
            throw new MCPClientError($"Server does not support {label}");
        }
    }

    private async Task<string> CallToolAsync(
        string name,
        JsonElement arguments,
        JsonNode? outputSchema,
        bool repeatable,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = await CallToolInternalAsync(name, arguments, repeatable, cancellationToken)
            .ConfigureAwait(false);
        if (
            normalized.TryGetProperty("isError", out var isError)
            && isError.ValueKind == JsonValueKind.True
        )
        {
            // Upstream's execute returns the error result instead of throwing, in every schema mode.
            return normalized.GetRawText();
        }

        if (outputSchema is not null)
        {
            return ExtractStructuredContent(normalized, outputSchema, name).GetRawText();
        }

        // Upstream's execute returns the call-tool result itself. The port's execute returns its JSON text.
        return normalized.GetRawText();
    }

    private static bool TryGetSupportedVersions(JsonElement? data, out List<string> versions)
    {
        versions = [];
        if (
            data is { ValueKind: JsonValueKind.Object } element
            && element.TryGetProperty("supported", out var supported)
            && supported.ValueKind == JsonValueKind.Array
            && supported.EnumerateArray().All(v => v.ValueKind == JsonValueKind.String)
        )
        {
            versions = supported.EnumerateArray().Select(v => v.GetStringValue()!).ToList();
            return true;
        }

        return false;
    }

    /// <summary>Extracts and validates <c>structuredContent</c> from a tool result. Maps to <c>extractStructuredContent</c>.</summary>
    private static JsonElement ExtractStructuredContent(
        JsonElement result,
        JsonNode outputSchema,
        string toolName
    )
    {
        if (
            result.TryGetProperty("structuredContent", out var structured)
            && structured.ValueKind != JsonValueKind.Null
            && structured.ValueKind != JsonValueKind.Undefined
        )
        {
            var validation = JsonParsing.SafeValidateTypes(structured, outputSchema);
            if (!validation.Success)
            {
                throw new MCPClientError(
                    "Tool \""
                        + toolName
                        + "\" returned structuredContent that does not match the expected outputSchema",
                    cause: validation.Error
                );
            }

            return validation.Value!.Value;
        }

        // Fallback
        if (
            result.TryGetProperty("content", out var content)
            && content.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var part in content.EnumerateArray())
            {
                if (
                    part.ValueKind == JsonValueKind.Object
                    && part.TryGetProperty("type", out var type)
                    && type.ValueKind == JsonValueKind.String
                    && type.GetStringValue() == "text"
                )
                {
                    if (
                        !part.TryGetProperty("text", out var text)
                        || text.ValueKind != JsonValueKind.String
                    )
                    {
                        break;
                    }

                    var parsed = JsonParsing.SafeParse(text.GetStringValue()!, outputSchema);
                    if (!parsed.Success)
                    {
                        throw new MCPClientError(
                            "Tool \""
                                + toolName
                                + "\" returned content that does not match the expected outputSchema",
                            cause: parsed.Error
                        );
                    }

                    return parsed.Value!.Value;
                }
            }
        }

        throw new MCPClientError(
            "Tool \"" + toolName + "\" did not return structuredContent or parseable text content"
        );
    }
}

/// <summary>How to start an MCP stdio server. Mirrors the upstream <c>StdioConfig</c>.</summary>
public sealed class StdioMcpOptions
{
    /// <summary>Creates options for <paramref name="command"/>.</summary>
    public StdioMcpOptions(string command)
    {
        Command = command ?? throw new ArgumentNullException(nameof(command));
    }

    /// <summary>Executable to start.</summary>
    public string Command { get; }

    /// <summary>Command arguments.</summary>
    public IReadOnlyList<string>? Arguments { get; set; }

    /// <summary>Extra environment variables. The child gets these plus a small set of safe inherited variables.</summary>
    public IReadOnlyDictionary<string, string>? Environment { get; set; }

    /// <summary>Working directory. Null uses the current directory.</summary>
    public string? WorkingDirectory { get; set; }

    /// <summary>True pipes stderr to <see cref="StdioMcpTransport.StandardError"/>. False lets the child inherit it.</summary>
    public bool RedirectStandardError { get; set; }

    /// <summary>
    /// True runs the command through a shell (<c>/bin/sh -c</c>, or <c>cmd.exe /d /s /c</c> on Windows), so command shims
    /// such as the Windows <c>npx</c> work. Arguments are joined with spaces and are not quoted. Mirrors the upstream <c>shell</c> option.
    /// </summary>
    public bool Shell { get; set; }

    /// <summary>The shell executable to use. Setting it implies <see cref="Shell"/>. Mirrors the upstream <c>shell</c> string.</summary>
    public string? ShellPath { get; set; }
}

/// <summary>MCP over a child process using newline-delimited JSON-RPC messages.</summary>
public sealed class StdioMcpTransport
    : IMcpRequestIdTransport,
        IMcpLifecycleTransport,
        IMcpServerRequestTransport,
        IDisposable
{
    private readonly StdioMcpOptions? _options;
    private Process? _process;
    private readonly object _lifecycle = new();
    private Stream? _input;
    private Stream? _output;
    private bool _started;
    private bool _disposed;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _pending = new();
    private Stream? _pumpStream;
    private int _id;

    /// <summary>
    /// Creates a transport for the server described by <paramref name="options"/>. Call <see cref="StartAsync"/> to spawn it.
    /// Maps to the <c>StdioMCPTransport</c> constructor.
    /// </summary>
    public StdioMcpTransport(StdioMcpOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    private StdioMcpTransport(Process process)
        : this(process.StandardInput.BaseStream, process.StandardOutput.BaseStream)
    {
        AttachProcess(process);
    }

    /// <summary>Speaks MCP over <paramref name="input"/> (the server's stdin) and <paramref name="output"/> (its stdout).</summary>
    internal StdioMcpTransport(Stream input, Stream output)
    {
        _input = input;
        _output = output;
    }

    /// <summary>Called once when the transport closes, after <see cref="CloseAsync"/> or when the child exits. Maps to <c>onclose</c>.</summary>
    public Action? OnClose { get; set; }

    /// <summary>Called with spawn and stream errors. Maps to <c>onerror</c>.</summary>
    public Action<Exception>? OnError { get; set; }

    /// <summary>Called with each JSON-RPC message the server writes to stdout. Maps to <c>onmessage</c>.</summary>
    public Action<JsonElement>? OnMessage { get; set; }

    /// <summary>Child process id.</summary>
    public int ProcessId => _process?.Id ?? 0;

    /// <summary>The child's stderr, when <see cref="StdioMcpOptions.RedirectStandardError"/> is true.</summary>
    public StreamReader? StandardError =>
        _process?.StartInfo.RedirectStandardError == true ? _process.StandardError : null;

    /// <summary>
    /// Spawns the child process. Throws <see cref="MCPClientError"/> when already started. A spawn failure is reported
    /// through <see cref="OnError"/> and thrown. Maps to <c>start()</c>.
    /// </summary>
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            lock (_lifecycle)
            {
                if (_disposed)
                {
                    throw new ObjectDisposedException(nameof(StdioMcpTransport));
                }

                if (_options is null || _started)
                {
                    throw new MCPClientError("StdioMCPTransport already started.");
                }

                var process = SpawnProcess(_options);
                _process?.Dispose();
                _input = process.StandardInput.BaseStream;
                _output = process.StandardOutput.BaseStream;
                AttachProcess(process);
            }

            EnsurePump();
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            OnError?.Invoke(exception);
            return Task.FromException(exception);
        }
    }

    /// <summary>Kills the child process and raises <see cref="OnClose"/>. Maps to <c>close()</c>.</summary>
    public Task CloseAsync(CancellationToken cancellationToken = default)
    {
        Process? closing;
        lock (_lifecycle)
        {
            closing = _started ? _process : null;
            _started = false;
            _input = null;
            _output = null;

            // Kill under the lock so a concurrent StartAsync cannot dispose the handle first.
            if (closing is not null)
            {
                Kill(closing);
            }
        }

        if (closing is not null)
        {
            OnClose?.Invoke();
        }

        return Task.CompletedTask;
    }

    /// <summary>Starts <paramref name="fileName"/> and speaks MCP on its stdin and stdout.</summary>
    public static StdioMcpTransport Start(string fileName, IReadOnlyList<string>? arguments = null)
    {
        return Start(new StdioMcpOptions(fileName) { Arguments = arguments });
    }

    /// <summary>Starts the server described by <paramref name="options"/>.</summary>
    public static StdioMcpTransport Start(StdioMcpOptions options)
    {
        return new StdioMcpTransport(SpawnProcess(options));
    }

    private static Process SpawnProcess(StdioMcpOptions options)
    {
        var start = CreateStartInfo(options);
        Process? process;
        try
        {
            process = Process.Start(start);
        }
        catch (Win32Exception exception)
        {
            throw new AiSdkException(
                "Failed to start MCP process: " + exception.Message,
                exception
            );
        }

        return process ?? throw new AiSdkException("Failed to start MCP process.");
    }

    private static void Kill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill();
            }
        }
        catch (InvalidOperationException) { }
    }

    private void AttachProcess(Process process)
    {
        _process = process;
        _started = true;
        process.EnableRaisingEvents = true;
        process.Exited += (_, _) => OnProcessExited(process);
        if (process.HasExited)
        {
            OnProcessExited(process);
        }
    }

    private void OnProcessExited(Process process)
    {
        lock (_lifecycle)
        {
            if (!_started || !ReferenceEquals(_process, process))
            {
                return;
            }

            _started = false;
            _input = null;
            _output = null;
        }

        OnClose?.Invoke();
    }

    /// <summary>
    /// Builds the process start info. The environment is replaced by <see cref="StdioEnvironment.GetEnvironment"/>,
    /// so the child does not inherit every variable of this process.
    /// </summary>
    public static ProcessStartInfo CreateStartInfo(StdioMcpOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        StdioEnvironment.ValidateCommand(options.Command, options.Arguments, windows);
        var useShell = options.Shell || !string.IsNullOrEmpty(options.ShellPath);
        var start = new ProcessStartInfo
        {
            FileName = options.Command,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = options.RedirectStandardError,
            UseShellExecute = false,
            WorkingDirectory = options.WorkingDirectory ?? string.Empty,
        };
        if (useShell)
        {
            var commandLine = options.Command;
            if (options.Arguments is { Count: > 0 } shellArguments)
            {
                commandLine += " " + string.Join(" ", shellArguments);
            }

            if (windows)
            {
                start.FileName = string.IsNullOrEmpty(options.ShellPath)
                    ? System.Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe"
                    : options.ShellPath!;
                start.Arguments = "/d /s /c \"" + commandLine + "\"";
            }
            else
            {
                start.FileName = string.IsNullOrEmpty(options.ShellPath)
                    ? "/bin/sh"
                    : options.ShellPath!;
                start.Arguments =
                    "-c \"" + commandLine.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            }
        }
        else if (
            windows
            && CrossSpawn.ParseWindows(
                options.Command,
                options.Arguments,
                StdioEnvironment.GetEnvironment(options.Environment, windows),
                options.WorkingDirectory,
                File.Exists,
                System.Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe"
            )
                is { } spawn
        )
        {
            start.FileName = spawn.FileName;
            if (spawn.Arguments is not null)
            {
                start.Arguments = spawn.Arguments;
            }
            else if (options.Arguments is { Count: > 0 } exeArguments)
            {
                start.Arguments = QuoteArguments(exeArguments);
            }
        }
        else if (options.Arguments is { Count: > 0 } arguments)
        {
            start.Arguments = QuoteArguments(arguments);
        }

        start.Environment.Clear();
        foreach (var pair in StdioEnvironment.GetEnvironment(options.Environment, windows))
        {
            start.Environment[pair.Key] = pair.Value;
        }

        return start;
    }

    private static string QuoteArguments(IReadOnlyList<string> arguments)
    {
        var quoted = new string[arguments.Count];
        for (var index = 0; index < arguments.Count; index++)
        {
            quoted[index] = "\"" + arguments[index].Replace("\"", "\\\"") + "\"";
        }

        return string.Join(" ", quoted);
    }

    /// <inheritdoc />
    public bool SendsCancellationNotification => true;

    /// <inheritdoc />
    public bool DropsAbortedResponses => false;

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    ) => CallAsync(method, parameters, static _ => { }, cancellationToken);

    /// <inheritdoc />
    public int ReserveRequestId() => Interlocked.Increment(ref _id);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        int requestId,
        CancellationToken cancellationToken
    ) => CallWithIdAsync(method, parameters, requestId, cancellationToken);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        Action<int> onRequestId,
        CancellationToken cancellationToken
    )
    {
        var id = ReserveRequestId();
        onRequestId(id);
        return CallWithIdAsync(method, parameters, id, cancellationToken);
    }

    private async Task<JsonElement> CallWithIdAsync(
        string method,
        JsonElement parameters,
        int id,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        var request = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id,
            ["method"] = method,
            ["params"] = parameters.ToNode(),
        };
        var completion = new TaskCompletionSource<JsonElement>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _pending[id] = completion;
        try
        {
            // Register before the pump starts so a response already waiting in the stream is not lost.
            EnsurePump();
            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await WriteMessageAsync(request, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _gate.Release();
            }

            using (cancellationToken.Register(() => completion.TrySetCanceled(cancellationToken)))
            {
                return await completion.Task.ConfigureAwait(false);
            }
        }
        finally
        {
            _pending.TryRemove(id, out _);
        }
    }

    /// <summary>
    /// Starts the read loop once. It pushes every parsed message to <see cref="OnMessage"/> and settles the pending call
    /// that matches a response id. Maps to the <c>stdout</c> <c>data</c> handler and <c>processReadBuffer</c>.
    /// </summary>
    private void EnsurePump()
    {
        if (Volatile.Read(ref _output) is not { } output)
        {
            throw NotConnected();
        }

        lock (_lifecycle)
        {
            if (_pumpStream is not null && ReferenceEquals(_pumpStream, output))
            {
                return;
            }

            _pumpStream = output;
        }

        _ = Task.Run(() => PumpAsync(output));
    }

    private async Task PumpAsync(Stream output)
    {
        var buffer = new McpNdjson.Buffer();
        var chunk = new byte[4096];
        try
        {
            while (true)
            {
                int count;
                try
                {
                    count = await output.ReadAsync(chunk, 0, chunk.Length).ConfigureAwait(false);
                }
                catch (Exception exception)
                    when (exception is IOException or ObjectDisposedException)
                {
                    if (Volatile.Read(ref _output) is not null)
                    {
                        OnError?.Invoke(exception);
                    }

                    break;
                }

                if (count == 0)
                {
                    break;
                }

                var bytes = new byte[count];
                Array.Copy(chunk, bytes, count);
                buffer.Append(bytes);
                while (buffer.ReadLine() is { } line)
                {
                    if (line.Trim().Length == 0)
                    {
                        continue;
                    }

                    try
                    {
                        DispatchMessage(JsonRpcMessages.Parse(line));
                    }
                    catch (Exception exception) when (exception is not OutOfMemoryException)
                    {
                        OnError?.Invoke(exception);
                    }
                }
            }
        }
        finally
        {
            FailPending(new MCPClientError("MCP process closed the stream."));
        }
    }

    private void DispatchMessage(JsonElement message)
    {
        // Settle the pending call first: a throwing callback must not leave it without its response.
        try
        {
            if (
                message.TryGetProperty("id", out var responseId)
                && responseId.ValueKind == JsonValueKind.Number
                && responseId.TryGetInt32(out var number)
                && !message.TryGetProperty("method", out _)
                && _pending.TryGetValue(number, out var completion)
            )
            {
                try
                {
                    completion.TrySetResult(Unwrap(message));
                }
                catch (Exception error)
                {
                    completion.TrySetException(error);
                }
            }
        }
        finally
        {
            try
            {
                OnMessage?.Invoke(message);
            }
            catch (Exception error)
            {
                OnError?.Invoke(error);
            }
        }
    }

    private void FailPending(Exception error)
    {
        foreach (var entry in _pending)
        {
            entry.Value.TrySetException(error);
        }
    }

    /// <inheritdoc />
    public async Task NotifyAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        var notification = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["method"] = method,
            ["params"] = parameters.ToNode(),
        };
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WriteMessageAsync(notification, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Kills the child process, if one was started.</summary>
    public void Dispose()
    {
        lock (_lifecycle)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }

        CloseAsync().GetAwaiter().GetResult();
        _process?.Dispose();
        _gate.Dispose();
    }

    /// <summary>Writes one JSON-RPC message to the server's stdin. Maps to <c>send()</c>.</summary>
    public async Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WriteMessageAsync(message.ToNode()!.AsObject(), cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private static MCPClientError NotConnected() =>
        new MCPClientError("StdioClientTransport not connected");

    private async Task WriteMessageAsync(JsonObject message, CancellationToken cancellationToken)
    {
        var input = Volatile.Read(ref _input) ?? throw NotConnected();
        try
        {
            using var document = JsonStrings.ParseDocument(message.StringifyJson());
            await McpNdjson
                .WriteAsync(input, document.RootElement, cancellationToken)
                .ConfigureAwait(false);
            await input.FlushAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (IOException exception)
        {
            OnError?.Invoke(exception);
            throw;
        }
    }

    internal static JsonElement Unwrap(JsonElement root)
    {
        if (root.TryGetProperty("error", out _))
        {
            throw CreateError(root);
        }

        if (!root.TryGetProperty("result", out var result))
        {
            throw new MCPClientError("MCP response did not include a result.");
        }

        return result.Clone();
    }

    internal static MCPClientError CreateError(
        JsonElement root,
        int? statusCode = null,
        string? url = null,
        string? responseBody = null
    )
    {
        var error = root.GetProperty("error");
        var message =
            error.ValueKind == JsonValueKind.Object && error.TryGetProperty("message", out var text)
                ? text.GetStringValue()
                : error.ToString();
        int? code =
            error.ValueKind == JsonValueKind.Object
            && error.TryGetProperty("code", out var codeElement)
            && codeElement.TryGetInt32(out var value)
                ? value
                : null;
        JsonElement? data =
            error.ValueKind == JsonValueKind.Object
            && error.TryGetProperty("data", out var dataElement)
                ? dataElement.Clone()
                : null;
        return new MCPClientError(
            message ?? "MCP call failed.",
            code: code,
            statusCode: statusCode,
            url: url,
            responseBody: responseBody,
            data: data,
            cause: new JsonRpcErrorCause(error.Clone())
        );
    }
}
