// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Serialization;

namespace Vercel.AI.OpenAI;

/// <summary>
/// The action of a <c>web_search_preview</c> call: <c>search</c>, <c>openPage</c>, or <c>findInPage</c>. Maps to
/// <c>action</c> of <c>webSearchPreviewOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchPreviewAction
{
    /// <summary><c>search</c>, <c>openPage</c>, or <c>findInPage</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    /// <summary>The search query of a <c>search</c> action.</summary>
    [JsonPropertyName("query")]
    public string? Query { get; set; }

    /// <summary>The URL of the page an <c>openPage</c> action opened or a <c>findInPage</c> action searched.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The pattern or text a <c>findInPage</c> action searched for.</summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }
}

/// <summary>
/// The output of the <c>web_search_preview</c> tool. Read it with <c>GetOutput&lt;OpenAIWebSearchPreviewOutput&gt;()</c>
/// on a tool result that is not an error. Maps to <c>webSearchPreviewOutputSchema</c>.
/// </summary>
public sealed class OpenAIWebSearchPreviewOutput
{
    /// <summary>What the model did in this call.</summary>
    [JsonPropertyName("action")]
    public OpenAIWebSearchPreviewAction? Action { get; set; }
}
