// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Perplexity;

/// <summary>How a Perplexity decision model gathers evidence. Maps to the <c>mode</c> enum.</summary>
public enum PerplexityDecisionMode
{
    /// <summary><c>web_grounding</c>: searches the web before answering the questions.</summary>
    WebGrounding,
}

/// <summary>
/// Call-level options of Perplexity decision models. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>PerplexityDecisionModelOptions</c> of <c>perplexity-decision-model-options.ts</c>.
/// </summary>
public sealed class PerplexityDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Searches the web before answering the questions.</summary>
    public PerplexityDecisionMode? Mode { get; set; }

    /// <summary>The maximum age in seconds of a fetched page. It does not filter search results.</summary>
    public long? MaxStaleness { get; set; }

    /// <summary>Validates the options and builds the <c>perplexity</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException"><see cref="MaxStaleness"/> is negative.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (MaxStaleness is < 0)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                MaxStaleness,
                "maxStaleness must be a non-negative integer."
            );
        }

        var json = new JsonObject();
        if (Mode is { } mode)
        {
            json["mode"] = ProviderOptionsJson.Lower(mode);
        }

        if (MaxStaleness is { } maxStaleness)
        {
            json["maxStaleness"] = maxStaleness;
        }

        return ProviderOptionsJson.Wrap("perplexity", json);
    }
}
