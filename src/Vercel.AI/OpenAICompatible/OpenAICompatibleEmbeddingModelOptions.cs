// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAICompatible;

/// <summary>
/// OpenAI-compatible embedding options, sent under <c>openaiCompatible</c>. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAICompatibleEmbeddingModelOptions</c>.
/// </summary>
public sealed class OpenAICompatibleEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The number of dimensions of the output embeddings.</summary>
    public int? Dimensions { get; set; }

    /// <summary>An identifier of your end user, which helps the provider to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "dimensions", Dimensions);
        ProviderOptionsJson.Set(json, "user", User);

        return ProviderOptionsJson.Wrap("openaiCompatible", json);
    }
}
