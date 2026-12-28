// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>Where an MCP App tool is visible. Maps to <c>MCPAppToolVisibility</c>.</summary>
public enum McpAppToolVisibility
{
    /// <summary>The model can call the tool.</summary>
    Model,

    /// <summary>The rendered app can call the tool.</summary>
    App,
}

/// <summary>A tool definition from <c>tools/list</c>. Maps to <c>MCPTool</c>.</summary>
public sealed class McpTool
{
    /// <summary>Creates a tool definition.</summary>
    public McpTool(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The tool name.</summary>
    public string Name { get; }

    /// <summary>The tool title.</summary>
    public string? Title { get; set; }

    /// <summary>The tool description.</summary>
    public string? Description { get; set; }

    /// <summary>The JSON Schema of the tool input. Maps to <c>inputSchema</c>. Default <c>{ "type": "object" }</c>.</summary>
    public JsonElement InputSchema { get; set; } = DefaultInputSchema.Clone();

    /// <summary>The JSON Schema of the tool output, if the server declares one. Maps to <c>outputSchema</c>.</summary>
    public JsonElement? OutputSchema { get; set; }

    /// <summary>The behavior hints of the tool. Maps to <c>annotations</c>.</summary>
    public McpToolAnnotations? Annotations { get; set; }

    /// <summary>The <c>_meta</c> of the tool. Maps to <c>_meta</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Meta { get; set; }

#pragma warning disable RS0030 // An SDK constant.
    private static readonly JsonElement DefaultInputSchema = JsonDocument
        .Parse("{\"type\":\"object\"}")
#pragma warning restore RS0030
        .RootElement.Clone();

    /// <summary>
    /// Validates a tool definition, as upstream's <c>ListToolsResultSchema</c> does.
    /// Throws <see cref="FormatException"/> when the definition is malformed.
    /// </summary>
    internal static McpTool FromJson(JsonElement definition)
    {
        if (definition.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("Tool definition must be an object.");
        }

        var name = RequiredString(definition, "name");
        if (
            !definition.TryGetProperty("inputSchema", out var inputSchema)
            || inputSchema.ValueKind != JsonValueKind.Object
        )
        {
            throw new FormatException("Tool inputSchema must be an object.");
        }

        if (
            definition.TryGetProperty("outputSchema", out var declaredOutputSchema)
            && declaredOutputSchema.ValueKind is not (JsonValueKind.Object or JsonValueKind.Null)
        )
        {
            throw new FormatException("Tool outputSchema must be an object.");
        }

        var tool = new McpTool(name)
        {
            Title = OptionalString(definition, "title"),
            Description = OptionalString(definition, "description"),
            InputSchema = inputSchema.Clone(),
            OutputSchema =
                definition.TryGetProperty("outputSchema", out var outputSchema)
                && outputSchema.ValueKind == JsonValueKind.Object
                    ? outputSchema.Clone()
                    : null,
            Annotations = McpToolAnnotations.FromJson(definition),
            Meta = McpApps.ToDictionary(definition, "_meta"),
        };
        return tool;
    }

    internal JsonObject ToJson()
    {
        var result = new JsonObject { ["name"] = Name };
        if (Title is not null)
        {
            result["title"] = Title;
        }

        if (Description is not null)
        {
            result["description"] = Description;
        }

        result["inputSchema"] = InputSchema.ToNode();
        if (OutputSchema is { } outputSchema)
        {
            result["outputSchema"] = outputSchema.ToNode();
        }

        if (Annotations is not null)
        {
            result["annotations"] = Annotations.ToJson();
        }

        if (Meta is not null)
        {
            var meta = new JsonObject();
            foreach (var pair in Meta)
            {
                meta[pair.Key] = pair.Value.ToNode();
            }

            result["_meta"] = meta;
        }

        return result;
    }

    internal static string? OptionalString(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : throw new FormatException("Tool " + name + " must be a string.");
    }

    private static string RequiredString(JsonElement parent, string name) =>
        OptionalString(parent, name) ?? throw new FormatException("Tool " + name + " is required.");
}

/// <summary>Behavior hints of an MCP tool. Maps to the <c>annotations</c> of <c>MCPTool</c>.</summary>
public sealed class McpToolAnnotations
{
    /// <summary>A human-readable title.</summary>
    public string? Title { get; set; }

    /// <summary>True when the tool does not modify its environment.</summary>
    public bool? ReadOnlyHint { get; set; }

    /// <summary>True when the tool may perform destructive updates.</summary>
    public bool? DestructiveHint { get; set; }

    /// <summary>True when repeated calls with the same arguments have no additional effect.</summary>
    public bool? IdempotentHint { get; set; }

    /// <summary>True when the tool may interact with an open world of external entities.</summary>
    public bool? OpenWorldHint { get; set; }

    internal static McpToolAnnotations? FromJson(JsonElement definition)
    {
        if (
            !definition.TryGetProperty("annotations", out var value)
            || value.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("Tool annotations must be an object.");
        }

        return new McpToolAnnotations
        {
            Title = McpTool.OptionalString(value, "title"),
            ReadOnlyHint = Hint(value, "readOnlyHint"),
            DestructiveHint = Hint(value, "destructiveHint"),
            IdempotentHint = Hint(value, "idempotentHint"),
            OpenWorldHint = Hint(value, "openWorldHint"),
        };
    }

    internal JsonObject ToJson()
    {
        var result = new JsonObject();
        if (Title is not null)
        {
            result["title"] = Title;
        }

        if (ReadOnlyHint is { } readOnly)
        {
            result["readOnlyHint"] = readOnly;
        }

        if (DestructiveHint is { } destructive)
        {
            result["destructiveHint"] = destructive;
        }

        if (IdempotentHint is { } idempotent)
        {
            result["idempotentHint"] = idempotent;
        }

        if (OpenWorldHint is { } openWorld)
        {
            result["openWorldHint"] = openWorld;
        }

        return result;
    }

    private static bool? Hint(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : throw new FormatException("Tool annotation " + name + " must be a boolean.");
    }
}

/// <summary>A page of tool definitions. Maps to <c>ListToolsResult</c>.</summary>
public sealed class McpListToolsResult
{
    /// <summary>Creates a result.</summary>
    public McpListToolsResult(IReadOnlyList<McpTool> tools, string? nextCursor = null)
    {
        Tools = tools ?? throw new ArgumentNullException(nameof(tools));
        NextCursor = nextCursor;
    }

    /// <summary>The tool definitions.</summary>
    public IReadOnlyList<McpTool> Tools { get; }

    /// <summary>The cursor of the next page, if any.</summary>
    public string? NextCursor { get; }

    /// <summary>Parses and validates a <c>tools/list</c> result, or a cached copy of one from <see cref="ToJson"/>.</summary>
    public static McpListToolsResult FromJson(JsonElement result)
    {
        try
        {
            if (
                result.ValueKind != JsonValueKind.Object
                || !result.TryGetProperty("tools", out var items)
                || items.ValueKind != JsonValueKind.Array
            )
            {
                throw new FormatException("tools must be an array.");
            }

            var tools = items.EnumerateArray().Select(McpTool.FromJson).ToList();
            return new McpListToolsResult(tools, McpTool.OptionalString(result, "nextCursor"));
        }
        catch (FormatException error)
        {
            throw new MCPClientError("Invalid MCP tool definitions", cause: error);
        }
    }

    /// <summary>Serializes the definitions, so they can be cached and restored with <see cref="FromJson"/>.</summary>
    public string ToJson()
    {
        var tools = new JsonArray();
        foreach (var tool in Tools)
        {
            tools.Add(tool.ToJson());
        }

        var result = new JsonObject { ["tools"] = tools };
        if (NextCursor is not null)
        {
            result["nextCursor"] = NextCursor;
        }

        return result.StringifyJson();
    }
}

/// <summary>Client capabilities to advertise to the server. Maps to <c>ClientCapabilities</c>.</summary>
public sealed class McpClientCapabilities
{
    /// <summary>The capability extensions, keyed by extension name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Extensions { get; set; }

    /// <summary>Advertises that the client handles <c>elicitation/create</c> requests. Maps to <c>elicitation</c>.</summary>
    public McpElicitationCapability? Elicitation { get; set; }

    internal JsonObject ToJson()
    {
        var result = new JsonObject();
        if (Elicitation is not null)
        {
            var elicitation = new JsonObject();
            if (Elicitation.ApplyDefaults is { } applyDefaults)
            {
                elicitation["applyDefaults"] = applyDefaults;
            }

            result["elicitation"] = elicitation;
        }

        if (Extensions is not null)
        {
            var extensions = new JsonObject();
            foreach (var pair in Extensions)
            {
                extensions[pair.Key] = pair.Value.ToNode();
            }

            result["extensions"] = extensions;
        }

        return result;
    }
}

/// <summary>Normalized <c>_meta.ui</c> metadata from an MCP tool definition. Maps to <c>MCPAppToolMeta</c>.</summary>
public sealed class McpAppToolMeta
{
    /// <summary>The <c>ui://</c> URI of the app resource.</summary>
    public string? ResourceUri { get; set; }

    /// <summary>Where the tool is visible.</summary>
    public IReadOnlyList<McpAppToolVisibility>? Visibility { get; set; }

    /// <summary>The other keys of <c>_meta.ui</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    internal JsonObject ToJson()
    {
        var result = new JsonObject();
        if (AdditionalProperties is not null)
        {
            foreach (var pair in AdditionalProperties)
            {
                result[pair.Key] = pair.Value.ToNode();
            }
        }

        if (ResourceUri is not null)
        {
            result["resourceUri"] = ResourceUri;
        }

        if (Visibility is not null)
        {
            var visibility = new JsonArray();
            foreach (var value in Visibility)
            {
                visibility.Add(value == McpAppToolVisibility.Model ? "model" : "app");
            }

            result["visibility"] = visibility;
        }

        return result;
    }
}

/// <summary>Content security policy metadata requested by an MCP App resource. Maps to <c>MCPAppResourceCSP</c>.</summary>
public sealed class McpAppResourceCsp
{
    /// <summary>Domains the app may connect to.</summary>
    public IReadOnlyList<string>? ConnectDomains { get; set; }

    /// <summary>Domains the app may load resources from.</summary>
    public IReadOnlyList<string>? ResourceDomains { get; set; }

    /// <summary>Domains the app may embed frames from.</summary>
    public IReadOnlyList<string>? FrameDomains { get; set; }

    /// <summary>Domains allowed as the base URI.</summary>
    public IReadOnlyList<string>? BaseUriDomains { get; set; }

    /// <summary>The unknown keys, which pass through.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    internal JsonObject ToJson()
    {
        var result = new JsonObject();
        if (AdditionalProperties is not null)
        {
            foreach (var pair in AdditionalProperties)
            {
                result[pair.Key] = pair.Value.ToNode();
            }
        }

        AddDomains(result, "connectDomains", ConnectDomains);
        AddDomains(result, "resourceDomains", ResourceDomains);
        AddDomains(result, "frameDomains", FrameDomains);
        AddDomains(result, "baseUriDomains", BaseUriDomains);
        return result;
    }

    private static void AddDomains(JsonObject result, string name, IReadOnlyList<string>? domains)
    {
        if (domains is null)
        {
            return;
        }

        var array = new JsonArray();
        foreach (var domain in domains)
        {
            array.Add(domain);
        }

        result[name] = array;
    }
}

/// <summary>Host rendering metadata from an MCP App resource. Maps to <c>MCPAppResourceMeta</c>.</summary>
public sealed class McpAppResourceMeta
{
    /// <summary>Whether the host should draw a border.</summary>
    public bool? PrefersBorder { get; set; }

    /// <summary>The content security policy.</summary>
    public McpAppResourceCsp? Csp { get; set; }

    /// <summary>The requested permissions.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Permissions { get; set; }

    /// <summary>The unknown keys, which pass through.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>HTML and metadata needed by a host to render an MCP App. Maps to <c>MCPAppResource</c>.</summary>
public sealed class McpAppResource
{
    /// <summary>Creates a resource.</summary>
    public McpAppResource(string uri, string html, McpAppResourceMeta? meta = null)
    {
        Uri = uri;
        Html = html;
        Meta = meta;
    }

    /// <summary>The resource URI.</summary>
    public string Uri { get; }

    /// <summary>The MIME type, always <see cref="McpApps.MimeType"/>.</summary>
    public string MimeType => McpApps.MimeType;

    /// <summary>The HTML of the app.</summary>
    public string Html { get; }

    /// <summary>The rendering metadata.</summary>
    public McpAppResourceMeta? Meta { get; }
}

/// <summary>One entry of the <c>contents</c> of a <c>resources/read</c> result. Maps to the resource contents of <c>ReadResourceResult</c>.</summary>
public sealed class McpResourceContents
{
    /// <summary>Creates resource contents.</summary>
    public McpResourceContents(string uri)
    {
        Uri = uri ?? throw new ArgumentNullException(nameof(uri));
    }

    /// <summary>The URI of the resource.</summary>
    public string Uri { get; }

    /// <summary>The MIME type, if known.</summary>
    public string? MimeType { get; set; }

    /// <summary>The text of a text resource.</summary>
    public string? Text { get; set; }

    /// <summary>The base64 data of a blob resource.</summary>
    public string? Blob { get; set; }

    /// <summary>The <c>_meta</c> of the resource.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Meta { get; set; }
}

/// <summary>The result of <c>resources/read</c>. Maps to <c>ReadResourceResult</c>.</summary>
public sealed class McpReadResourceResult
{
    /// <summary>Creates a result.</summary>
    public McpReadResourceResult(IReadOnlyList<McpResourceContents> contents)
    {
        Contents = contents ?? throw new ArgumentNullException(nameof(contents));
    }

    /// <summary>The contents.</summary>
    public IReadOnlyList<McpResourceContents> Contents { get; }

    internal static McpReadResourceResult FromJson(JsonElement result)
    {
        var contents = new List<McpResourceContents>();
        if (
            result.ValueKind == JsonValueKind.Object
            && result.TryGetProperty("contents", out var items)
            && items.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in items.EnumerateArray())
            {
                if (
                    item.ValueKind != JsonValueKind.Object
                    || !item.TryGetProperty("uri", out var uri)
                    || uri.ValueKind != JsonValueKind.String
                )
                {
                    throw new MCPClientError("Invalid resources/read result: content without uri");
                }

                contents.Add(
                    new McpResourceContents(uri.GetStringValue()!)
                    {
                        MimeType = GetString(item, "mimeType"),
                        Text = GetString(item, "text"),
                        Blob = GetString(item, "blob"),
                        Meta = McpApps.ToDictionary(item, "_meta"),
                    }
                );
            }
        }
        else
        {
            throw new MCPClientError("Invalid resources/read result: contents must be an array");
        }

        return new McpReadResourceResult(contents);
    }

    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
}

/// <summary>Helpers for MCP Apps. Maps to <c>mcp-apps.ts</c>.</summary>
public static class McpApps
{
    /// <summary>MCP capability extension name used by hosts that can render MCP Apps. Maps to <c>MCP_APP_EXTENSION_NAME</c>.</summary>
    public const string ExtensionName = "io.modelcontextprotocol/ui";

    /// <summary>MIME type for HTML resources that are meant to be rendered as MCP Apps. Maps to <c>MCP_APP_MIME_TYPE</c>.</summary>
    public const string MimeType = "text/html;profile=mcp-app";

    /// <summary>
    /// Deprecated flat metadata key for app resource URIs. Hosts still check it for compatibility with older MCP Apps servers.
    /// Maps to <c>MCP_APP_LEGACY_RESOURCE_URI_META_KEY</c>.
    /// </summary>
    public const string LegacyResourceUriMetaKey = "ui/resourceUri";

    /// <summary>Client capabilities to pass to <see cref="McpClientOptions.Capabilities"/> when the host supports MCP Apps. Maps to <c>mcpAppClientCapabilities</c>.</summary>
    public static McpClientCapabilities ClientCapabilities =>
        new()
        {
            Extensions = new Dictionary<string, JsonElement>
            {
                [ExtensionName] = Parse("{\"mimeTypes\":[\"" + MimeType + "\"]}"),
            },
        };

    /// <summary>Reads and validates MCP Apps metadata from a tool definition. Maps to <c>getMCPAppToolMeta</c>.</summary>
    public static McpAppToolMeta? GetMcpAppToolMeta(McpTool tool)
    {
        if (tool is null)
        {
            throw new ArgumentNullException(nameof(tool));
        }

        JsonElement? uiMeta = null;
        if (
            tool.Meta is not null
            && tool.Meta.TryGetValue("ui", out var ui)
            && ui.ValueKind == JsonValueKind.Object
        )
        {
            uiMeta = ui;
        }

        JsonElement? resourceUri = null;
        if (uiMeta is { } uiObject && uiObject.TryGetProperty("resourceUri", out var uiUri))
        {
            resourceUri = uiUri;
        }
        else if (
            tool.Meta is not null
            && tool.Meta.TryGetValue(LegacyResourceUriMetaKey, out var legacy)
        )
        {
            resourceUri = legacy;
        }

        // Upstream's `??` also falls through when resourceUri is null.
        if (resourceUri is { ValueKind: JsonValueKind.Null })
        {
            resourceUri =
                tool.Meta is not null
                && tool.Meta.TryGetValue(LegacyResourceUriMetaKey, out var fallback)
                && fallback.ValueKind != JsonValueKind.Null
                    ? fallback
                    : null;
        }

        IReadOnlyList<McpAppToolVisibility>? visibility = null;
        if (
            uiMeta is { } visibilityHolder
            && visibilityHolder.TryGetProperty("visibility", out var rawVisibility)
            && rawVisibility.ValueKind == JsonValueKind.Array
        )
        {
            visibility = rawVisibility
                .EnumerateArray()
                .Select(v => v.ValueKind == JsonValueKind.String ? v.GetStringValue() : null)
                .Where(v => v is "model" or "app")
                .Select(v => v == "model" ? McpAppToolVisibility.Model : McpAppToolVisibility.App)
                .ToList();
        }

        string? uri = null;
        if (resourceUri is { } value)
        {
            if (
                value.ValueKind != JsonValueKind.String
                || !value.GetStringValue()!.StartsWith("ui://", StringComparison.Ordinal)
            )
            {
                throw new MCPClientError("Invalid MCP App resource URI: " + value.StringifyJson());
            }

            uri = value.GetStringValue();
        }
        else if (uiMeta is null)
        {
            return null;
        }

        Dictionary<string, JsonElement>? additional = null;
        if (uiMeta is { } source)
        {
            additional = [];
            foreach (var property in source.EnumerateObject())
            {
                if (property.Name is "resourceUri" or "visibility")
                {
                    continue;
                }

                additional[property.Name] = property.Value.Clone();
            }
        }

        return new McpAppToolMeta
        {
            ResourceUri = uri,
            Visibility = visibility,
            AdditionalProperties = additional,
        };
    }

    /// <summary>Returns the <c>ui://</c> app resource URI attached to a tool, if present. Maps to <c>getMCPAppResourceUri</c>.</summary>
    public static string? GetMcpAppResourceUri(McpTool tool) =>
        GetMcpAppToolMeta(tool)?.ResourceUri;

    /// <summary>Checks whether a tool has an MCP App resource attached. Maps to <c>isMCPAppTool</c>.</summary>
    public static bool IsMcpAppTool(McpTool tool) => GetMcpAppResourceUri(tool) is not null;

    /// <summary>Splits tool definitions into model-visible tools and app-visible tools. Maps to <c>splitMCPAppTools</c>.</summary>
    public static (McpListToolsResult ModelVisible, McpListToolsResult AppVisible) SplitMcpAppTools(
        McpListToolsResult definitions
    )
    {
        if (definitions is null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        var modelVisible = new List<McpTool>();
        var appVisible = new List<McpTool>();
        foreach (var tool in definitions.Tools)
        {
            var visibility = GetMcpAppToolMeta(tool)?.Visibility;

            // Tools without app visibility metadata remain model-visible.
            if (visibility is null || visibility.Contains(McpAppToolVisibility.Model))
            {
                modelVisible.Add(tool);
            }

            if (visibility is not null && visibility.Contains(McpAppToolVisibility.App))
            {
                appVisible.Add(tool);
            }
        }

        return (
            new McpListToolsResult(modelVisible, definitions.NextCursor),
            new McpListToolsResult(appVisible, definitions.NextCursor)
        );
    }

    /// <summary>Returns the unique MCP App resource URIs referenced by tool definitions. Maps to <c>getMCPAppResourceUris</c>.</summary>
    public static IReadOnlyList<string> GetMcpAppResourceUris(McpListToolsResult definitions)
    {
        if (definitions is null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        var uris = new List<string>();
        foreach (var tool in definitions.Tools)
        {
            var uri = GetMcpAppResourceUri(tool);
            if (uri is not null && !uris.Contains(uri))
            {
                uris.Add(uri);
            }
        }

        return uris;
    }

    /// <summary>Extracts app HTML and rendering metadata from a <c>resources/read</c> result. Maps to <c>getMCPAppResourceFromReadResult</c>.</summary>
    public static McpAppResource GetMcpAppResourceFromReadResult(
        string uri,
        McpReadResourceResult resource
    )
    {
        if (resource is null)
        {
            throw new ArgumentNullException(nameof(resource));
        }

        var content = resource.Contents.FirstOrDefault(c => c.Uri == uri);
        if (content is null)
        {
            throw new MCPClientError("MCP App resource not found in read result: " + uri);
        }

        if (content.MimeType != MimeType)
        {
            throw new MCPClientError("Unsupported MCP App resource MIME type: " + content.MimeType);
        }

        string? html = null;
        if (content.Text is not null)
        {
            html = content.Text;
        }
        else if (content.Blob is not null)
        {
            try
            {
                html = new UTF8Encoding(false).GetString(Convert.FromBase64String(content.Blob));
            }
            catch (FormatException error)
            {
                throw new MCPClientError(
                    "Invalid base64 blob in MCP App resource: " + uri,
                    cause: error
                );
            }
        }

        if (html is null)
        {
            throw new MCPClientError("Unsupported MCP App resource content format: " + uri);
        }

        return new McpAppResource(uri, html, GetResourceUiMeta(content.Meta));
    }

    /// <summary>Reads a <c>ui://</c> resource from an MCP server and normalizes it for rendering. Maps to <c>readMCPAppResource</c>.</summary>
    public static async Task<McpAppResource> ReadMcpAppResourceAsync(
        McpClient client,
        string uri,
        CancellationToken cancellationToken = default
    )
    {
        if (client is null)
        {
            throw new ArgumentNullException(nameof(client));
        }

        if (!uri.StartsWith("ui://", StringComparison.Ordinal))
        {
            throw new MCPClientError("Unsupported MCP App resource URI: " + uri);
        }

        return GetMcpAppResourceFromReadResult(
            uri,
            await client.ReadResourceAsync(uri, cancellationToken).ConfigureAwait(false)
        );
    }

    internal static IReadOnlyDictionary<string, JsonElement>? ToDictionary(
        JsonElement parent,
        string name
    ) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Object
            ? ToDictionary(value)
            : null;

    internal static Dictionary<string, JsonElement> ToDictionary(JsonElement value)
    {
        var result = new Dictionary<string, JsonElement>();
        foreach (var property in value.EnumerateObject())
        {
            result[property.Name] = property.Value.Clone();
        }

        return result;
    }

    private static McpAppResourceMeta? GetResourceUiMeta(
        IReadOnlyDictionary<string, JsonElement>? meta
    )
    {
        if (
            meta is null
            || !meta.TryGetValue("ui", out var ui)
            || ui.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        var result = new McpAppResourceMeta();
        var additional = new Dictionary<string, JsonElement>();
        foreach (var property in ui.EnumerateObject())
        {
            var value = property.Value;
            switch (property.Name)
            {
                // A malformed known field is dropped instead of failing the whole parse.
                case "prefersBorder":
                    if (value.ValueKind is JsonValueKind.True or JsonValueKind.False)
                    {
                        result.PrefersBorder = value.GetBoolean();
                    }

                    break;
                case "csp":
                    if (value.ValueKind == JsonValueKind.Object)
                    {
                        result.Csp = GetCsp(value);
                    }

                    break;
                case "permissions":
                    if (value.ValueKind == JsonValueKind.Object)
                    {
                        result.Permissions = ToDictionary(value);
                    }

                    break;
                default:
                    additional[property.Name] = value.Clone();
                    break;
            }
        }

        result.AdditionalProperties = additional;
        return result;
    }

    private static McpAppResourceCsp GetCsp(JsonElement value)
    {
        var csp = new McpAppResourceCsp();
        var additional = new Dictionary<string, JsonElement>();
        foreach (var property in value.EnumerateObject())
        {
            switch (property.Name)
            {
                case "connectDomains":
                    csp.ConnectDomains = StringArray(property.Value);
                    break;
                case "resourceDomains":
                    csp.ResourceDomains = StringArray(property.Value);
                    break;
                case "frameDomains":
                    csp.FrameDomains = StringArray(property.Value);
                    break;
                case "baseUriDomains":
                    csp.BaseUriDomains = StringArray(property.Value);
                    break;
                default:
                    additional[property.Name] = property.Value.Clone();
                    break;
            }
        }

        csp.AdditionalProperties = additional;
        return csp;
    }

    // Keeps the string elements and drops the field when the value is not an array.
    private static IReadOnlyList<string>? StringArray(JsonElement value) =>
        value.ValueKind == JsonValueKind.Array
            ? value
                .EnumerateArray()
                .Where(v => v.ValueKind == JsonValueKind.String)
                .Select(v => v.GetStringValue()!)
                .ToList()
            : null;

    private static JsonElement Parse(string json)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }
}
