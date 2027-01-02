// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Transcription output formatting. Maps to the <c>mode</c> enum.</summary>
public enum GoogleTranscriptionMode
{
    /// <summary><c>SMART</c>: cleaned up and structured.</summary>
    Smart,

    /// <summary><c>VERBATIM</c>: the literal transcript.</summary>
    Verbatim,
}

/// <summary>Server-side voice activity detection. Maps to <c>automaticActivityDetection</c>.</summary>
public sealed class GoogleAutomaticActivityDetection
{
    /// <summary>Transcribes the whole stream as one turn, for push-to-talk input.</summary>
    public bool? Disabled { get; set; }
}

/// <summary>Options of live transcription. Maps to <c>streaming</c>.</summary>
public sealed class GoogleTranscriptionStreamingOptions
{
    /// <summary>Voice activity detection, which splits the audio at pauses.</summary>
    public GoogleAutomaticActivityDetection? AutomaticActivityDetection { get; set; }
}

/// <summary>Builds the wire JSON the Google and Vertex Gemini transcription options share.</summary>
internal static class GoogleTranscriptionOptionsJson
{
    /// <summary>Maps to <c>googleVertexGeminiTranscriptionModelOptions</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, OptionValidator> VertexGeminiShape =
        new Dictionary<string, OptionValidator>
        {
            ["languageCodes"] = ProviderOptionShape.ArrayOf(ProviderOptionShape.String()),
            ["customVocabulary"] = ProviderOptionShape.ArrayOf(ProviderOptionShape.String()),
            ["wordTimestamp"] = ProviderOptionShape.Boolean(),
            ["diarization"] = ProviderOptionShape.Boolean(),
            ["mode"] = ProviderOptionShape.Enum("SMART", "VERBATIM"),
            ["streaming"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>
                {
                    ["automaticActivityDetection"] = ProviderOptionShape.ObjectOf(
                        new Dictionary<string, OptionValidator>
                        {
                            ["disabled"] = ProviderOptionShape.Boolean(),
                        }
                    ),
                }
            ),
        };

    /// <summary>Maps to <c>googleTranscriptionModelOptions</c>: the Vertex options and <c>store</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, OptionValidator> Shape = new Dictionary<
        string,
        OptionValidator
    >(VertexGeminiShape.ToDictionary(pair => pair.Key, pair => pair.Value))
    {
        ["store"] = ProviderOptionShape.Boolean(),
    };

    /// <summary>
    /// Returns the options of the first of <paramref name="providers"/> that has any, or null. Maps to
    /// <c>parseProviderOptions</c>, called for each name in turn.
    /// </summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    internal static JsonElement? Parse(
        JsonElement providerOptions,
        IReadOnlyDictionary<string, OptionValidator> shape,
        params string[] providers
    )
    {
        if (providerOptions.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (var provider in providers)
        {
            if (
                !providerOptions.TryGetProperty(provider, out var value)
                || value.ValueKind == JsonValueKind.Null
            )
            {
                continue;
            }

            return ProviderOptionShape.Parse(value, shape, false, out var error)
                ?? throw new InvalidArgumentException(
                    "providerOptions",
                    value,
                    "invalid " + provider + " provider options: " + error
                );
        }

        return null;
    }

    internal static JsonObject Build(
        IReadOnlyList<string>? languageCodes,
        IReadOnlyList<string>? customVocabulary,
        bool? wordTimestamp,
        bool? diarization,
        GoogleTranscriptionMode? mode,
        GoogleTranscriptionStreamingOptions? streaming
    )
    {
        var json = new JsonObject();
        if (languageCodes is not null)
        {
            json["languageCodes"] = ProviderOptionsJson.Strings(languageCodes);
        }

        if (customVocabulary is not null)
        {
            json["customVocabulary"] = ProviderOptionsJson.Strings(customVocabulary);
        }

        ProviderOptionsJson.Set(json, "wordTimestamp", wordTimestamp);
        ProviderOptionsJson.Set(json, "diarization", diarization);
        if (mode is { } value)
        {
            json["mode"] = ProviderOptionsJson.Upper(value);
        }

        if (streaming is not null)
        {
            var node = new JsonObject();
            if (streaming.AutomaticActivityDetection is { } detection)
            {
                var detectionNode = new JsonObject();
                ProviderOptionsJson.Set(detectionNode, "disabled", detection.Disabled);
                node["automaticActivityDetection"] = detectionNode;
            }

            json["streaming"] = node;
        }

        return json;
    }
}

/// <summary>
/// Google transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GoogleTranscriptionModelOptions</c>.
/// </summary>
public sealed class GoogleTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>BCP-47 hints about the languages in the audio. Detected when omitted.</summary>
    public IReadOnlyList<string>? LanguageCodes { get; set; }

    /// <summary>Phrases that bias recognition toward specific terms.</summary>
    public IReadOnlyList<string>? CustomVocabulary { get; set; }

    /// <summary>Enables word-level timestamps.</summary>
    public bool? WordTimestamp { get; set; }

    /// <summary>Enables speaker diarization.</summary>
    public bool? Diarization { get; set; }

    /// <summary>Output formatting. The default is <see cref="GoogleTranscriptionMode.Verbatim"/>.</summary>
    public GoogleTranscriptionMode? Mode { get; set; }

    /// <summary>Whether the server keeps the interaction. The server default is <see langword="true"/>. Live transcription models do not use it.</summary>
    public bool? Store { get; set; }

    /// <summary>Options of live transcription models.</summary>
    public GoogleTranscriptionStreamingOptions? Streaming { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = GoogleTranscriptionOptionsJson.Build(
            LanguageCodes,
            CustomVocabulary,
            WordTimestamp,
            Diarization,
            Mode,
            Streaming
        );
        ProviderOptionsJson.Set(json, "store", Store);
        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}

/// <summary>
/// Options of Gemini transcription models on Vertex, sent under <c>googleVertex</c>. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>GoogleVertexTranscriptionModelGeminiOptions</c>.
/// </summary>
public sealed class GoogleVertexTranscriptionModelGeminiOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>BCP-47 hints about the languages in the audio. Detected when omitted.</summary>
    public IReadOnlyList<string>? LanguageCodes { get; set; }

    /// <summary>Phrases that bias recognition toward specific terms.</summary>
    public IReadOnlyList<string>? CustomVocabulary { get; set; }

    /// <summary>Enables word-level timestamps.</summary>
    public bool? WordTimestamp { get; set; }

    /// <summary>Enables speaker diarization.</summary>
    public bool? Diarization { get; set; }

    /// <summary>Output formatting. The default is <see cref="GoogleTranscriptionMode.Verbatim"/>.</summary>
    public GoogleTranscriptionMode? Mode { get; set; }

    /// <summary>Options of live transcription models.</summary>
    public GoogleTranscriptionStreamingOptions? Streaming { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions() =>
        ProviderOptionsJson.Wrap(
            "googleVertex",
            GoogleTranscriptionOptionsJson.Build(
                LanguageCodes,
                CustomVocabulary,
                WordTimestamp,
                Diarization,
                Mode,
                Streaming
            )
        );
}
