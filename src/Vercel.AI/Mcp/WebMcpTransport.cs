// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>Behavior hints of a WebMCP tool. Maps to the <c>annotations</c> of <c>WebMCPTool</c>.</summary>
public sealed class WebMcpToolAnnotations
{
    /// <summary>True when the tool does not modify its environment.</summary>
    public bool? ReadOnlyHint { get; set; }

    /// <summary>True when the tool returns content that an attacker can influence.</summary>
    public bool? UntrustedContentHint { get; set; }

    /// <summary>True when calling the tool has consequences.</summary>
    public bool? ConsequentialHint { get; set; }

    /// <summary>True when the tool is meant for debugging.</summary>
    public bool? Debugging { get; set; }

    internal JsonObject ToJson()
    {
        var result = new JsonObject();
        if (ReadOnlyHint is { } readOnly)
        {
            result["readOnlyHint"] = readOnly;
        }

        if (UntrustedContentHint is { } untrusted)
        {
            result["untrustedContentHint"] = untrusted;
        }

        if (ConsequentialHint is { } consequential)
        {
            result["consequentialHint"] = consequential;
        }

        if (Debugging is { } debugging)
        {
            result["debugging"] = debugging;
        }

        return result;
    }
}

/// <summary>A tool returned by WebMCP's <c>ModelContext.getTools()</c>. Maps to <c>WebMCPTool</c>.</summary>
public sealed class WebMcpTool
{
    /// <summary>The tool name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The tool title.</summary>
    public string? Title { get; set; }

    /// <summary>The tool description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>The JSON Schema of the tool input. Maps to <c>inputSchema</c>.</summary>
    public JsonElement? InputSchema { get; set; }

    /// <summary>The JSON Schema of the tool output. Maps to <c>outputSchema</c>.</summary>
    public JsonElement? OutputSchema { get; set; }

    /// <summary>The origin that registered the tool.</summary>
    public string Origin { get; set; } = string.Empty;

    /// <summary>Opaque owner handle. It is passed back to the model context without inspecting it. Compared by reference.</summary>
    public object? Source { get; set; }

    /// <summary>
    /// Legacy owner handle used by older browser implementations. Compared by reference.
    /// TODO: Remove this property and its fallback once Chrome 160 is out of Canary.
    /// </summary>
    public object? Window { get; set; }

    /// <summary>The behavior hints of the tool. Maps to <c>annotations</c>.</summary>
    public WebMcpToolAnnotations? Annotations { get; set; }
}

/// <summary>
/// The consumer methods of <c>document.modelContext</c>. An application-provided browser bridge can implement the same interface
/// on a backend. Maps to <c>WebMCPModelContext</c>.
/// </summary>
public interface IWebMcpModelContext
{
    /// <summary>Lists the registered tools. <paramref name="fromOrigins"/> adds origins to discover. Maps to <c>getTools</c>.</summary>
    Task<IReadOnlyList<WebMcpTool>> GetToolsAsync(
        IReadOnlyList<string>? fromOrigins = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Runs <paramref name="tool"/> and returns its JSON-serialized result. Maps to <c>executeTool</c>.</summary>
    Task<string> ExecuteToolAsync(
        WebMcpTool tool,
        JsonElement? inputObject = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// An error with a DOM-style <see cref="Name"/>, as a browser bridge reports it. The transport turns an <c>OperationError</c> into a tool result
/// with <c>isError</c>. It covers upstream's <c>error.name</c> check, which has no equivalent on a .NET exception.
/// </summary>
public sealed class WebMcpException : Exception
{
    /// <summary>The name of the error, such as <c>OperationError</c> or <c>NotAllowedError</c>.</summary>
    public const string OperationError = "OperationError";

    /// <summary>Creates the error.</summary>
    public WebMcpException(string name, string message)
        : base(message)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The name of the error.</summary>
    public string Name { get; }
}

/// <summary>
/// Adapts WebMCP tools to the MCP client without a network MCP server. Pass <c>document.modelContext</c> through a browser bridge.
/// Tool lists are snapshots; list tools again after a WebMCP <c>toolchange</c> event. Maps to <c>WebMCPTransport</c>.
/// </summary>
/// <remarks>See <see href="https://webmachinelearning.github.io/webmcp/"/>.</remarks>
public sealed class WebMcpTransport : IMcpLifecycleTransport, IMcpServerRequestTransport
{
    private const int MaxToolRegistrationsPerOrigin = 1024;
    private const int MaxToolNameLength = 64;

    private static readonly object s_noOwner = new();

    private readonly IWebMcpModelContext _modelContext;
    private readonly IReadOnlyList<string>? _fromOrigins;
    private readonly object _gate = new();
    private CancellationTokenSource? _controller;
    private Dictionary<string, WebMcpTool> _tools = new(StringComparer.Ordinal);

    // Reserve aliases without retaining removed descriptors. Bound history per
    // origin and never recycle names with possible approvals or pending calls.
    private readonly Dictionary<(string Origin, string Name), Dictionary<object, string>> _aliases =
        new();
    private readonly HashSet<string> _reservedNames = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _registrationCounts = new(StringComparer.Ordinal);
    private bool _hasListedTools;
    private int _id;

    /// <summary>Creates the transport.</summary>
    /// <param name="modelContext">Provides WebMCP's <c>getTools</c> and <c>executeTool</c>.</param>
    /// <param name="fromOrigins">
    /// Additional origins to discover. Browser permissions still apply. When nonempty, all tool names include a stable origin namespace.
    /// </param>
    public WebMcpTransport(
        IWebMcpModelContext modelContext,
        IReadOnlyList<string>? fromOrigins = null
    )
    {
        _modelContext = modelContext ?? throw new ArgumentNullException(nameof(modelContext));
        _fromOrigins = fromOrigins?.ToArray();
    }

    /// <inheritdoc />
    public Action<JsonElement>? OnMessage { get; set; }

    /// <inheritdoc />
    public Action<Exception>? OnError { get; set; }

    /// <summary>Called when the transport closes. Maps to <c>onclose</c>.</summary>
    public Action? OnClose { get; set; }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (_controller is not null)
            {
                throw new MCPClientError("WebMCP transport already started");
            }

            _controller = new CancellationTokenSource();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        var message = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = Interlocked.Increment(ref _id),
            ["method"] = method,
        };
        if (parameters.ValueKind != JsonValueKind.Undefined)
        {
            message["params"] = parameters.ToNode();
        }

        using var document = JsonStrings.ParseDocument(message.StringifyJson());
        var response = await SendCoreAsync(document.RootElement, cancellationToken)
            .ConfigureAwait(false);
        return response is { } value ? StdioMcpTransport.Unwrap(value) : default;
    }

    /// <inheritdoc />
    public async Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
    {
        await SendCoreAsync(message, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task CloseAsync(CancellationToken cancellationToken = default)
    {
        CancellationTokenSource? controller;
        lock (_gate)
        {
            controller = _controller;
            if (controller is null)
            {
                return Task.CompletedTask;
            }

            // Invalidate the session under the lock. A listing that is still running compares its session
            // before it commits, so it cannot repopulate the state of a closed session. Cancel outside the lock.
            _controller = null;
            _tools = new Dictionary<string, WebMcpTool>(StringComparer.Ordinal);
            _aliases.Clear();
            _reservedNames.Clear();
            _registrationCounts.Clear();
            _hasListedTools = false;
        }

        try
        {
            controller.Cancel();
        }
        finally
        {
            controller.Dispose();
        }

        OnClose?.Invoke();
        return Task.CompletedTask;
    }

    private static string GetErrorMessage(Exception error) =>
        error is WebMcpException { Message.Length: 0 } named ? named.Name
        : error.Message is { Length: > 0 } text ? text
        : error.GetType().Name;

    private static string OriginPrefix(string origin)
    {
        // Keep the full origin digest ahead of the truncated display name so
        // discovery order or a crafted tool name cannot claim another origin.
        using var sha = SHA256.Create();
        var digest = sha.ComputeHash(Encoding.UTF8.GetBytes(origin));
        var hash = Convert.ToBase64String(digest).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        return "webmcp_" + hash + "_";
    }

    private async Task<JsonElement?> SendCoreAsync(
        JsonElement message,
        CancellationToken cancellationToken
    )
    {
        // WebMCP has no initialization notification or server-to-client requests.
        if (
            message.ValueKind != JsonValueKind.Object
            || !message.TryGetProperty("method", out var methodElement)
            || !message.TryGetProperty("id", out var id)
        )
        {
            lock (_gate)
            {
                if (_controller is null)
                {
                    throw new MCPClientError("WebMCP transport is not started");
                }
            }

            return null;
        }

        CancellationTokenSource linked;
        CancellationTokenSource session;
        lock (_gate)
        {
            if (_controller is null)
            {
                throw new MCPClientError("WebMCP transport is not started");
            }

            // Link under the lock so a concurrent CloseAsync cannot dispose the source first.
            // The request keeps this session, so a restart cannot make it commit into the new one.
            session = _controller;
            linked = CancellationTokenSource.CreateLinkedTokenSource(
                _controller.Token,
                cancellationToken
            );
        }

        using var linkedScope = linked;
        var signal = linked.Token;
        signal.ThrowIfCancellationRequested();

        var request = new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id.ToNode() };
        try
        {
            var result = await HandleRequestAsync(
                    methodElement.GetStringValue() ?? string.Empty,
                    message.TryGetProperty("params", out var parameters) ? parameters : default,
                    session,
                    signal
                )
                .ConfigureAwait(false);
            signal.ThrowIfCancellationRequested();
            request["result"] = result;
        }
        catch (Exception error) when (!signal.IsCancellationRequested)
        {
            var failure = new JsonObject
            {
                ["code"] = error is MCPClientError { Code: { } code } ? code : -32603,
                ["message"] = JsonStrings.Node(GetErrorMessage(error)),
            };
            if (error is not MCPClientError)
            {
                failure["data"] = new JsonObject
                {
                    ["name"] = JsonStrings.Node(
                        error is WebMcpException named ? named.Name : error.GetType().Name
                    ),
                };
            }

            request["error"] = failure;
        }

        using var responseDocument = JsonStrings.ParseDocument(request.StringifyJson());
        var response = responseDocument.RootElement.Clone();
        OnMessage?.Invoke(response);
        return response;
    }

    private async Task<JsonNode> HandleRequestAsync(
        string method,
        JsonElement parameters,
        CancellationTokenSource session,
        CancellationToken signal
    )
    {
        switch (method)
        {
            case "initialize":
                return new JsonObject
                {
                    ["protocolVersion"] = McpClient.LatestLegacyProtocolVersion,
                    ["capabilities"] = new JsonObject { ["tools"] = new JsonObject() },
                    ["serverInfo"] = new JsonObject
                    {
                        ["name"] = "webmcp",
                        ["version"] = AiSdkVersion.Version,
                    },
                };
            case "ping":
                return new JsonObject();
            case "tools/list":
                return await ListToolsAsync(session, signal).ConfigureAwait(false);
            case "tools/call":
                return await CallToolAsync(parameters, session, signal).ConfigureAwait(false);
            default:
                throw new MCPClientError("Unsupported WebMCP method: " + method, code: -32601);
        }
    }

    private async Task<JsonNode> CallToolAsync(
        JsonElement parameters,
        CancellationTokenSource session,
        CancellationToken signal
    )
    {
        string? name = null;
        JsonElement args = default;
        var valid =
            parameters.ValueKind == JsonValueKind.Object
            && parameters.TryGetProperty("name", out var nameElement)
            && nameElement.ValueKind == JsonValueKind.String
            && (name = nameElement.GetStringValue()) is not null;
        if (valid)
        {
            if (!parameters.TryGetProperty("arguments", out args))
            {
                args = default;
            }

            valid = args.ValueKind is JsonValueKind.Undefined or JsonValueKind.Object;
        }

        if (!valid)
        {
            throw new MCPClientError("Invalid WebMCP tool call", code: -32602);
        }

        bool listed;
        lock (_gate)
        {
            listed = _hasListedTools;
        }

        if (!listed)
        {
            await ListToolsAsync(session, signal).ConfigureAwait(false);
        }

        WebMcpTool? tool;
        lock (_gate)
        {
            _tools.TryGetValue(name!, out tool);
        }

        if (tool is null)
        {
            throw new MCPClientError("Unknown WebMCP tool: " + name, code: -32602);
        }

        JsonElement input;
        if (args.ValueKind == JsonValueKind.Object)
        {
            input = args.Clone();
        }
        else
        {
            using var empty = JsonDocument.Parse("{}");
            input = empty.RootElement.Clone();
        }

        string text;
        try
        {
            text = await _modelContext.ExecuteToolAsync(tool, input, signal).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            signal.ThrowIfCancellationRequested();

            // The spec uses OperationError for rejected callbacks and results
            // that cannot be serialized. Other DOMExceptions are platform errors.
            if (error is WebMcpException { Name: WebMcpException.OperationError } operation)
            {
                return new JsonObject
                {
                    ["content"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["type"] = "text",
                            ["text"] = JsonStrings.Node(
                                operation.Message.Length > 0 ? operation.Message : operation.Name
                            ),
                        },
                    },
                    ["isError"] = true,
                };
            }

            throw;
        }

        JsonElement value;
        try
        {
            value = SecureJson.ParseEnvelope(text);
        }
        catch (JsonException)
        {
            // Parser diagnostics contain the raw result, which may include fields
            // the application's output schema would remove before model use.
            throw new MCPClientError("Invalid JSON returned by WebMCP tool", code: -32603);
        }

        return new JsonObject
        {
            ["content"] = new JsonArray
            {
                new JsonObject
                {
                    ["type"] = "text",
                    ["text"] = JsonStrings.Node(
                        value.ValueKind == JsonValueKind.String ? value.GetStringValue() : text
                    ),
                },
            },
            ["structuredContent"] = value.ToNode(),
        };
    }

    private async Task<JsonNode> ListToolsAsync(
        CancellationTokenSource session,
        CancellationToken signal
    )
    {
        var registered = await _modelContext
            .GetToolsAsync(_fromOrigins, signal)
            .ConfigureAwait(false);
        signal.ThrowIfCancellationRequested();
        var originPrefixes = new Dictionary<string, string>(StringComparer.Ordinal);
        if (_fromOrigins is { Count: > 0 })
        {
            foreach (var origin in registered.Select(tool => tool.Origin).Distinct())
            {
                originPrefixes[origin] = OriginPrefix(origin);
            }
        }

        signal.ThrowIfCancellationRequested();

        var availableTools = new Dictionary<string, WebMcpTool>(StringComparer.Ordinal);
        var tools = new JsonArray();
        lock (_gate)
        {
            // A CloseAsync that ran meanwhile cleared the state. Do not repopulate it.
            if (!ReferenceEquals(_controller, session))
            {
                throw new OperationCanceledException(signal);
            }

            foreach (var tool in registered)
            {
                var key = (tool.Origin, tool.Name);
                var owner = tool.Source ?? tool.Window ?? s_noOwner;
                _aliases.TryGetValue(key, out var owners);
                string? name = null;
                owners?.TryGetValue(owner, out name);
                if (name is null)
                {
                    _registrationCounts.TryGetValue(tool.Origin, out var count);
                    if (count >= MaxToolRegistrationsPerOrigin)
                    {
                        continue;
                    }

                    var baseName =
                        (originPrefixes.TryGetValue(tool.Origin, out var prefix) ? prefix : "")
                        + tool.Name;
                    name = Slice(baseName, MaxToolNameLength);
                    var suffix = 2;
                    while (_reservedNames.Contains(name))
                    {
                        var ending = "_" + suffix++;
                        name = Slice(baseName, MaxToolNameLength - ending.Length) + ending;
                    }

                    if (owners is null)
                    {
                        owners = new Dictionary<object, string>(ReferenceComparer.Instance);
                        _aliases[key] = owners;
                    }

                    owners[owner] = name;
                    _reservedNames.Add(name);
                    _registrationCounts[tool.Origin] = count + 1;
                }

                availableTools[name] = tool;
                tools.Add(ToDefinition(name, tool));
            }

            _tools = availableTools;
            _hasListedTools = true;
        }

        return new JsonObject { ["tools"] = tools };
    }

    private static JsonObject ToDefinition(string name, WebMcpTool tool)
    {
        var definition = new JsonObject { ["name"] = name };
        if (tool.Title is not null)
        {
            definition["title"] = JsonStrings.Node(tool.Title);
        }

        definition["description"] = JsonStrings.Node(tool.Description);
        definition["inputSchema"] = tool.InputSchema
            is { ValueKind: not JsonValueKind.Undefined } input
            ? input.ToNode()
            : new JsonObject { ["type"] = "object", ["properties"] = new JsonObject() };
        if (tool.OutputSchema is { ValueKind: not JsonValueKind.Undefined } output)
        {
            definition["outputSchema"] = output.ToNode();
        }

        if (tool.Annotations is { } annotations)
        {
            var hints = new JsonObject();
            if (annotations.ReadOnlyHint is { } readOnly)
            {
                hints["readOnlyHint"] = readOnly;
            }

            definition["annotations"] = hints;
        }

        definition["_meta"] = new JsonObject
        {
            ["ai-sdk.dev/webmcp"] = new JsonObject
            {
                ["name"] = tool.Name,
                ["origin"] = tool.Origin,
                ["annotations"] = tool.Annotations?.ToJson() ?? new JsonObject(),
            },
        };
        return definition;
    }

    // JavaScript's String.slice counts UTF-16 code units, like .NET's Substring.
    private static string Slice(string value, int length) =>
        value.Length <= length ? value : value.Substring(0, length);

    private sealed class ReferenceComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceComparer Instance = new();

        public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);

        public int GetHashCode(object obj) =>
            System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
    }
}
