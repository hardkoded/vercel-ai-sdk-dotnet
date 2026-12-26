// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>Which passages of each document are returned. Maps to <c>relevantSpans</c>.</summary>
public sealed class CohereRelevantSpansOptions
{
    /// <summary>The minimum relevance of a span.</summary>
    public double? Threshold { get; set; }

    /// <summary>The maximum number of spans per document.</summary>
    public int? MaxSpans { get; set; }
}

/// <summary>
/// Cohere reranking options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>CohereRerankingModelOptions</c> of
/// <c>cohere-reranking-options.ts</c>.
/// </summary>
public sealed class CohereRerankingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The maximum number of tokens of a document.</summary>
    public int? MaxTokensPerDoc { get; set; }

    /// <summary>Request priority. Lower values are handled first.</summary>
    public int? Priority { get; set; }

    /// <summary>Returns the most relevant spans of each document. An empty object uses the defaults.</summary>
    public CohereRelevantSpansOptions? RelevantSpans { get; set; }

    /// <summary>Returns the options under <c>cohere</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (MaxTokensPerDoc is { } maxTokensPerDoc)
        {
            json["maxTokensPerDoc"] = maxTokensPerDoc;
        }

        if (Priority is { } priority)
        {
            json["priority"] = priority;
        }

        if (RelevantSpans is { } spans)
        {
            var spansJson = new JsonObject();
            if (spans.Threshold is { } threshold)
            {
                spansJson["threshold"] = threshold;
            }

            if (spans.MaxSpans is { } maxSpans)
            {
                spansJson["maxSpans"] = maxSpans;
            }

            json["relevantSpans"] = spansJson;
        }

        return new Dictionary<string, JsonElement>
        {
            [CohereProvider.ProviderName] = JsonStrings.SerializeToElement(json),
        };
    }
}
