// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.RegularExpressions;
using Vercel.AI.GenerateText;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Operations;

/// <summary>Prepares the tools of a step. Maps to the function that <c>createToolSearchState</c> returns.</summary>
public delegate IReadOnlyList<Tool>? PrepareToolSearchStep(
    IReadOnlyList<Tool>? activeTools,
    IReadOnlyDictionary<string, JsonElement>? toolsContext = null,
    ISandboxSession? experimentalSandbox = null
);

/// <summary>Per-generation tool discovery. Maps to <c>prepare-tool-search.ts</c>.</summary>
public static class PrepareToolSearch
{
    private static readonly TimeSpan s_regexTimeout = TimeSpan.FromSeconds(1);

    private static readonly Regex s_camelBoundary = new(
        "([a-z0-9])([A-Z])",
        RegexOptions.CultureInvariant,
        s_regexTimeout
    );

    private static readonly Regex s_terms = new(
        @"[\p{L}\p{N}]+",
        RegexOptions.CultureInvariant,
        s_regexTimeout
    );

    /// <summary>
    /// True when a tool set has a search tool or a deferred tool, so the step must prepare it.
    /// </summary>
    internal static bool UsesToolSearch(IReadOnlyList<Tool>? tools) =>
        tools != null && tools.Any(tool => tool.DeferLoading || ToolSearch.IsToolSearch(tool));

    /// <summary>
    /// Creates discovery state for one generation, never for a shared tool instance. Maps to <c>createToolSearchState</c>.
    /// An omitted routing entry permits direct calls. An explicit empty list permits none.
    /// </summary>
    public static PrepareToolSearchStep CreateToolSearchState(
        IReadOnlyList<Tool>? tools,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers
    )
    {
        var searchTools = (tools ?? []).Where(tool =>
            tool.DeferLoading || ToolSearch.IsToolSearch(tool)
        );
        var searchToolList = searchTools.ToList();
        if (searchToolList.Count == 0)
        {
            return (activeTools, _, _) => activeTools;
        }

        var discovered = new HashSet<string>(StringComparer.Ordinal);
        IReadOnlyList<string> GetCallers(string name) =>
            toolCallers != null && toolCallers.TryGetValue(name, out var configured)
                ? configured
                : [ToolCallerConfiguration.DirectToolCall];

        foreach (var tool in searchToolList)
        {
            var invalidCaller = GetCallers(tool.Name)
                .Any(callerName =>
                {
                    if (callerName == ToolCallerConfiguration.DirectToolCall)
                    {
                        return false;
                    }

                    var callerTool = tools!.FirstOrDefault(candidate =>
                        string.Equals(candidate.Name, callerName, StringComparison.Ordinal)
                    );
                    var caller =
                        callerTool == null ? null : ToolCallerUtils.GetToolCaller(callerTool);
                    return caller?.Type != ToolCallerType.Local
                        || caller.PrepareModelMessage == null;
                });
            if (invalidCaller || (ToolSearch.IsToolSearch(tool) && tool.DeferLoading))
            {
                throw new InvalidArgumentException(
                    "tools",
                    tool.Name,
                    "tool \""
                        + tool.Name
                        + "\" must be callable directly or through code mode with toolDiscovery: 'conversation'. The search tool itself must not defer loading."
                );
            }
        }

        return (activeTools, toolsContext, experimentalSandbox) =>
        {
            if (activeTools == null)
            {
                return null;
            }

            // Snapshot eligibility before binding callers. Newly discovered tools are
            // intentionally absent from this step's execution bindings and catalog.
            var entries = activeTools.ToList();
            var prepared = new List<Tool>();
            foreach (var tool in entries)
            {
                bool isDiscovered;
                lock (discovered)
                {
                    isDiscovered = discovered.Contains(tool.Name);
                }

                if (tool.DeferLoading && !isDiscovered)
                {
                    continue;
                }

                if (!ToolSearch.IsToolSearch(tool))
                {
                    prepared.Add(tool);
                    continue;
                }

                var callers = GetCallers(tool.Name)
                    .Where(name =>
                        name == ToolCallerConfiguration.DirectToolCall
                        || entries.Any(entry =>
                            string.Equals(entry.Name, name, StringComparison.Ordinal)
                        )
                    )
                    .ToList();
                var candidates = entries
                    .Where(candidate =>
                        candidate.DeferLoading
                        && !ToolSearch.IsToolSearch(candidate)
                        && callers.Any(caller => GetCallers(candidate.Name).Contains(caller))
                    )
                    .ToList();
                var bound = tool.Copy();
                bound.ExecuteWithOptions = (input, options) =>
                    SearchAsync(
                        tool,
                        candidates,
                        input,
                        toolsContext,
                        experimentalSandbox,
                        discovered,
                        options.AbortSignal
                    );
                prepared.Add(bound);
            }

            return prepared;
        };
    }

    private static async Task<string> SearchAsync(
        Tool tool,
        List<Tool> candidates,
        JsonElement input,
        IReadOnlyDictionary<string, JsonElement>? toolsContext,
        ISandboxSession? experimentalSandbox,
        HashSet<string> discovered,
        CancellationToken cancellationToken
    )
    {
        var query =
            input.ValueKind == JsonValueKind.Object
            && input.TryGetProperty("query", out var queryValue)
            && queryValue.ValueKind == JsonValueKind.String
                ? queryValue.GetStringValue() ?? string.Empty
                : string.Empty;
        var availableTools = candidates
            .Select(candidate => new ToolSearchCandidate(
                candidate.Name,
                Generation.ResolveToolDescription(candidate, toolsContext, experimentalSandbox)
            ))
            .ToList();
        var toolsByName = availableTools.ToDictionary(
            candidate => candidate.Name,
            StringComparer.Ordinal
        );
        var customSearch = ToolSearch.GetToolSearchFunction(tool);
        IEnumerable<string> rankedNames;
        if (customSearch != null)
        {
            rankedNames = await customSearch(
                    new ToolSearchOptions(
                        query,
                        availableTools
                            .Select(candidate => new ToolSearchCandidate(
                                candidate.Name,
                                candidate.Description
                            ))
                            .ToList()
                    ),
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        else
        {
            var terms = Tokenize(query).Distinct(StringComparer.Ordinal).ToList();
            rankedNames = availableTools
                .Select(candidate =>
                {
                    var nameTerms = Tokenize(candidate.Name);
                    var descriptionTerms = Tokenize(candidate.Description ?? string.Empty);
                    var score = terms.Sum(term =>
                        (nameTerms.Contains(term) ? 2 : 0)
                        + (descriptionTerms.Contains(term) ? 1 : 0)
                    );
                    return (candidate.Name, Score: score);
                })
                .Where(match => match.Score > 0)
                .OrderByDescending(match => match.Score)
                .Select(match => match.Name)
                .ToList();
        }

        var matches = rankedNames
            .Distinct(StringComparer.Ordinal)
            .Where(toolsByName.ContainsKey)
            .Select(name => toolsByName[name])
            .Take(ToolSearch.GetToolSearchMaxResults(tool))
            .ToList();
        lock (discovered)
        {
            foreach (var match in matches)
            {
                discovered.Add(match.Name);
            }
        }

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteStartArray("tools");
            foreach (var match in matches)
            {
                writer.WriteStartObject();
                writer.WriteString("name", match.Name);
                if (match.Description != null)
                {
                    writer.WriteString("description", match.Description);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    // Splits camel case, then keeps letters and numbers.
    private static List<string> Tokenize(string text)
    {
        var spaced = s_camelBoundary.Replace(text, "$1 $2").ToLowerInvariant();
        return [.. s_terms.Matches(spaced).Cast<Match>().Select(match => match.Value)];
    }
}
