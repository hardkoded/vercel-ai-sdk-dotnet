// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Serialization;

namespace Vercel.AI.OpenAI;

/// <summary>
/// The action of a <see cref="OpenAITools.WebSearch"/> call: <c>search</c>, <c>openPage</c>, or <c>findInPage</c>. Maps to
/// <c>action</c> of <c>webSearchOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchAction
{
    /// <summary><c>search</c>, <c>openPage</c>, or <c>findInPage</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>The search query of a <c>search</c> action. Upstream deprecates it in favor of <see cref="Queries"/>.</summary>
    [JsonPropertyName("query")]
    public string? Query { get; set; }

    /// <summary>The search queries of a <c>search</c> action.</summary>
    [JsonPropertyName("queries")]
    public IReadOnlyList<string>? Queries { get; set; }

    /// <summary>The URL of the page an <c>openPage</c> action opened or a <c>findInPage</c> action searched.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The pattern or text a <c>findInPage</c> action searched for.</summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }
}

/// <summary>
/// One result of a <see cref="OpenAITools.WebSearch"/> call: an <c>imageResult</c> or a <c>textResult</c>. Maps to an entry
/// of <c>results</c> in <c>webSearchOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchResult
{
    /// <summary><c>imageResult</c> or <c>textResult</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>The canonical image URL of an <c>imageResult</c>.</summary>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    /// <summary>The website where the image of an <c>imageResult</c> was found.</summary>
    [JsonPropertyName("sourceWebsiteUrl")]
    public string? SourceWebsiteUrl { get; set; }

    /// <summary>The thumbnail URL of an <c>imageResult</c>.</summary>
    [JsonPropertyName("thumbnailUrl")]
    public string? ThumbnailUrl { get; set; }

    /// <summary>A short caption or description of an <c>imageResult</c>.</summary>
    [JsonPropertyName("caption")]
    public string? Caption { get; set; }

    /// <summary>The indexed original width of an <c>imageResult</c>, in pixels.</summary>
    [JsonPropertyName("imageWidth")]
    public double? ImageWidth { get; set; }

    /// <summary>The indexed original height of an <c>imageResult</c>, in pixels.</summary>
    [JsonPropertyName("imageHeight")]
    public double? ImageHeight { get; set; }

    /// <summary>The indexed thumbnail width of an <c>imageResult</c>, in pixels.</summary>
    [JsonPropertyName("thumbnailWidth")]
    public double? ThumbnailWidth { get; set; }

    /// <summary>The indexed thumbnail height of an <c>imageResult</c>, in pixels.</summary>
    [JsonPropertyName("thumbnailHeight")]
    public double? ThumbnailHeight { get; set; }

    /// <summary>The URL of the webpage of a <c>textResult</c>.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The title of the webpage of a <c>textResult</c>.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>The snippet of the webpage of a <c>textResult</c>.</summary>
    [JsonPropertyName("snippet")]
    public string? Snippet { get; set; }
}

/// <summary>
/// A source the model cites for a <see cref="OpenAITools.WebSearch"/> call: a <c>url</c> or an <c>api</c>. Maps to an entry
/// of <c>sources</c> in <c>webSearchOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchSource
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

/// <summary>
/// The output of the <see cref="OpenAITools.WebSearch"/> tool. Read it with <c>GetOutput&lt;OpenAIWebSearchOutput&gt;()</c>
/// on a tool result that is not an error. Maps to <c>webSearchOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchOutput
{
    /// <summary>What the model did in this call.</summary>
    [JsonPropertyName("action")]
    public OpenAIWebSearchAction? Action { get; set; }

    /// <summary>
    /// The results of the search. Present when <c>web_search_call.results</c> is included in the response, as it is when
    /// <see cref="OpenAIWebSearchToolOptions.SearchContentTypes"/> contains <c>image</c>.
    /// </summary>
    [JsonPropertyName("results")]
    public IReadOnlyList<OpenAIWebSearchResult>? Results { get; set; }

    /// <summary>The sources the model cites for this call.</summary>
    [JsonPropertyName("sources")]
    public IReadOnlyList<OpenAIWebSearchSource>? Sources { get; set; }
}
