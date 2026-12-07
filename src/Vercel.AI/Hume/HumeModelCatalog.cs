// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Hume;

/// <summary>Known options accepted under <c>providerOptions.hume</c>. Maps to <c>humeProviderOptions</c>.</summary>
internal static class HumeProviderOptions
{
    /// <summary>Maps to <c>humeProviderOptions.speech</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["context"] = new(
                "Context for the speech synthesis request. Can be either a generationId for retrieving a previous generation, or a list of utterances to synthesize."
            ),
        };
}

/// <summary>Hume model catalog. Maps to <c>hume-model-catalog.ts</c>.</summary>
internal static class HumeModelCatalog
{
    /// <summary>Hume has no selectable model id. Maps to <c>humeSpeechModelIds</c>, which preserves the empty-string identity.</summary>
    internal static readonly IReadOnlyList<string> HumeSpeechModelIds = [""];

    /// <summary>Entries of every known model id. Maps to <c>humeModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        HumeSpeechModelIds.ToDictionary(
            id => id,
            GetHumeSpeechModelEntry,
            StringComparer.Ordinal
        );

    /// <summary>
    /// Returns the entry of a speech model. Maps to <c>getHumeSpeechModelEntry</c>. Upstream also declares
    /// <c>instructions</c>, <c>speed</c> and <c>outputFormats</c>; the shared speech capabilities only hold
    /// <c>instructions</c>.
    /// </summary>
    internal static ModelEntry<object> GetHumeSpeechModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Speech = new SpeechCapabilities { Instructions = ModelCapability.Supported },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Speech = new Dictionary<string, ModelCapability>
                {
                    ["context"] = ModelCapability.Supported,
                },
            },
        };
}
