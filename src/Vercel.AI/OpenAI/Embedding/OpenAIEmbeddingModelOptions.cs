// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// OpenAI embedding options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAIEmbeddingModelOptions</c>.
/// </summary>
public sealed class OpenAIEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The number of dimensions of the output embeddings. <c>text-embedding-3</c> and later.</summary>
    public int? Dimensions { get; set; }

    /// <summary>An identifier of your end user, which helps OpenAI to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "dimensions", Dimensions);
        ProviderOptionsJson.Set(json, "user", User);

        return ProviderOptionsJson.Wrap("openai", json);
    }
}
