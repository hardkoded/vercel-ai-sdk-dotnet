// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Declares the Gateway Parallel Search tool: a web search through Parallel. The AI Gateway executes it for any model.
/// Maps to <c>gatewayTools.parallelSearch</c>.
/// </summary>
public static class GatewayParallelSearch
{
    private const string InputSchemaJson =
        @"{
  ""type"": ""object"",
  ""properties"": {
    ""objective"": { ""type"": ""string"", ""description"": ""Natural-language description of the web research goal, including source or freshness guidance and broader context from the task. Maximum 5000 characters."" },
    ""search_queries"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""Provide 2-3 concise keyword queries, 3-6 words each (max 5, 200 chars each). Strongly recommended; the search runs on these queries."" },
    ""mode"": { ""enum"": [ ""turbo"", ""fast"", ""basic"", ""advanced"", ""one-shot"", ""agentic"" ], ""description"": ""Search mode: \""turbo\"" and \""fast\"" return quickly with shorter excerpts, \""basic\"" is balanced (default), \""advanced\"" is the most thorough. \""turbo\"" supports English and Japanese only. \""one-shot\"" and \""agentic\"" are deprecated aliases of \""basic\"" and \""advanced\""."" },
    ""max_results"": { ""type"": ""number"", ""description"": ""Maximum number of results to return (1-20). Defaults to 10 if not specified."" },
    ""source_policy"": {
      ""type"": ""object"",
      ""description"": ""Source policy for controlling which domains to include/exclude and freshness."",
      ""properties"": {
        ""include_domains"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""Domains or domain/path prefixes to restrict results to, without scheme or port. Example: ['wikipedia.org', 'docs.python.org/3']."" },
        ""exclude_domains"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""Domains or domain/path prefixes to exclude, without scheme or port. Example: ['reddit.com']."" },
        ""after_date"": { ""type"": ""string"", ""description"": ""Only include results published on or after this date. Use an ISO 8601 calendar date formatted YYYY-MM-DD (e.g. 2025-01-01); do not include a time."" }
      }
    },
    ""excerpts"": {
      ""type"": ""object"",
      ""description"": ""Excerpt configuration for controlling result length."",
      ""properties"": {
        ""max_chars_per_result"": { ""type"": ""number"", ""description"": ""Maximum characters per result."" },
        ""max_chars_total"": { ""type"": ""number"", ""description"": ""Deprecated: use the top-level max_chars_total."" }
      }
    },
    ""max_chars_total"": { ""type"": ""number"", ""description"": ""Maximum total characters across all result excerpts."" },
    ""fetch_policy"": {
      ""type"": ""object"",
      ""description"": ""Fetch policy for controlling content freshness."",
      ""properties"": {
        ""max_age_seconds"": { ""type"": ""number"", ""description"": ""Maximum age of cached content in seconds before a live fetch, minimum 600."" },
        ""timeout_seconds"": { ""type"": ""number"", ""description"": ""Timeout in seconds for a live fetch when content is not cached. Capped by the gateway tool timeout."" },
        ""disable_cache_fallback"": { ""type"": ""boolean"", ""description"": ""Return an error instead of older cached content when a live fetch fails."" }
      }
    },
    ""location"": { ""type"": ""string"", ""description"": ""ISO 3166-1 alpha-2 country code to localize results, e.g. \""us\""."" }
  },
  ""required"": [ ""objective"" ]
}";

    private const string OutputSchemaJson =
        @"{
  ""anyOf"": [
    {
      ""type"": ""object"",
      ""properties"": {
        ""search_id"": { ""type"": ""string"" },
        ""results"": {
          ""type"": ""array"",
          ""items"": {
            ""type"": ""object"",
            ""properties"": {
              ""url"": { ""type"": ""string"" },
              ""title"": { ""type"": [ ""string"", ""null"" ] },
              ""publish_date"": { ""type"": [ ""string"", ""null"" ] },
              ""excerpts"": { ""type"": ""array"", ""items"": { ""type"": ""string"" } }
            },
            ""required"": [ ""url"", ""excerpts"" ]
          }
        },
        ""warnings"": {
          ""type"": [ ""array"", ""null"" ],
          ""items"": {
            ""type"": ""object"",
            ""properties"": {
              ""type"": { ""type"": ""string"" },
              ""message"": { ""type"": ""string"" },
              ""detail"": { ""type"": [ ""object"", ""null"" ] }
            },
            ""required"": [ ""type"", ""message"" ]
          }
        },
        ""usage"": {
          ""type"": [ ""array"", ""null"" ],
          ""items"": {
            ""type"": ""object"",
            ""properties"": { ""name"": { ""type"": ""string"" }, ""count"": { ""type"": ""number"" } },
            ""required"": [ ""name"" ]
          }
        },
        ""session_id"": { ""type"": ""string"" }
      },
      ""required"": [ ""search_id"", ""results"" ]
    },
    {
      ""type"": ""object"",
      ""properties"": {
        ""error"": { ""enum"": [ ""api_error"", ""configuration_error"", ""execution_error"", ""gateway_rate_limit"", ""invalid_input"", ""rate_limit"", ""timeout"", ""unknown"", ""unknown_tool"" ] },
        ""message"": { ""type"": ""string"" },
        ""statusCode"": { ""type"": ""number"" },
        ""retryAfter"": { ""type"": ""string"" },
        ""statusText"": { ""type"": ""string"" }
      },
      ""required"": [ ""error"", ""message"" ]
    }
  ]
}";

    /// <summary>Input schema the model fills: <c>objective</c> and the optional search settings.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>Output schema: a search response or a <see cref="GatewayToolError"/>.</summary>
    public static JsonElement OutputSchema { get; } = Parse(OutputSchemaJson);

    /// <summary>
    /// Creates the Parallel Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.parallelSearch</c>.
    /// </summary>
    public static Tool Create(GatewayParallelSearchConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.parallel_search",
            "parallel_search",
            (config ?? new GatewayParallelSearchConfig()).ToArgs(),
            InputSchema
        );
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonStrings.ParseDocument(json);
        return document.RootElement.Clone();
    }
}

/// <summary>Configuration of the Gateway Parallel Search tool. Maps to <c>ParallelSearchConfig</c>.</summary>
public sealed class GatewayParallelSearchConfig
{
    /// <summary>
    /// Search mode: <c>turbo</c>, <c>fast</c>, <c>basic</c> (the default), <c>advanced</c>, or the deprecated
    /// <c>one-shot</c> (runs as <c>basic</c>) and <c>agentic</c> (runs as <c>advanced</c>). Maps to <c>mode</c>.
    /// </summary>
    public string? Mode { get; set; }

    /// <summary>Default maximum number of results to return (1-20, default: 10). Maps to <c>maxResults</c>.</summary>
    public int? MaxResults { get; set; }

    /// <summary>Default source policy for controlling which domains to include or exclude. Maps to <c>sourcePolicy</c>.</summary>
    public GatewayParallelSearchSourcePolicy? SourcePolicy { get; set; }

    /// <summary>Default excerpt configuration for controlling result length. Maps to <c>excerpts</c>.</summary>
    public GatewayParallelSearchExcerpts? Excerpts { get; set; }

    /// <summary>Maximum total characters across all result excerpts. Maps to <c>maxCharsTotal</c>.</summary>
    public int? MaxCharsTotal { get; set; }

    /// <summary>Default fetch policy for controlling content freshness. Maps to <c>fetchPolicy</c>.</summary>
    public GatewayParallelSearchFetchPolicy? FetchPolicy { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code to localize results, such as <c>us</c>. Invalid codes are ignored with a warning. Maps to <c>location</c>.</summary>
    public string? Location { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        if (Mode != null)
        {
            args["mode"] = Mode;
        }

        if (MaxResults.HasValue)
        {
            args["maxResults"] = MaxResults.Value;
        }

        if (SourcePolicy != null)
        {
            args["sourcePolicy"] = SourcePolicy.ToJson();
        }

        if (Excerpts != null)
        {
            args["excerpts"] = Excerpts.ToJson();
        }

        if (MaxCharsTotal.HasValue)
        {
            args["maxCharsTotal"] = MaxCharsTotal.Value;
        }

        if (FetchPolicy != null)
        {
            args["fetchPolicy"] = FetchPolicy.ToJson();
        }

        if (Location != null)
        {
            args["location"] = Location;
        }

        return JsonSerializer.SerializeToElement(args);
    }
}

/// <summary>Source policy of the Gateway Parallel Search tool. Maps to <c>ParallelSearchSourcePolicy</c>.</summary>
public sealed class GatewayParallelSearchSourcePolicy
{
    /// <summary>
    /// Domains or domain/path prefixes to restrict results to, such as <c>wikipedia.org</c> or <c>docs.python.org/3</c>.
    /// When set, <see cref="ExcludeDomains"/> is ignored. Maps to <c>includeDomains</c>.
    /// </summary>
    public IReadOnlyList<string>? IncludeDomains { get; set; }

    /// <summary>Domains or domain/path prefixes to exclude from results, such as <c>reddit.com</c>. Maps to <c>excludeDomains</c>.</summary>
    public IReadOnlyList<string>? ExcludeDomains { get; set; }

    /// <summary>Only include results published on or after this date (<c>YYYY-MM-DD</c>). Maps to <c>afterDate</c>.</summary>
    public string? AfterDate { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (IncludeDomains != null)
        {
            json["includeDomains"] = new JsonArray(
                IncludeDomains.Select(domain => (JsonNode?)JsonValue.Create(domain)).ToArray()
            );
        }

        if (ExcludeDomains != null)
        {
            json["excludeDomains"] = new JsonArray(
                ExcludeDomains.Select(domain => (JsonNode?)JsonValue.Create(domain)).ToArray()
            );
        }

        if (AfterDate != null)
        {
            json["afterDate"] = AfterDate;
        }

        return json;
    }
}

/// <summary>Excerpt configuration of the Gateway Parallel Search tool. Maps to <c>ParallelSearchExcerpts</c>.</summary>
public sealed class GatewayParallelSearchExcerpts
{
    /// <summary>Maximum characters per result. Maps to <c>maxCharsPerResult</c>.</summary>
    public int? MaxCharsPerResult { get; set; }

    /// <summary>Maximum total characters across all results. Deprecated: use <see cref="GatewayParallelSearchConfig.MaxCharsTotal"/>. Maps to <c>maxCharsTotal</c>.</summary>
    [Obsolete("Use GatewayParallelSearchConfig.MaxCharsTotal instead.")]
    public int? MaxCharsTotal { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (MaxCharsPerResult.HasValue)
        {
            json["maxCharsPerResult"] = MaxCharsPerResult.Value;
        }

#pragma warning disable CS0618
        if (MaxCharsTotal.HasValue)
        {
            json["maxCharsTotal"] = MaxCharsTotal.Value;
        }
#pragma warning restore CS0618

        return json;
    }
}

/// <summary>Fetch policy of the Gateway Parallel Search tool. Maps to <c>ParallelSearchFetchPolicy</c>.</summary>
public sealed class GatewayParallelSearchFetchPolicy
{
    /// <summary>Maximum age in seconds of cached content before a live fetch is attempted. Minimum 600; lower values are raised to 600. Maps to <c>maxAgeSeconds</c>.</summary>
    public int? MaxAgeSeconds { get; set; }

    /// <summary>Timeout in seconds for a live fetch when content is not cached. The Gateway caps it to stay within its own tool timeout. Maps to <c>timeoutSeconds</c>.</summary>
    public int? TimeoutSeconds { get; set; }

    /// <summary>Return an error instead of falling back to older cached content when a live fetch fails or times out. Defaults to false. Maps to <c>disableCacheFallback</c>.</summary>
    public bool? DisableCacheFallback { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (MaxAgeSeconds.HasValue)
        {
            json["maxAgeSeconds"] = MaxAgeSeconds.Value;
        }

        if (TimeoutSeconds.HasValue)
        {
            json["timeoutSeconds"] = TimeoutSeconds.Value;
        }

        if (DisableCacheFallback.HasValue)
        {
            json["disableCacheFallback"] = DisableCacheFallback.Value;
        }

        return json;
    }
}
