// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Declares the Gateway Perplexity Search tool: a web search through Perplexity. The AI Gateway executes it for any
/// model. Maps to <c>gatewayTools.perplexitySearch</c>.
/// </summary>
public static class GatewayPerplexitySearch
{
    private const string InputSchemaJson =
        @"{
  ""type"": ""object"",
  ""properties"": {
    ""query"": {
      ""anyOf"": [ { ""type"": ""string"" }, { ""type"": ""array"", ""items"": { ""type"": ""string"" } } ],
      ""description"": ""Search query (string) or multiple queries (array of up to 5 strings). Multi-query searches return combined results from all queries.""
    },
    ""max_results"": { ""type"": ""number"", ""description"": ""Maximum number of search results to return (1-20, default: 10)"" },
    ""max_tokens_per_page"": { ""type"": ""number"", ""description"": ""Maximum number of tokens to extract per search result page (256-2048, default: 2048)"" },
    ""max_tokens"": { ""type"": ""number"", ""description"": ""Maximum total tokens across all search results (default: 25000, max: 1000000)"" },
    ""country"": { ""type"": ""string"", ""description"": ""Two-letter ISO 3166-1 alpha-2 country code for regional search results (e.g., 'US', 'GB', 'FR')"" },
    ""search_domain_filter"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""List of domains to include or exclude from search results (max 20). To include: ['nature.com', 'science.org']. To exclude: ['-example.com', '-spam.net']"" },
    ""search_language_filter"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""List of ISO 639-1 language codes to filter results (max 10, lowercase). Examples: ['en', 'fr', 'de']"" },
    ""search_after_date"": { ""type"": ""string"", ""description"": ""Include only results published after this date. Format: 'MM/DD/YYYY' (e.g., '3/1/2025'). Cannot be used with search_recency_filter."" },
    ""search_before_date"": { ""type"": ""string"", ""description"": ""Include only results published before this date. Format: 'MM/DD/YYYY' (e.g., '3/15/2025'). Cannot be used with search_recency_filter."" },
    ""last_updated_after_filter"": { ""type"": ""string"", ""description"": ""Include only results last updated after this date. Format: 'MM/DD/YYYY' (e.g., '3/1/2025'). Cannot be used with search_recency_filter."" },
    ""last_updated_before_filter"": { ""type"": ""string"", ""description"": ""Include only results last updated before this date. Format: 'MM/DD/YYYY' (e.g., '3/15/2025'). Cannot be used with search_recency_filter."" },
    ""search_recency_filter"": { ""enum"": [ ""day"", ""week"", ""month"", ""year"" ], ""description"": ""Filter results by relative time period. Cannot be used with search_after_date or search_before_date."" }
  },
  ""required"": [ ""query"" ]
}";

    private const string OutputSchemaJson =
        @"{
  ""anyOf"": [
    {
      ""type"": ""object"",
      ""properties"": {
        ""results"": {
          ""type"": ""array"",
          ""items"": {
            ""type"": ""object"",
            ""properties"": {
              ""title"": { ""type"": ""string"" },
              ""url"": { ""type"": ""string"" },
              ""snippet"": { ""type"": ""string"" },
              ""date"": { ""type"": ""string"" },
              ""lastUpdated"": { ""type"": ""string"" }
            },
            ""required"": [ ""title"", ""url"", ""snippet"" ]
          }
        },
        ""id"": { ""type"": ""string"" }
      },
      ""required"": [ ""results"", ""id"" ]
    },
    {
      ""type"": ""object"",
      ""properties"": {
        ""error"": { ""enum"": [ ""api_error"", ""rate_limit"", ""timeout"", ""invalid_input"", ""unknown"" ] },
        ""statusCode"": { ""type"": ""number"" },
        ""message"": { ""type"": ""string"" }
      },
      ""required"": [ ""error"", ""message"" ]
    }
  ]
}";

    /// <summary>Input schema the model fills: <c>query</c> and the optional search filters.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>Output schema: a search response or an error.</summary>
    public static JsonElement OutputSchema { get; } = Parse(OutputSchemaJson);

    /// <summary>
    /// Creates the Perplexity Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.perplexitySearch</c>.
    /// </summary>
    public static Tool Create(GatewayPerplexitySearchConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.perplexity_search",
            "perplexity_search",
            (config ?? new GatewayPerplexitySearchConfig()).ToArgs(),
            InputSchema
        );
    }

    private static JsonElement Parse(string json)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }
}

/// <summary>Configuration of the Gateway Perplexity Search tool. Maps to <c>PerplexitySearchConfig</c>.</summary>
public sealed class GatewayPerplexitySearchConfig
{
    /// <summary>Default maximum number of search results to return (1-20, default: 10). Maps to <c>maxResults</c>.</summary>
    public int? MaxResults { get; set; }

    /// <summary>Default maximum tokens to extract per search result page (256-2048, default: 2048). Maps to <c>maxTokensPerPage</c>.</summary>
    public int? MaxTokensPerPage { get; set; }

    /// <summary>Default maximum total tokens across all search results (default: 25000, max: 1000000). Maps to <c>maxTokens</c>.</summary>
    public int? MaxTokens { get; set; }

    /// <summary>Default two-letter ISO 3166-1 alpha-2 country code for regional search results, such as <c>US</c>. Maps to <c>country</c>.</summary>
    public string? Country { get; set; }

    /// <summary>
    /// Default list of domains to include or exclude (max 20). Include: <c>nature.com</c>. Exclude: <c>-example.com</c>.
    /// Maps to <c>searchDomainFilter</c>.
    /// </summary>
    public IReadOnlyList<string>? SearchDomainFilter { get; set; }

    /// <summary>Default list of ISO 639-1 language codes to filter results (max 10, lowercase). Maps to <c>searchLanguageFilter</c>.</summary>
    public IReadOnlyList<string>? SearchLanguageFilter { get; set; }

    /// <summary>
    /// Default recency filter: <c>day</c>, <c>week</c>, <c>month</c> or <c>year</c>. It can't be combined with the
    /// search_after_date or search_before_date input at runtime. Maps to <c>searchRecencyFilter</c>.
    /// </summary>
    public string? SearchRecencyFilter { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        if (MaxResults.HasValue)
        {
            args["maxResults"] = MaxResults.Value;
        }

        if (MaxTokensPerPage.HasValue)
        {
            args["maxTokensPerPage"] = MaxTokensPerPage.Value;
        }

        if (MaxTokens.HasValue)
        {
            args["maxTokens"] = MaxTokens.Value;
        }

        if (Country != null)
        {
            args["country"] = Country;
        }

        if (SearchDomainFilter != null)
        {
            args["searchDomainFilter"] = ToArray(SearchDomainFilter);
        }

        if (SearchLanguageFilter != null)
        {
            args["searchLanguageFilter"] = ToArray(SearchLanguageFilter);
        }

        if (SearchRecencyFilter != null)
        {
            args["searchRecencyFilter"] = SearchRecencyFilter;
        }

        return JsonStrings.SerializeToElement(args);
    }

    private static JsonArray ToArray(IReadOnlyList<string> values)
    {
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(value);
        }

        return array;
    }
}
