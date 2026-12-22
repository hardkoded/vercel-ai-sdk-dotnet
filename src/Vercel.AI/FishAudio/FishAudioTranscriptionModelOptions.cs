// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.FishAudio;

/// <summary>
/// Fish Audio transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FishAudioTranscriptionModelOptions</c>.
/// </summary>
public sealed class FishAudioTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Language hint. Auto-detection overrides it.</summary>
    public string? Language { get; set; }

    /// <summary>Skips precise timestamps. Defaults to <c>false</c>.</summary>
    public bool? IgnoreTimestamps { get; set; }

    /// <summary>Returns the options under <c>fishAudio</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Language is { } languageValue)
        {
            json["language"] = languageValue;
        }

        if (IgnoreTimestamps is { } ignoreTimestampsValue)
        {
            json["ignoreTimestamps"] = ignoreTimestampsValue;
        }

        return ProviderOptionsJson.Wrap(FishAudioProvider.ProviderOptionsKey, json);
    }
}
