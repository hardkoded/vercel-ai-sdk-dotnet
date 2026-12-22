// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Groq;

/// <summary>
/// Groq transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GroqTranscriptionModelOptions</c> of
/// <c>groq-transcription-model-options.ts</c>.
/// </summary>
public sealed class GroqTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(GroqProvider.ProviderId, ToJson());

    /// <summary>Language of the input audio, as an ISO-639-1 code.</summary>
    public string? Language { get; set; }

    /// <summary>Text to guide the model's style or to continue an earlier segment.</summary>
    public string? Prompt { get; set; }

    /// <summary>Response format, such as <c>json</c>, <c>text</c> or <c>verbose_json</c>.</summary>
    public string? ResponseFormat { get; set; }

    /// <summary>Sampling temperature between 0 and 1.</summary>
    public double? Temperature { get; set; }

    /// <summary>Timestamp granularities, such as <c>word</c> or <c>segment</c>.</summary>
    public IReadOnlyList<string>? TimestampGranularities { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (Language is { } languageValue)
        {
            json["language"] = languageValue;
        }

        if (Prompt is { } promptValue)
        {
            json["prompt"] = promptValue;
        }

        if (ResponseFormat is { } responseFormatValue)
        {
            json["responseFormat"] = responseFormatValue;
        }

        if (Temperature is { } temperatureValue)
        {
            json["temperature"] = temperatureValue;
        }

        if (TimestampGranularities is { } timestampGranularitiesValue)
        {
            json["timestampGranularities"] = ProviderOptionsJson.Strings(
                timestampGranularitiesValue
            );
        }

        return json;
    }
}
