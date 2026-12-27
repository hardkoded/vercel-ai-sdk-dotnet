// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>Options of <see cref="MetaTools.WebSearch"/>. Maps to <c>MetaWebSearchArgs</c>.</summary>
public sealed class MetaWebSearchToolOptions
{
    /// <summary>
    /// Controls how much retrieved content reaches the model: <c>low</c>, <c>medium</c> (the default of the API) or
    /// <c>high</c>.
    /// </summary>
    public string? SearchContextSize { get; set; }

    /// <summary>Approximate end-user location to localize search results.</summary>
    public MetaWebSearchUserLocation? UserLocation { get; set; }
}

/// <summary>An approximate user location. Maps to <c>userLocation</c> of <c>MetaWebSearchArgs</c>.</summary>
public sealed class MetaWebSearchUserLocation
{
    /// <summary>Two-letter country code.</summary>
    public string? Country { get; set; }

    /// <summary>City.</summary>
    public string? City { get; set; }

    /// <summary>Region.</summary>
    public string? Region { get; set; }

    /// <summary>IANA time zone.</summary>
    public string? Timezone { get; set; }
}

/// <summary>What the model did in a web search call. Maps to <c>action</c> of <c>MetaWebSearchOutput</c>.</summary>
public sealed class MetaWebSearchAction
{
    /// <summary><c>search</c>, <c>openPage</c> or <c>findInPage</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>The query of a <c>search</c> action.</summary>
    [JsonPropertyName("query")]
    public string? Query { get; set; }

    /// <summary>The queries of a <c>search</c> action.</summary>
    [JsonPropertyName("queries")]
    public IReadOnlyList<string>? Queries { get; set; }

    /// <summary>The URL of an <c>openPage</c> or <c>findInPage</c> action.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The pattern of a <c>findInPage</c> action.</summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }
}

/// <summary>A source of a web search call: a <c>url</c> or an <c>api</c>.</summary>
public sealed class MetaWebSearchSource
{
    /// <summary><c>url</c> or <c>api</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>The URL of a <c>url</c> source.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The name of an <c>api</c> source.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

/// <summary>The output of the <c>meta.web_search</c> tool. Maps to <c>MetaWebSearchOutput</c>.</summary>
public sealed class MetaWebSearchOutput
{
    /// <summary>What the model did in this call.</summary>
    [JsonPropertyName("action")]
    public MetaWebSearchAction? Action { get; set; }

    /// <summary>The retrieved sources.</summary>
    [JsonPropertyName("sources")]
    public IReadOnlyList<MetaWebSearchSource>? Sources { get; set; }
}

/// <summary>Tools that Meta runs for the model on the Responses API. Maps to <c>metaTools</c>.</summary>
public static class MetaTools
{
    // Maps to `metaWebSearchInputSchema` and `metaWebSearchOutputSchema`.
    private const string WebSearchInput = """{"type":"object","properties":{}}""";

    private const string WebSearchOutput =
        """{"type":"object","properties":{"action":{"anyOf":[{"type":"object","properties":{"type":{"const":"search"},"query":{"type":"string"},"queries":{"type":"array","items":{"type":"string"}}},"required":["type"]},{"type":"object","properties":{"type":{"const":"openPage"},"url":{"type":["string","null"]}},"required":["type"]},{"type":"object","properties":{"type":{"const":"findInPage"},"url":{"type":["string","null"]},"pattern":{"type":["string","null"]}},"required":["type"]}]},"sources":{"type":"array","items":{"anyOf":[{"type":"object","properties":{"type":{"const":"url"},"url":{"type":"string"}},"required":["type","url"]},{"type":"object","properties":{"type":{"const":"api"},"name":{"type":"string"}},"required":["type","name"]}]}}}}""";

    /// <summary>
    /// Grounds responses in web search results with citations. Supported by the reasoning models on the Responses API.
    /// The output of a call is a <see cref="MetaWebSearchOutput"/>. Maps to <c>webSearch</c> (<c>metaWebSearch</c>).
    /// </summary>
    public static Tool WebSearch(MetaWebSearchToolOptions? options = null)
    {
        var args = new JsonObject();
        if (options?.SearchContextSize is { } size)
        {
            args["searchContextSize"] = size;
        }

        if (options?.UserLocation is { } location)
        {
            var userLocation = new JsonObject { ["type"] = "approximate" };
            Set(userLocation, "country", location.Country);
            Set(userLocation, "city", location.City);
            Set(userLocation, "region", location.Region);
            Set(userLocation, "timezone", location.Timezone);
            args["userLocation"] = userLocation;
        }

        var tool = Tool.ProviderDefined(
            "meta.web_search",
            "web_search",
            JsonStrings.SerializeToElement(args),
            Schema(WebSearchInput)
        );
        tool.OutputSchema = Schema(WebSearchOutput);
        tool.IsProviderExecuted = true;
        return tool;
    }

    private static JsonElement Schema(string schema)
    {
#pragma warning disable RS0030 // An SDK constant.
        using var document = JsonStrings.ParseDocument(schema);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    private static void Set(JsonObject target, string name, string? value)
    {
        if (value != null)
        {
            target[name] = value;
        }
    }
}
