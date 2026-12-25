// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>Whether the transcript keeps disfluencies. Maps to the <c>transcriptMode</c> enum.</summary>
public enum CohereTranscriptMode
{
    /// <summary><c>verbatim</c>: the transcript as spoken.</summary>
    Verbatim,

    /// <summary><c>clean</c>: removes disfluencies such as filler words and repetitions.</summary>
    Clean,
}

/// <summary>
/// Cohere transcription options, assigned to <c>ProviderOptions</c> as they are or read from <c>providerOptions.cohere</c>. Maps to <c>CohereTranscriptionModelOptions</c> of
/// <c>cohere-transcription-model-options.ts</c>.
/// </summary>
public sealed class CohereTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// The language of the audio as an ISO-639-1 code, such as <c>en</c>, or <c>auto</c> to let the model detect it.
    /// Cohere requires a language for every request. Transcribe 2 models default to <c>auto</c>. Earlier models do not
    /// detect the language, so this option is required for them.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>The sampling temperature, between 0 and 1.</summary>
    public double? Temperature { get; set; }

    /// <summary>
    /// <c>verbatim</c> keeps the transcript as spoken. <c>clean</c> removes disfluencies such as filler words and
    /// repetitions. Only Transcribe 2 models support <c>clean</c>. Defaults to <c>verbatim</c>.
    /// </summary>
    public CohereTranscriptMode? TranscriptMode { get; set; }

    /// <summary>Validates the options and returns them under <c>cohere</c>.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value Cohere does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Temperature is < 0 or > 1)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "temperature",
                "temperature must be between 0 and 1."
            );
        }

        var json = new JsonObject();
        if (Language is not null)
        {
            json["language"] = Language;
        }

        if (Temperature is { } temperature)
        {
            json["temperature"] = temperature;
        }

        if (TranscriptMode is { } mode)
        {
            json["transcriptMode"] = mode.ToString().ToLowerInvariant();
        }

        return new Dictionary<string, JsonElement>
        {
            [CohereProvider.ProviderName] = JsonSerializer.SerializeToElement(json),
        };
    }

    /// <summary>
    /// Reads and validates <c>providerOptions.cohere</c>. Returns null when the namespace is missing. Maps to
    /// <c>parseProviderOptions</c> with <c>cohereTranscriptionModelOptionsSchema</c>.
    /// </summary>
    internal static CohereTranscriptionModelOptions? Parse(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty("cohere", out var cohere)
            || cohere.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (cohere.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("expected an object", cohere);
        }

        var options = new CohereTranscriptionModelOptions();
        foreach (var property in cohere.EnumerateObject())
        {
            var value = property.Value;
            if (value.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            switch (property.Name)
            {
                case "language":
                    options.Language =
                        value.ValueKind == JsonValueKind.String
                            ? value.GetStringValue()
                            : throw Invalid("language must be a string", value);
                    break;
                case "temperature":
                    options.Temperature =
                        value.ValueKind == JsonValueKind.Number
                        && value.GetDouble() is >= 0 and <= 1
                            ? value.GetDouble()
                            : throw Invalid("temperature must be a number between 0 and 1", value);
                    break;
                case "transcriptMode":
                    options.TranscriptMode =
                        value.ValueKind == JsonValueKind.String
                        && value.GetStringValue() is "verbatim" or "clean"
                            ? (
                                value.GetStringValue() == "clean"
                                    ? CohereTranscriptMode.Clean
                                    : CohereTranscriptMode.Verbatim
                            )
                            : throw Invalid("transcriptMode must be verbatim or clean", value);
                    break;
            }
        }

        return options;
    }

    private static TypeValidationException Invalid(string message, JsonElement value) =>
        new("Invalid Cohere transcription provider options: " + message + ".", value.Clone());
}
