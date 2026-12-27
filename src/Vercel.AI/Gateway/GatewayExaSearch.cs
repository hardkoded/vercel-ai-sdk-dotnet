// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>
/// Declares the Gateway Exa Search tool: a web search through Exa. The AI Gateway executes it for any model. Maps to
/// <c>gatewayTools.exaSearch</c>.
/// </summary>
public static class GatewayExaSearch
{
    private const string SectionsJson =
        @"{ ""type"": ""array"", ""items"": { ""enum"": [ ""header"", ""navigation"", ""banner"", ""body"", ""sidebar"", ""footer"", ""metadata"" ] } }";

    private static readonly string InputSchemaJson = @"{
  ""type"": ""object"",
  ""properties"": {
    ""query"": { ""type"": ""string"", ""description"": ""Natural-language web search query. This is required."" },
    ""type"": { ""enum"": [ ""auto"", ""fast"", ""instant"" ], ""description"": ""Search method. Use auto for the default balance of speed and quality."" },
    ""num_results"": { ""type"": ""number"", ""description"": ""Maximum number of results to return (1-100, default: 10)."" },
    ""category"": { ""enum"": [ ""company"", ""people"", ""research paper"", ""news"", ""personal site"", ""financial report"" ], ""description"": ""Optional content category to focus results."" },
    ""user_location"": { ""type"": ""string"", ""description"": ""Two-letter ISO country code such as 'US'."" },
    ""include_domains"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""Only return results from these domains."" },
    ""exclude_domains"": { ""type"": ""array"", ""items"": { ""type"": ""string"" }, ""description"": ""Exclude results from these domains."" },
    ""start_published_date"": { ""type"": ""string"", ""description"": ""Only return links published after this ISO 8601 date."" },
    ""end_published_date"": { ""type"": ""string"", ""description"": ""Only return links published before this ISO 8601 date."" },
    ""contents"": {
      ""type"": ""object"",
      ""description"": ""Controls extracted page content and freshness."",
      ""properties"": {
        ""text"": {
          ""anyOf"": [
            { ""type"": ""boolean"" },
            {
              ""type"": ""object"",
              ""properties"": {
                ""max_characters"": { ""type"": ""number"" },
                ""include_html_tags"": { ""type"": ""boolean"" },
                ""verbosity"": { ""enum"": [ ""compact"", ""standard"", ""full"" ] },
                ""include_sections"": SECTIONS,
                ""exclude_sections"": SECTIONS
              }
            }
          ]
        },
        ""highlights"": {
          ""anyOf"": [
            { ""type"": ""boolean"" },
            { ""type"": ""object"", ""properties"": { ""query"": { ""type"": ""string"" }, ""max_characters"": { ""type"": ""number"" } } }
          ]
        },
        ""max_age_hours"": { ""type"": ""number"" },
        ""livecrawl_timeout"": { ""type"": ""number"" },
        ""subpages"": { ""type"": ""number"" },
        ""subpage_target"": { ""anyOf"": [ { ""type"": ""string"" }, { ""type"": ""array"", ""items"": { ""type"": ""string"" } } ] },
        ""extras"": { ""type"": ""object"", ""properties"": { ""links"": { ""type"": ""number"" }, ""image_links"": { ""type"": ""number"" } } }
      }
    }
  },
  ""required"": [ ""query"" ]
}".Replace("SECTIONS", SectionsJson);

    private const string OutputSchemaJson =
        @"{
  ""anyOf"": [
    {
      ""type"": ""object"",
      ""properties"": {
        ""requestId"": { ""type"": ""string"" },
        ""searchType"": { ""type"": ""string"" },
        ""resolvedSearchType"": { ""type"": ""string"" },
        ""results"": {
          ""type"": ""array"",
          ""items"": {
            ""type"": ""object"",
            ""properties"": {
              ""title"": { ""type"": ""string"" },
              ""url"": { ""type"": ""string"" },
              ""id"": { ""type"": ""string"" },
              ""publishedDate"": { ""type"": [ ""string"", ""null"" ] },
              ""author"": { ""type"": [ ""string"", ""null"" ] },
              ""image"": { ""type"": [ ""string"", ""null"" ] },
              ""favicon"": { ""type"": [ ""string"", ""null"" ] },
              ""text"": { ""type"": ""string"" },
              ""highlights"": { ""type"": ""array"", ""items"": { ""type"": ""string"" } },
              ""highlightScores"": { ""type"": ""array"", ""items"": { ""type"": ""number"" } },
              ""summary"": { ""type"": ""string"" },
              ""subpages"": { ""type"": ""array"" },
              ""extras"": {
                ""type"": ""object"",
                ""properties"": {
                  ""links"": { ""type"": ""array"", ""items"": { ""type"": ""string"" } },
                  ""imageLinks"": { ""type"": ""array"", ""items"": { ""type"": ""string"" } }
                }
              }
            },
            ""required"": [ ""title"", ""url"", ""id"" ]
          }
        },
        ""costDollars"": {
          ""type"": ""object"",
          ""properties"": {
            ""total"": { ""type"": ""number"" },
            ""search"": { ""type"": ""object"", ""additionalProperties"": { ""type"": ""number"" } }
          }
        }
      },
      ""required"": [ ""requestId"", ""results"" ]
    },
    {
      ""type"": ""object"",
      ""properties"": {
        ""error"": { ""enum"": [ ""api_error"", ""rate_limit"", ""timeout"", ""invalid_input"", ""configuration_error"", ""execution_error"", ""unknown"" ] },
        ""statusCode"": { ""type"": ""number"" },
        ""message"": { ""type"": ""string"" }
      },
      ""required"": [ ""error"", ""message"" ]
    }
  ]
}";

    /// <summary>Input schema the model fills: <c>query</c> and the optional search filters and content controls.</summary>
    public static JsonElement InputSchema { get; } = Parse(InputSchemaJson);

    /// <summary>Output schema: a search response or an error.</summary>
    public static JsonElement OutputSchema { get; } = Parse(OutputSchemaJson);

    /// <summary>
    /// Creates the Exa Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
    /// Maps to <c>gatewayTools.exaSearch</c>.
    /// </summary>
    public static Tool Create(GatewayExaSearchConfig? config = null)
    {
        return Tool.ProviderExecuted(
            "gateway.exa_search",
            "exa_search",
            (config ?? new GatewayExaSearchConfig()).ToArgs(),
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

/// <summary>Configuration of the Gateway Exa Search tool. Maps to <c>ExaSearchConfig</c>.</summary>
public sealed class GatewayExaSearchConfig
{
    /// <summary>Default search method: <c>auto</c>, <c>fast</c> or <c>instant</c>. Exa defaults to <c>auto</c> when omitted. Maps to <c>type</c>.</summary>
    public string? Type { get; set; }

    /// <summary>Default maximum number of results to return (1-100, default: 10). Maps to <c>numResults</c>.</summary>
    public int? NumResults { get; set; }

    /// <summary>
    /// Default category filter: <c>company</c>, <c>people</c>, <c>research paper</c>, <c>news</c>, <c>personal site</c> or
    /// <c>financial report</c>. Maps to <c>category</c>.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>Default two-letter ISO country code for location-aware search. Maps to <c>userLocation</c>.</summary>
    public string? UserLocation { get; set; }

    /// <summary>Default domains to include. Maps to <c>includeDomains</c>.</summary>
    public IReadOnlyList<string>? IncludeDomains { get; set; }

    /// <summary>Default domains to exclude. Maps to <c>excludeDomains</c>.</summary>
    public IReadOnlyList<string>? ExcludeDomains { get; set; }

    /// <summary>Default start of the published date filter, in ISO 8601 format. Maps to <c>startPublishedDate</c>.</summary>
    public string? StartPublishedDate { get; set; }

    /// <summary>Default end of the published date filter, in ISO 8601 format. Maps to <c>endPublishedDate</c>.</summary>
    public string? EndPublishedDate { get; set; }

    /// <summary>Default content extraction controls. Maps to <c>contents</c>.</summary>
    public GatewayExaSearchContentsConfig? Contents { get; set; }

    internal JsonElement ToArgs()
    {
        var args = new JsonObject();
        if (Type != null)
        {
            args["type"] = Type;
        }

        if (NumResults.HasValue)
        {
            args["numResults"] = NumResults.Value;
        }

        if (Category != null)
        {
            args["category"] = Category;
        }

        if (UserLocation != null)
        {
            args["userLocation"] = UserLocation;
        }

        if (IncludeDomains != null)
        {
            args["includeDomains"] = GatewayExaSearchContentsConfig.ToArray(IncludeDomains);
        }

        if (ExcludeDomains != null)
        {
            args["excludeDomains"] = GatewayExaSearchContentsConfig.ToArray(ExcludeDomains);
        }

        if (StartPublishedDate != null)
        {
            args["startPublishedDate"] = StartPublishedDate;
        }

        if (EndPublishedDate != null)
        {
            args["endPublishedDate"] = EndPublishedDate;
        }

        if (Contents != null)
        {
            args["contents"] = Contents.ToJson();
        }

        return JsonStrings.SerializeToElement(args);
    }
}

/// <summary>
/// Content extraction controls of the Gateway Exa Search tool. Upstream types <c>text</c>, <c>highlights</c> and
/// <c>subpageTarget</c> as a union: set either the plain value or its options, not both. Maps to <c>ExaSearchContentsConfig</c>.
/// </summary>
public sealed class GatewayExaSearchContentsConfig
{
    /// <summary>Return the page text. Use <see cref="TextOptions"/> to tune it. Maps to <c>text: boolean</c>.</summary>
    public bool? Text { get; set; }

    /// <summary>Text extraction options. Maps to <c>text: ExaSearchTextConfig</c>.</summary>
    public GatewayExaSearchTextConfig? TextOptions { get; set; }

    /// <summary>Return highlights. Use <see cref="HighlightsOptions"/> to tune them. Maps to <c>highlights: boolean</c>.</summary>
    public bool? Highlights { get; set; }

    /// <summary>Highlights options. Maps to <c>highlights: ExaSearchHighlightsConfig</c>.</summary>
    public GatewayExaSearchHighlightsConfig? HighlightsOptions { get; set; }

    /// <summary>Maximum age of cached content in hours. Maps to <c>maxAgeHours</c>.</summary>
    public double? MaxAgeHours { get; set; }

    /// <summary>Timeout of a live crawl. Maps to <c>livecrawlTimeout</c>.</summary>
    public double? LivecrawlTimeout { get; set; }

    /// <summary>Number of subpages to return per result. Maps to <c>subpages</c>.</summary>
    public int? Subpages { get; set; }

    /// <summary>A subpage target. Use <see cref="SubpageTargets"/> for several. Maps to <c>subpageTarget: string</c>.</summary>
    public string? SubpageTarget { get; set; }

    /// <summary>Several subpage targets. Maps to <c>subpageTarget: string[]</c>.</summary>
    public IReadOnlyList<string>? SubpageTargets { get; set; }

    /// <summary>Extra links to return. Maps to <c>extras</c>.</summary>
    public GatewayExaSearchExtrasConfig? Extras { get; set; }

    internal static JsonArray ToArray(IReadOnlyList<string> values)
    {
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(value);
        }

        return array;
    }

    internal JsonObject ToJson()
    {
        if (Text.HasValue && TextOptions != null)
        {
            throw new InvalidOperationException("Set either Text or TextOptions, not both.");
        }

        if (Highlights.HasValue && HighlightsOptions != null)
        {
            throw new InvalidOperationException(
                "Set either Highlights or HighlightsOptions, not both."
            );
        }

        if (SubpageTarget != null && SubpageTargets != null)
        {
            throw new InvalidOperationException(
                "Set either SubpageTarget or SubpageTargets, not both."
            );
        }

        var json = new JsonObject();
        if (TextOptions != null)
        {
            json["text"] = TextOptions.ToJson();
        }
        else if (Text.HasValue)
        {
            json["text"] = Text.Value;
        }

        if (HighlightsOptions != null)
        {
            json["highlights"] = HighlightsOptions.ToJson();
        }
        else if (Highlights.HasValue)
        {
            json["highlights"] = Highlights.Value;
        }

        if (MaxAgeHours.HasValue)
        {
            json["maxAgeHours"] = MaxAgeHours.Value;
        }

        if (LivecrawlTimeout.HasValue)
        {
            json["livecrawlTimeout"] = LivecrawlTimeout.Value;
        }

        if (Subpages.HasValue)
        {
            json["subpages"] = Subpages.Value;
        }

        if (SubpageTargets != null)
        {
            json["subpageTarget"] = ToArray(SubpageTargets);
        }
        else if (SubpageTarget != null)
        {
            json["subpageTarget"] = SubpageTarget;
        }

        if (Extras != null)
        {
            var extras = new JsonObject();
            if (Extras.Links.HasValue)
            {
                extras["links"] = Extras.Links.Value;
            }

            if (Extras.ImageLinks.HasValue)
            {
                extras["imageLinks"] = Extras.ImageLinks.Value;
            }

            json["extras"] = extras;
        }

        return json;
    }
}

/// <summary>Text extraction options of the Gateway Exa Search tool. Maps to <c>ExaSearchTextConfig</c>.</summary>
public sealed class GatewayExaSearchTextConfig
{
    /// <summary>Maximum characters of text per result. Maps to <c>maxCharacters</c>.</summary>
    public int? MaxCharacters { get; set; }

    /// <summary>Whether to keep HTML tags. Maps to <c>includeHtmlTags</c>.</summary>
    public bool? IncludeHtmlTags { get; set; }

    /// <summary>Verbosity: <c>compact</c>, <c>standard</c> or <c>full</c>. Maps to <c>verbosity</c>.</summary>
    public string? Verbosity { get; set; }

    /// <summary>Page sections to include: <c>header</c>, <c>navigation</c>, <c>banner</c>, <c>body</c>, <c>sidebar</c>, <c>footer</c> or <c>metadata</c>. Maps to <c>includeSections</c>.</summary>
    public IReadOnlyList<string>? IncludeSections { get; set; }

    /// <summary>Page sections to exclude. Maps to <c>excludeSections</c>.</summary>
    public IReadOnlyList<string>? ExcludeSections { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (MaxCharacters.HasValue)
        {
            json["maxCharacters"] = MaxCharacters.Value;
        }

        if (IncludeHtmlTags.HasValue)
        {
            json["includeHtmlTags"] = IncludeHtmlTags.Value;
        }

        if (Verbosity != null)
        {
            json["verbosity"] = Verbosity;
        }

        if (IncludeSections != null)
        {
            json["includeSections"] = GatewayExaSearchContentsConfig.ToArray(IncludeSections);
        }

        if (ExcludeSections != null)
        {
            json["excludeSections"] = GatewayExaSearchContentsConfig.ToArray(ExcludeSections);
        }

        return json;
    }
}

/// <summary>Highlights options of the Gateway Exa Search tool. Maps to <c>ExaSearchHighlightsConfig</c>.</summary>
public sealed class GatewayExaSearchHighlightsConfig
{
    /// <summary>The query the highlights should answer. Maps to <c>query</c>.</summary>
    public string? Query { get; set; }

    /// <summary>Maximum characters of highlights per result. Maps to <c>maxCharacters</c>.</summary>
    public int? MaxCharacters { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (Query != null)
        {
            json["query"] = Query;
        }

        if (MaxCharacters.HasValue)
        {
            json["maxCharacters"] = MaxCharacters.Value;
        }

        return json;
    }
}

/// <summary>Extras of the Gateway Exa Search tool. Maps to <c>ExaSearchExtrasConfig</c>.</summary>
public sealed class GatewayExaSearchExtrasConfig
{
    /// <summary>Number of links to return per result. Maps to <c>links</c>.</summary>
    public int? Links { get; set; }

    /// <summary>Number of image links to return per result. Maps to <c>imageLinks</c>.</summary>
    public int? ImageLinks { get; set; }
}
