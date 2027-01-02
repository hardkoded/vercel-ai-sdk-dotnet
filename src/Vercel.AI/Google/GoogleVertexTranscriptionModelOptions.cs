// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// Vertex Speech-to-Text (Chirp) transcription options, sent under <c>googleVertex</c>. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GoogleVertexTranscriptionModelOptions</c>.
/// </summary>
public sealed class GoogleVertexTranscriptionModelOptions : SharedProviderOptions
{
    /// <summary>Maps to <c>googleVertexTranscriptionProviderOptionsSchema</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, OptionValidator> Shape = new Dictionary<
        string,
        OptionValidator
    >
    {
        ["languageCodes"] = ProviderOptionShape.ArrayOf(ProviderOptionShape.String()),
        ["enableAutomaticPunctuation"] = ProviderOptionShape.Boolean(),
        ["enableWordTimeOffsets"] = ProviderOptionShape.Boolean(),
        ["region"] = ProviderOptionShape.String(),
    };

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>BCP-47 codes to recognize, or <c>auto</c>. The default is <c>auto</c>.</summary>
    public IReadOnlyList<string>? LanguageCodes { get; set; }

    /// <summary>Adds punctuation. The default is true.</summary>
    public bool? EnableAutomaticPunctuation { get; set; }

    /// <summary>Includes word-level timestamps. The default is true.</summary>
    public bool? EnableWordTimeOffsets { get; set; }

    /// <summary>The Speech-to-Text region. The default is the provider location.</summary>
    public string? Region { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (LanguageCodes is { } languageCodes)
        {
            json["languageCodes"] = ProviderOptionsJson.Strings(languageCodes);
        }

        ProviderOptionsJson.Set(json, "enableAutomaticPunctuation", EnableAutomaticPunctuation);
        ProviderOptionsJson.Set(json, "enableWordTimeOffsets", EnableWordTimeOffsets);
        ProviderOptionsJson.Set(json, "region", Region);

        return ProviderOptionsJson.Wrap("googleVertex", json);
    }
}
