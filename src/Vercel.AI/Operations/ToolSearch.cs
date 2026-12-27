// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Operations;

/// <summary>A deferred tool that a search can return. Maps to <c>{ name: string; description?: string }</c>.</summary>
public sealed class ToolSearchCandidate
{
    /// <summary>Creates a candidate.</summary>
    public ToolSearchCandidate(string name, string? description = null)
    {
        Name = name;
        Description = description;
    }

    /// <summary>Tool name.</summary>
    public string Name { get; set; }

    /// <summary>Resolved tool description.</summary>
    public string? Description { get; set; }
}

/// <summary>The options of a custom search. Maps to <c>{ query, tools }</c> of <c>ToolSearchFunction</c>.</summary>
public sealed class ToolSearchOptions
{
    /// <summary>Creates the options.</summary>
    public ToolSearchOptions(string query, IList<ToolSearchCandidate> tools)
    {
        Query = query;
        Tools = tools;
    }

    /// <summary>The query the model sent.</summary>
    public string Query { get; }

    /// <summary>The eligible deferred tools. A copy: changing it does not change the SDK metadata.</summary>
    public IList<ToolSearchCandidate> Tools { get; }
}

/// <summary>Searches the eligible deferred tools and returns their names in ranked order. Maps to <c>ToolSearchFunction</c>.</summary>
public delegate Task<IReadOnlyList<string>> ToolSearchFunction(
    ToolSearchOptions options,
    CancellationToken cancellationToken
);

/// <summary>Creates the search tool. Maps to <c>toolSearch</c> in <c>tool-search.ts</c>.</summary>
public static class ToolSearch
{
    internal const int DefaultMaxResults = 5;

    private const string InputSchema =
        "{\"type\":\"object\",\"properties\":{\"query\":{\"type\":\"string\",\"minLength\":1}},\"required\":[\"query\"],\"additionalProperties\":false}";

    private const string OutputSchema =
        "{\"type\":\"object\",\"properties\":{\"tools\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"description\":{\"type\":\"string\"}},\"required\":[\"name\"],\"additionalProperties\":false}}},\"required\":[\"tools\"],\"additionalProperties\":false}";

    /// <summary>
    /// Searches deferred tools by name and description. The surrounding generation binds the search registry and makes matches
    /// available on the next step. Use it directly or through code mode with <c>toolDiscovery: 'conversation'</c>.
    /// </summary>
    /// <param name="name">The name of the tool. In upstream it is the key in the tool set.</param>
    /// <param name="search">Searches eligible deferred tools and returns their names in ranked order. Unknown names and duplicates are ignored before the result limit applies.</param>
    /// <param name="maxResults">Maximum number of matching tools returned per search. Defaults to 5.</param>
    public static Tool Create(
        string name = "toolSearch",
        ToolSearchFunction? search = null,
        int maxResults = DefaultMaxResults
    )
    {
        if (maxResults < 1)
        {
            throw new InvalidArgumentException(
                "maxResults",
                maxResults,
                "maxResults must be a positive safe integer."
            );
        }

        var limit = maxResults == DefaultMaxResults ? "five" : maxResults.ToString();
        var description =
            (
                search == null
                    ? "Search for tools by keywords in their names and descriptions."
                    : "Search for tools matching a query."
            )
            + " Returns up to "
            + limit
            + " matching tools. Matches become available on the next model step, after this execution finishes. Wait for their tool definitions before calling the discovered tools. If no tools match, try different keywords.";
#pragma warning disable RS0030 // An SDK constant.
        using var schema = JsonStrings.ParseDocument(InputSchema);
        using var outputSchema = JsonStrings.ParseDocument(OutputSchema);
#pragma warning restore RS0030
        var tool = Tool.Function(name, description, InputSchema, (_, _) =>
            throw new InvalidOperationException("toolSearch must be bound by an AI SDK generation.")
        );
        tool.OutputSchema = outputSchema.RootElement.Clone();
        tool.ToolSearchMarker = new ToolSearchMarker(search, maxResults);
        return tool;
    }

    /// <summary>Maps to <c>isToolSearch</c>.</summary>
    internal static bool IsToolSearch(Tool tool) => tool.ToolSearchMarker != null;

    /// <summary>Maps to <c>getToolSearchFunction</c>.</summary>
    internal static ToolSearchFunction? GetToolSearchFunction(Tool tool) =>
        tool.ToolSearchMarker?.Search;

    /// <summary>Maps to <c>getToolSearchMaxResults</c>.</summary>
    internal static int GetToolSearchMaxResults(Tool tool) =>
        tool.ToolSearchMarker?.MaxResults ?? DefaultMaxResults;
}

/// <summary>The search settings a search tool carries. Maps to the symbol properties of <c>toolSearch</c>.</summary>
internal sealed class ToolSearchMarker(ToolSearchFunction? search, int maxResults)
{
    internal ToolSearchFunction? Search { get; } = search;

    internal int MaxResults { get; } = maxResults;
}
