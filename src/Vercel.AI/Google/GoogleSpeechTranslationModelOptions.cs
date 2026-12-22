// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>
/// Google speech translation options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GoogleSpeechTranslationModelOptions</c>.
/// </summary>
public sealed class GoogleSpeechTranslationModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Echoes input audio that is already in the target language instead of producing silence.</summary>
    public bool? EchoTargetLanguage { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "echoTargetLanguage", EchoTargetLanguage);

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}
