// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
using System.Diagnostics;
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
    /// A result with <c>isError</c> is a successful call and is not retried. Maps to <c>maxRetries</c>. Default 0.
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

    /// <summary>Client capabilities to advertise during initialization, such as <see cref="McpApps.ClientCapabilities"/>. Maps to <c>capabilities</c>.</summary>
    public McpClientCapabilities? Capabilities { get; set; }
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
public sealed class McpClient
{
    /// <summary>Latest MCP protocol version. Maps to <c>LATEST_PROTOCOL_VERSION</c>.</summary>
    public const string LatestProtocolVersion = "2026-07-28";

    /// <summary>Latest legacy MCP protocol version. Maps to <c>LATEST_LEGACY_PROTOCOL_VERSION</c>.</summary>
    public const string LatestLegacyProtocolVersion = "2025-11-25";

    private const int DefaultMaxToolCallRetries = 0;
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
    private readonly int _maxRetries;
    private bool _isModern;
    private string _protocolVersion = LatestLegacyProtocolVersion;
    private JsonElement _serverCapabilities = JsonDocument.Parse("{}").RootElement.Clone();
    private McpConfiguration _serverInfo = new(string.Empty, string.Empty);
    private McpInitializeResult? _initializeResult;
    private string? _serverInstructions;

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
        CancellationToken cancellationToken = default
    )
    {
        AssertToolsCapability();
        var tools = new List<Tool>();
        var items = new List<JsonElement>();
        string? cursor = null;
        do
        {
            var request = new JsonObject();
            if (cursor is not null)
            {
                request["cursor"] = cursor;
            }

            using var requestParameters = JsonDocument.Parse(request.ToJsonString());
            var listed = await RequestAsync(
                    "tools/list",
                    requestParameters.RootElement,
                    cancellationToken
                )
                .ConfigureAwait(false);
            if (
                listed.TryGetProperty("tools", out var page)
                && page.ValueKind == JsonValueKind.Array
            )
            {
                items.AddRange(page.EnumerateArray().Select(item => item.Clone()));
            }

            cursor =
                listed.TryGetProperty("nextCursor", out var next)
                && next.ValueKind == JsonValueKind.String
                    ? next.GetString()
                    : null;
        } while (cursor is not null);

        foreach (var item in items)
        {
            var name = item.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? "tool"
                : "tool";
            var description = item.TryGetProperty("description", out var descriptionElement)
                ? descriptionElement.GetString()
                : null;
            var schema = item.TryGetProperty("inputSchema", out var schemaElement)
                ? schemaElement.GetRawText()
                : "{}";
            var toolName = name;
            JsonNode? outputSchema = null;
            if (schemas is not null)
            {
                if (!schemas.TryGetValue(name, out var toolSchema))
                {
                    continue;
                }

                schema = toolSchema.InputSchema;
                outputSchema = toolSchema.OutputSchema is null
                    ? null
                    : JsonNode.Parse(toolSchema.OutputSchema);
            }

            var tool = Tool.Function(toolName, description, schema, (arguments, token) =>
                CallToolAsync(toolName, arguments, outputSchema, token)
            );
            if (outputSchema is not null)
            {
                using var outputDocument = JsonDocument.Parse(outputSchema.ToJsonString());
                tool.OutputSchema = outputDocument.RootElement.Clone();
            }

            tool.ToModelOutput = McpToModelOutput;
            tool.Metadata = CreateToolMetadata(item, ClientName);
            tools.Add(tool);
        }

        return tools;
    }

    private Task<JsonElement> RequestEventAsync(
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

        using var document = JsonDocument.Parse((parameters ?? []).ToJsonString());
        return RequestAsync(method, document.RootElement, cancellationToken);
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
        using var parameters = JsonDocument.Parse(init.ToJsonString());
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

    private JsonObject CreateClientInfo() =>
        new() { ["name"] = ClientName, ["version"] = DefaultClientVersion };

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
                ? versions.EnumerateArray().Select(v => v.GetString()).ToList()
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

        var protocolVersion = version.GetString()!;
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
                ? titleElement.GetString()
                : null;
        configuration = new McpConfiguration(name.GetString()!, version.GetString()!, title);
        return true;
    }

    private static string? ReadInstructions(JsonElement result) =>
        result.TryGetProperty("instructions", out var instructions)
        && instructions.ValueKind == JsonValueKind.String
            ? instructions.GetString()
            : null;

    private void SetTransportProtocolVersion(string version)
    {
        if (_transport is IMcpProtocolVersionDiscoveryTransport versioned)
        {
            versioned.SetProtocolVersion(version);
        }
    }

    /// <summary>Sends one request. A modern server gets the protocol metadata and must answer with a <c>resultType</c>.</summary>
    private async Task<JsonElement> RequestAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        if (!_isModern)
        {
            return await _transport
                .CallAsync(method, parameters, cancellationToken)
                .ConfigureAwait(false);
        }

        var prepared = JsonNode.Parse(parameters.GetRawText()) as JsonObject ?? new JsonObject();
        var meta = prepared["_meta"] as JsonObject ?? new JsonObject();
        meta["io.modelcontextprotocol/protocolVersion"] = _protocolVersion;
        meta["io.modelcontextprotocol/clientCapabilities"] = _options.Capabilities?.ToJson()
            ?? new JsonObject();
        meta["io.modelcontextprotocol/clientInfo"] = CreateClientInfo();
        prepared["_meta"] = meta;
        using var document = JsonDocument.Parse(prepared.ToJsonString());
        var result = await _transport
            .CallAsync(method, document.RootElement, cancellationToken)
            .ConfigureAwait(false);
        if (
            result.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("resultType", out var resultType)
            || resultType.ValueKind == JsonValueKind.Null
        )
        {
            throw new MCPClientError("Modern MCP result is missing resultType");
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
            error => Task.FromResult(IsRetryableMcpToolCallError(error)),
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
    public async Task<JsonElement> CallToolAsync(
        string name,
        JsonElement? arguments = null,
        CancellationToken cancellationToken = default
    )
    {
        var parameters = new JsonObject
        {
            ["name"] = name,
            ["arguments"] = arguments is { } value
                ? JsonNode.Parse(value.GetRawText())
                : new JsonObject(),
        };
        using var document = JsonDocument.Parse(parameters.ToJsonString());
        var result = await CallToolWithRetryAsync(
                () => RequestAsync("tools/call", document.RootElement, cancellationToken),
                cancellationToken
            )
            .ConfigureAwait(false);
        return CallToolResults.Normalize(result);
    }

    /// <summary>Calls <c>resources/read</c>. Maps to <c>readResource</c>.</summary>
    public async Task<McpReadResourceResult> ReadResourceAsync(
        string uri,
        CancellationToken cancellationToken = default
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/read",
                new JsonObject { ["uri"] = uri },
                cancellationToken
            )
            .ConfigureAwait(false);
        return McpReadResourceResult.FromJson(result);
    }

    /// <summary>Calls <c>resources/list</c>. Maps to <c>listResources</c>.</summary>
    public async Task<McpListResourcesResult> ListResourcesAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/list",
                CursorParameters(cursor),
                cancellationToken
            )
            .ConfigureAwait(false);
        return McpListResourcesResult.FromJson(result);
    }

    /// <summary>Calls <c>resources/templates/list</c>. Maps to <c>listResourceTemplates</c>.</summary>
    public async Task<McpListResourceTemplatesResult> ListResourceTemplatesAsync(
        CancellationToken cancellationToken = default
    )
    {
        AssertCapability("resources", "resources");
        var result = await RequestObjectAsync(
                "resources/templates/list",
                new JsonObject(),
                cancellationToken
            )
            .ConfigureAwait(false);
        return McpListResourceTemplatesResult.FromJson(result);
    }

    /// <summary>Calls <c>prompts/list</c>. Maps to <c>listPrompts</c>.</summary>
    public async Task<McpListPromptsResult> ListPromptsAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default
    )
    {
        AssertCapability("prompts", "prompts");
        var result = await RequestObjectAsync(
                "prompts/list",
                CursorParameters(cursor),
                cancellationToken
            )
            .ConfigureAwait(false);
        return McpListPromptsResult.FromJson(result);
    }

    /// <summary>Calls <c>prompts/get</c>. Maps to <c>getPrompt</c>.</summary>
    public async Task<McpGetPromptResult> GetPromptAsync(
        string name,
        IReadOnlyDictionary<string, JsonElement>? arguments = null,
        CancellationToken cancellationToken = default
    )
    {
        AssertCapability("prompts", "prompts");
        var parameters = new JsonObject { ["name"] = name };
        if (arguments is not null)
        {
            var values = new JsonObject();
            foreach (var pair in arguments)
            {
                values[pair.Key] = JsonNode.Parse(pair.Value.GetRawText());
            }

            parameters["arguments"] = values;
        }

        var result = await RequestObjectAsync("prompts/get", parameters, cancellationToken)
            .ConfigureAwait(false);
        return McpGetPromptResult.FromJson(result);
    }

    /// <summary>Calls <c>completion/complete</c>. Maps to <c>complete</c>.</summary>
    public async Task<McpCompleteResult> CompleteAsync(
        McpCompleteParams parameters,
        CancellationToken cancellationToken = default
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
                cancellationToken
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
        CancellationToken cancellationToken
    )
    {
        using var document = JsonDocument.Parse(parameters.ToJsonString());
        return await RequestAsync(method, document.RootElement, cancellationToken)
            .ConfigureAwait(false);
    }

    private void AssertCapability(string capability, string label)
    {
        if (_initializeResult is not null && !_serverCapabilities.TryGetProperty(capability, out _))
        {
            throw new MCPClientError($"Server does not support {label}");
        }
    }

    private static IReadOnlyDictionary<string, JsonElement> CreateToolMetadata(
        JsonElement definition,
        string clientName
    )
    {
        var tool = new McpTool(
            definition.TryGetProperty("name", out var nameElement)
            && nameElement.ValueKind == JsonValueKind.String
                ? nameElement.GetString()!
                : "tool"
        )
        {
            Meta = McpApps.ToDictionary(definition, "_meta"),
        };
        string? annotationsTitle = null;
        JsonElement? annotations = null;
        if (
            definition.TryGetProperty("annotations", out var annotationsElement)
            && annotationsElement.ValueKind == JsonValueKind.Object
        )
        {
            annotations = annotationsElement;
            if (
                annotationsElement.TryGetProperty("title", out var at)
                && at.ValueKind == JsonValueKind.String
            )
            {
                annotationsTitle = at.GetString();
            }
        }

        var title =
            definition.TryGetProperty("title", out var titleElement)
            && titleElement.ValueKind == JsonValueKind.String
                ? titleElement.GetString()
                : annotationsTitle;
        var metadata = new JsonObject { ["clientName"] = clientName, ["toolName"] = tool.Name };
        if (title is not null)
        {
            metadata["title"] = title;
        }

        if (annotations is { } annotationValues)
        {
            var picked = new JsonObject();
            foreach (
                var key in new[]
                {
                    "title",
                    "readOnlyHint",
                    "destructiveHint",
                    "idempotentHint",
                    "openWorldHint",
                }
            )
            {
                if (
                    annotationValues.TryGetProperty(key, out var value)
                    && value.ValueKind != JsonValueKind.Null
                )
                {
                    picked[key] = JsonNode.Parse(value.GetRawText());
                }
            }

            metadata["annotations"] = picked;
        }

        var appMeta = McpApps.GetMcpAppToolMeta(tool);
        if (appMeta?.ResourceUri is not null)
        {
            var app = appMeta.ToJson();
            app["mimeType"] = McpApps.MimeType;
            metadata["app"] = app;
        }

        using var metadataDocument = JsonDocument.Parse(metadata.ToJsonString());
        return McpApps.ToDictionary(metadataDocument.RootElement);
    }

    private async Task<string> CallToolAsync(
        string name,
        JsonElement arguments,
        JsonNode? outputSchema,
        CancellationToken cancellationToken
    )
    {
        var normalized = await CallToolAsync(name, arguments, cancellationToken)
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
            versions = supported.EnumerateArray().Select(v => v.GetString()!).ToList();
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
                    && type.GetString() == "text"
                )
                {
                    if (
                        !part.TryGetProperty("text", out var text)
                        || text.ValueKind != JsonValueKind.String
                    )
                    {
                        break;
                    }

                    var parsed = JsonParsing.SafeParse(text.GetString()!, outputSchema);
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

    /// <summary>Converts a tool output to the result sent to the model. Maps to <c>mcpToModelOutput</c>.</summary>
    private static ToolModelOutput McpToModelOutput(ToolModelOutputCall call)
    {
        var json = call.Output switch
        {
            null => "null",
            string text => text,
            JsonElement element => element.GetRawText(),
            var other => JsonSerializer.Serialize(other),
        };
        if (string.IsNullOrWhiteSpace(json))
        {
            json = "null";
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException) when (call.Output is string plain)
        {
            // A wrapper that returns a plain string, not JSON text, returns a string upstream.
            return new TextToolModelOutput(plain);
        }

        using var parsed = document;
        var root = document.RootElement;

        // The output is JSON text, so a JSON string is a string output upstream.
        if (root.ValueKind == JsonValueKind.String)
        {
            return new TextToolModelOutput(root.GetString()!);
        }

        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.Array
        )
        {
            return new JsonToolModelOutput(root.Clone());
        }

        var parts = new List<ToolModelContentPart>();
        foreach (var part in content.EnumerateArray())
        {
            JsonElement type = default;
            var hasType =
                part.ValueKind == JsonValueKind.Object
                && part.TryGetProperty("type", out type)
                && type.ValueKind == JsonValueKind.String;
            if (
                part.ValueKind == JsonValueKind.Object
                && hasType
                && type.GetString() == "text"
                && part.TryGetProperty("text", out var textValue)
                && textValue.ValueKind == JsonValueKind.String
            )
            {
                parts.Add(new ToolModelContentPart("text", textValue.GetString()!));
            }
            else if (
                part.ValueKind == JsonValueKind.Object
                && hasType
                && type.GetString() == "image"
                && part.TryGetProperty("data", out var data)
                && data.ValueKind == JsonValueKind.String
                && part.TryGetProperty("mimeType", out var mimeType)
                && mimeType.ValueKind == JsonValueKind.String
            )
            {
                parts.Add(new FileToolModelContentPart(mimeType.GetString()!, data.GetString()!));
            }
            else
            {
                parts.Add(new ToolModelContentPart("text", part.GetRawText()));
            }
        }

        return new ContentToolModelOutput(parts);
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
public sealed class StdioMcpTransport : IMcpNotificationTransport, IDisposable
{
    private readonly StdioMcpOptions? _options;
    private Process? _process;
    private readonly object _lifecycle = new();
    private Stream? _input;
    private Stream? _output;
    private bool _started;
    private bool _disposed;
    private readonly McpNdjson.Buffer _buffer = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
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

    /// <summary>Child process id.</summary>
    public int ProcessId => _process?.Id ?? 0;

    /// <summary>The child's stderr, when <see cref="StdioMcpOptions.RedirectStandardError"/> is true.</summary>
    public StreamReader? StandardError =>
        _process?.StartInfo.RedirectStandardError == true ? _process.StandardError : null;

    /// <summary>
    /// Spawns the child process. Throws <see cref="MCPClientError"/> when already started. A spawn failure is reported
    /// through <see cref="OnError"/> and thrown. Maps to <c>start()</c>.
    /// </summary>
    public Task StartAsync()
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
                _buffer.Clear();
                AttachProcess(process);
            }

            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            OnError?.Invoke(exception);
            return Task.FromException(exception);
        }
    }

    /// <summary>Kills the child process and raises <see cref="OnClose"/>. Maps to <c>close()</c>.</summary>
    public Task CloseAsync()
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
    public async Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        var id = Interlocked.Increment(ref _id);
        var request = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id,
            ["method"] = method,
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
        };
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WriteMessageAsync(request, cancellationToken).ConfigureAwait(false);

            // Servers may send notifications and requests before the response, so skip other messages.
            while (true)
            {
                var line = await ReadLineAsync(cancellationToken).ConfigureAwait(false)
                    ?? throw new MCPClientError("MCP process closed the stream.");
                if (line.Trim().Length == 0)
                {
                    continue;
                }

                var message = JsonRpcMessages.Parse(line);
                if (
                    message.TryGetProperty("id", out var responseId)
                    && responseId.ValueKind == JsonValueKind.Number
                    && responseId.GetInt32() == id
                    && !message.TryGetProperty("method", out _)
                )
                {
                    return Unwrap(message);
                }
            }
        }
        finally
        {
            _gate.Release();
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
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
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

    private static MCPClientError NotConnected() =>
        new MCPClientError("StdioClientTransport not connected");

    private async Task WriteMessageAsync(JsonObject message, CancellationToken cancellationToken)
    {
        var input = Volatile.Read(ref _input) ?? throw NotConnected();
        try
        {
            using var document = JsonDocument.Parse(message.ToJsonString());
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
                ? text.GetString()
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

    private async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        var chunk = new byte[4096];
        while (true)
        {
            if (_buffer.ReadLine() is { } line)
            {
                return line;
            }

            var output = Volatile.Read(ref _output) ?? throw NotConnected();
            var count = await output
                .ReadAsync(chunk, 0, chunk.Length, cancellationToken)
                .ConfigureAwait(false);
            if (count == 0)
            {
                return null;
            }

            var bytes = new byte[count];
            Array.Copy(chunk, bytes, count);
            _buffer.Append(bytes);
        }
    }
}

/// <summary>MCP over Streamable HTTP. Posts JSON-RPC and accepts a JSON body or an SSE <c>data:</c> payload.</summary>
public sealed class HttpMcpTransport
    : IMcpProtocolVersionDiscoveryTransport,
        IMcpNotificationTransport
{
    private static readonly HashSet<string> McpNameParamMethods =
    [
        "tools/call",
        "prompts/get",
        "events/subscribe",
        "events/unsubscribe",
        "events/poll",
        "events/stream",
    ];

    private readonly HttpClient _httpClient;
    private readonly Uri _endpoint;
    private readonly OAuthRecovery? _oauth;
    private int _id;

    /// <summary>Creates a transport that posts to <paramref name="endpoint"/>.</summary>
    /// <param name="httpClient">Client that sends the requests.</param>
    /// <param name="endpoint">MCP endpoint.</param>
    /// <param name="authProvider">
    /// OAuth provider. When it is set, requests carry its access token, and a <c>401</c> response starts the OAuth flow once and
    /// retries the request. A flow that ends in a redirect throws <see cref="UnauthorizedError"/>.
    /// </param>
    public HttpMcpTransport(
        HttpClient httpClient,
        Uri endpoint,
        IOAuthClientProvider? authProvider = null
    )
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
        _oauth =
            authProvider == null ? null : new OAuthRecovery(_httpClient, _endpoint, authProvider);
    }

    private static Dictionary<string, string> GetStandardRequestHeaders(
        string method,
        JsonElement parameters
    )
    {
        var headers = new Dictionary<string, string> { ["Mcp-Method"] = method };
        string? name = null;
        if (parameters.ValueKind == JsonValueKind.Object)
        {
            var key =
                method == "resources/read" ? "uri"
                : McpNameParamMethods.Contains(method) ? "name"
                : null;
            if (
                key is not null
                && parameters.TryGetProperty(key, out var value)
                && value.ValueKind == JsonValueKind.String
            )
            {
                name = value.GetString();
            }
        }

        if (name is not null)
        {
            headers["Mcp-Name"] = McpToolHeaders.EncodeValue(name);
        }

        return headers;
    }

    internal Uri Endpoint => _endpoint;

    private bool IsModernProtocol =>
        (ProtocolVersion ?? McpClient.LatestProtocolVersion) == McpClient.LatestProtocolVersion;

    /// <inheritdoc />
    public bool SupportsProtocolVersionDiscovery => true;

    /// <inheritdoc />
    public bool WaitsForProtocolVersionDiscovery => true;

    /// <inheritdoc />
    public string? ProtocolVersion { get; set; } = McpClient.LatestLegacyProtocolVersion;

    /// <inheritdoc />
    public void SetProtocolVersion(string version) => ProtocolVersion = version;

    /// <inheritdoc />
    public async Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        var id = Interlocked.Increment(ref _id);
        var request = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id,
            ["method"] = method,
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
        };
        using var response = await PostAsync(
                request.ToJsonString(),
                cancellationToken,
                IsModernProtocol ? GetStandardRequestHeaders(method, parameters) : null
            )
            .ConfigureAwait(false);
        var isEventStream =
            response.IsSuccessStatusCode
            && response.Content.Headers.ContentType?.MediaType?.IndexOf(
                "event-stream",
                StringComparison.OrdinalIgnoreCase
            ) >= 0;
        if (isEventStream)
        {
            // Servers may keep the stream open and send notifications first, so read events until the response for this id.
            using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            // Upstream creates the MCP `EventSourceParserStream` without a limit (listed as future work in vercel/ai#25463).
            await foreach (
                var data in SseParser
                    .ReadDataAsync(stream, cancellationToken, int.MaxValue)
                    .ConfigureAwait(false)
            )
            {
                // The SSE reader now dispatches an empty `data:` event, which is a keep-alive here, not a message.
                if (data.Length == 0)
                {
                    continue;
                }

                using var sseEvent = JsonDocument.Parse(data);
                var root = sseEvent.RootElement;
                if (
                    root.ValueKind == JsonValueKind.Object
                    && root.TryGetProperty("id", out var responseId)
                    && responseId.ValueKind == JsonValueKind.Number
                    && responseId.TryGetInt32(out var responseNumber)
                    && responseNumber == id
                    && !root.TryGetProperty("method", out _)
                )
                {
                    return StdioMcpTransport.Unwrap(root);
                }
            }

            throw new MCPClientError(
                "MCP HTTP stream ended without a response.",
                url: _endpoint.ToString()
            );
        }

        var body = await CancellableReads
            .ReadAsStringAsync(response.Content, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            if (TryParseJsonRpcError(body, out var jsonRpcError))
            {
                using (jsonRpcError)
                {
                    throw StdioMcpTransport.CreateError(
                        jsonRpcError.RootElement,
                        (int)response.StatusCode,
                        _endpoint.AbsoluteUri,
                        body
                    );
                }
            }

            throw new MCPClientError(
                "MCP HTTP call failed with status " + (int)response.StatusCode + ".",
                statusCode: (int)response.StatusCode,
                url: _endpoint.ToString(),
                responseBody: body
            );
        }

        using var document = JsonDocument.Parse(body);
        return StdioMcpTransport.Unwrap(document.RootElement);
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
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
        };
        using var response = await PostAsync(notification.ToJsonString(), cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var body = await CancellableReads
                .ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            throw new MCPClientError(
                "MCP HTTP notification failed with status " + (int)response.StatusCode + ".",
                statusCode: (int)response.StatusCode,
                url: _endpoint.ToString(),
                responseBody: body
            );
        }
    }

    private async Task<HttpResponseMessage> PostAsync(
        string json,
        CancellationToken cancellationToken,
        Dictionary<string, string>? standardHeaders = null
    )
    {
        for (var triedAuth = false; ; triedAuth = true)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            message.Headers.Accept.ParseAdd("application/json");
            message.Headers.Accept.ParseAdd("text/event-stream");
            message.Headers.TryAddWithoutValidation(
                "mcp-protocol-version",
                ProtocolVersion ?? McpClient.LatestLegacyProtocolVersion
            );
            if (standardHeaders is not null)
            {
                foreach (var header in standardHeaders)
                {
                    message.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            if (_oauth != null)
            {
                await _oauth.ApplyAuthorizationAsync(message).ConfigureAwait(false);
            }

            var response = await _httpClient
                .SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
            if (
                response.StatusCode != System.Net.HttpStatusCode.Unauthorized
                || _oauth == null
                || triedAuth
            )
            {
                return response;
            }

            var challenge = OAuth.ExtractWWWAuthenticateParams(response);
            response.Dispose();
            if (
                await _oauth.AuthorizeOnceAsync(challenge, cancellationToken).ConfigureAwait(false)
                != AuthResult.Authorized
            )
            {
                throw new UnauthorizedError();
            }
        }
    }

    private static bool TryParseJsonRpcError(string body, out JsonDocument document)
    {
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            document = null!;
            return false;
        }

        if (
            document.RootElement.ValueKind == JsonValueKind.Object
            && document.RootElement.TryGetProperty("error", out _)
        )
        {
            return true;
        }

        document.Dispose();
        return false;
    }
}
