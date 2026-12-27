// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Arguments of <see cref="GoogleTools.GoogleSearch"/>. Maps to <c>GoogleSearchToolArgs</c>.</summary>
public sealed class GoogleSearchOptions
{
    /// <summary>Search types to enable, such as web and image search. A JSON object such as <c>{"webSearch":{}}</c>.</summary>
    public JsonObject? SearchTypes { get; init; }

    /// <summary>Restricts results to a time range. A JSON object with <c>startTime</c> and <c>endTime</c>.</summary>
    public JsonObject? TimeRangeFilter { get; init; }
}

/// <summary>Arguments of <see cref="GoogleTools.FileSearch"/>. Maps to <c>GoogleFileSearchToolArgs</c>.</summary>
public sealed class GoogleFileSearchOptions
{
    /// <summary>Creates the arguments.</summary>
    public GoogleFileSearchOptions(IReadOnlyList<string> fileSearchStoreNames)
    {
        FileSearchStoreNames = fileSearchStoreNames
            ?? throw new ArgumentNullException(nameof(fileSearchStoreNames));
    }

    /// <summary>Names of the file search stores to retrieve from, such as <c>fileSearchStores/my-store-123</c>.</summary>
    public IReadOnlyList<string> FileSearchStoreNames { get; }

    /// <summary>Number of retrieval chunks to return.</summary>
    public int? TopK { get; init; }

    /// <summary>Filter expression for the retrieved documents. See https://google.aip.dev/160.</summary>
    public string? MetadataFilter { get; init; }
}

/// <summary>Arguments of <see cref="GoogleTools.VertexRagStore"/>.</summary>
public sealed class GoogleVertexRagStoreOptions
{
    /// <summary>Creates the arguments.</summary>
    public GoogleVertexRagStoreOptions(string ragCorpus)
    {
        RagCorpus = ragCorpus ?? throw new ArgumentNullException(nameof(ragCorpus));
    }

    /// <summary>The RAG corpus resource name.</summary>
    public string RagCorpus { get; }

    /// <summary>Number of results to retrieve.</summary>
    public int? TopK { get; init; }
}

/// <summary>Arguments of <see cref="GoogleTools.McpServer"/>.</summary>
public sealed class GoogleMcpServerOptions
{
    /// <summary>Name of the MCP server.</summary>
    public string? Name { get; init; }

    /// <summary>URL of the MCP server.</summary>
    public string? Url { get; init; }

    /// <summary>Headers sent to the server. They carry credentials.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Tools the model may call.</summary>
    public IReadOnlyList<string>? AllowedTools { get; init; }
}

/// <summary>
/// Factories for the Google provider-defined tools. Each returns a <see cref="Tool"/> that Google runs. Maps to <c>googleTools</c>.
/// The <c>name</c> is the name the model and the results use. It defaults to the tool's wire name.
/// </summary>
public static class GoogleTools
{
    /// <summary>The <c>google.google_search</c> tool. Maps to <c>googleSearch</c>.</summary>
    public static Tool GoogleSearch(
        GoogleSearchOptions? options = null,
        string name = "google_search"
    )
    {
        return Tool.ProviderExecuted(
            "google.google_search",
            name,
            Args(
                ("searchTypes", options?.SearchTypes?.DeepClone()),
                ("timeRangeFilter", options?.TimeRangeFilter?.DeepClone())
            ),
            QueriesInputSchema
        );
    }

    /// <summary>The <c>google.enterprise_web_search</c> tool. Only available on Vertex AI. Maps to <c>enterpriseWebSearch</c>.</summary>
    public static Tool EnterpriseWebSearch(string name = "enterprise_web_search")
    {
        return Tool.ProviderExecuted("google.enterprise_web_search", name, Args());
    }

    /// <summary>The <c>google.google_maps</c> tool. Maps to <c>googleMaps</c>.</summary>
    public static Tool GoogleMaps(string name = "google_maps")
    {
        return Tool.ProviderExecuted("google.google_maps", name, Args(), QueriesInputSchema);
    }

    /// <summary>The <c>google.url_context</c> tool. Maps to <c>urlContext</c>.</summary>
    public static Tool UrlContext(string name = "url_context")
    {
        return Tool.ProviderExecuted("google.url_context", name, Args(), UrlsInputSchema);
    }

    /// <summary>The <c>google.file_search</c> tool. Maps to <c>fileSearch</c>.</summary>
    public static Tool FileSearch(GoogleFileSearchOptions options, string name = "file_search")
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var stores = new JsonArray();
        foreach (var store in options.FileSearchStoreNames)
        {
            stores.Add(JsonValue.Create(store));
        }

        return Tool.ProviderExecuted(
            "google.file_search",
            name,
            Args(
                ("fileSearchStoreNames", stores),
                ("topK", options.TopK is { } topK ? JsonValue.Create(topK) : null),
                (
                    "metadataFilter",
                    options.MetadataFilter != null ? JsonValue.Create(options.MetadataFilter) : null
                )
            ),
            LooseInputSchema
        );
    }

    /// <summary>The <c>google.code_execution</c> tool. Maps to <c>codeExecution</c>.</summary>
    public static Tool CodeExecution(string name = "code_execution")
    {
        return Tool.ProviderExecuted("google.code_execution", name, Args());
    }

    /// <summary>The <c>google.vertex_rag_store</c> tool. Maps to <c>vertexRagStore</c>.</summary>
    public static Tool VertexRagStore(
        GoogleVertexRagStoreOptions options,
        string name = "vertex_rag_store"
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return Tool.ProviderExecuted(
            "google.vertex_rag_store",
            name,
            Args(
                ("ragCorpus", JsonValue.Create(options.RagCorpus)),
                ("topK", options.TopK is { } topK ? JsonValue.Create(topK) : null)
            )
        );
    }

    /// <summary>The <c>google.mcp_server</c> tool. Only available with <c>Interactions(...)</c>. Maps to <c>mcpServer</c>.</summary>
    public static Tool McpServer(GoogleMcpServerOptions? options = null, string name = "mcp_server")
    {
        JsonNode? headers = null;
        if (options?.Headers is { } map)
        {
            var obj = new JsonObject();
            foreach (var pair in map)
            {
                obj[pair.Key] = JsonValue.Create(pair.Value);
            }

            headers = obj;
        }

        JsonNode? allowed = null;
        if (options?.AllowedTools is { } list)
        {
            var array = new JsonArray();
            foreach (var item in list)
            {
                array.Add(JsonValue.Create(item));
            }

            allowed = array;
        }

        var tool = Tool.ProviderExecuted(
            "google.mcp_server",
            name,
            Args(
                ("name", options?.Name != null ? JsonValue.Create(options.Name) : null),
                ("url", options?.Url != null ? JsonValue.Create(options.Url) : null),
                ("headers", headers),
                ("allowedTools", allowed)
            ),
            LooseInputSchema
        );
        tool.RedactArgs = toolArgs =>
            RedactGoogleToolCredentials.RedactGoogleToolArgs("google.mcp_server", toolArgs);
        return tool;
    }

    // Maps to `z.looseObject({})`: the model-supplied arguments are kept.
    private static readonly JsonElement LooseInputSchema = Schema(
        """{"type":"object","additionalProperties":true}"""
    );

    // Maps to `z.looseObject({ queries: z.array(z.string()).optional() })`.
    private static readonly JsonElement QueriesInputSchema = Schema(
        """{"type":"object","properties":{"queries":{"type":"array","items":{"type":"string"}}},"additionalProperties":true}"""
    );

    // Maps to `z.looseObject({ urls: z.array(z.string()).optional() })`.
    private static readonly JsonElement UrlsInputSchema = Schema(
        """{"type":"object","properties":{"urls":{"type":"array","items":{"type":"string"}}},"additionalProperties":true}"""
    );

    private static JsonElement Schema(string json)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>The JSON object of the arguments that are set.</summary>
    internal static JsonElement Args(params (string Name, JsonNode? Value)[] fields)
    {
        var args = new JsonObject();
        foreach (var (name, value) in fields)
        {
            if (value != null)
            {
                args[name] = value;
            }
        }

        var document = args.ToElement();
        return document;
    }
}

/// <summary>The provider-defined tools Vertex AI supports. Maps to <c>googleVertexTools</c> in <c>google-vertex-tools.ts</c>.</summary>
public static class GoogleVertexTools
{
    /// <summary>Maps to <c>googleSearch</c>.</summary>
    public static Tool GoogleSearch(
        GoogleSearchOptions? options = null,
        string name = "google_search"
    )
    {
        return GoogleTools.GoogleSearch(options, name);
    }

    /// <summary>Maps to <c>enterpriseWebSearch</c>.</summary>
    public static Tool EnterpriseWebSearch(string name = "enterprise_web_search")
    {
        return GoogleTools.EnterpriseWebSearch(name);
    }

    /// <summary>Maps to <c>googleMaps</c>.</summary>
    public static Tool GoogleMaps(string name = "google_maps")
    {
        return GoogleTools.GoogleMaps(name);
    }

    /// <summary>Maps to <c>urlContext</c>.</summary>
    public static Tool UrlContext(string name = "url_context")
    {
        return GoogleTools.UrlContext(name);
    }

    /// <summary>Maps to <c>fileSearch</c>.</summary>
    public static Tool FileSearch(GoogleFileSearchOptions options, string name = "file_search")
    {
        return GoogleTools.FileSearch(options, name);
    }

    /// <summary>Maps to <c>codeExecution</c>.</summary>
    public static Tool CodeExecution(string name = "code_execution")
    {
        return GoogleTools.CodeExecution(name);
    }

    /// <summary>Maps to <c>vertexRagStore</c>.</summary>
    public static Tool VertexRagStore(
        GoogleVertexRagStoreOptions options,
        string name = "vertex_rag_store"
    )
    {
        return GoogleTools.VertexRagStore(options, name);
    }

    /// <summary>Maps to <c>mcpServer</c>.</summary>
    public static Tool McpServer(GoogleMcpServerOptions? options = null, string name = "mcp_server")
    {
        return GoogleTools.McpServer(options, name);
    }
}
