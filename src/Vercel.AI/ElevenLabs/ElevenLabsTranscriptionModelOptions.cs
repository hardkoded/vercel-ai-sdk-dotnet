// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.ElevenLabs;

/// <summary>The granularity of transcript timestamps. Maps to the <c>timestampsGranularity</c> enum.</summary>
public enum ElevenLabsTimestampsGranularity
{
    /// <summary><c>none</c>.</summary>
    None,

    /// <summary><c>word</c>.</summary>
    Word,

    /// <summary><c>character</c>.</summary>
    Character,
}

/// <summary>The format of the audio file. Maps to the <c>fileFormat</c> enum.</summary>
public enum ElevenLabsFileFormat
{
    /// <summary><c>pcm_s16le_16</c>: 16-bit PCM at 16 kHz, mono, little endian.</summary>
    PcmS16le16,

    /// <summary><c>other</c>: any other format.</summary>
    Other,
}

/// <summary>When the realtime transcript is committed. Maps to the <c>commitStrategy</c> enum.</summary>
public enum ElevenLabsCommitStrategy
{
    /// <summary><c>manual</c>.</summary>
    Manual,

    /// <summary><c>vad</c>: voice activity detection.</summary>
    Vad,

    /// <summary><c>turn_prediction</c>: the model predicts that the speaker has finished their turn. <c>scribe_v3_live</c> only.</summary>
    TurnPrediction,
}

/// <summary>How numbers are written in a batch transcript. Maps to the <c>numbersFormat</c> enum.</summary>
public enum ElevenLabsNumbersFormat
{
    /// <summary><c>digits</c>, for example <c>42</c>.</summary>
    Digits,

    /// <summary><c>words</c>, for example <c>forty-two</c>.</summary>
    Words,
}

/// <summary>How redacted entities are written. Maps to the <c>entityRedactionMode</c> enum.</summary>
public enum ElevenLabsEntityRedactionMode
{
    /// <summary><c>redacted</c>: <c>{REDACTED}</c>.</summary>
    Redacted,

    /// <summary><c>entity_type</c>: <c>{EMAIL_ADDRESS}</c>.</summary>
    EntityType,

    /// <summary><c>enumerated_entity_type</c>: <c>{EMAIL_ADDRESS_0}</c>. The API default.</summary>
    EnumeratedEntityType,
}

/// <summary>Options for realtime transcription. Maps to <c>streaming</c> of <c>ElevenLabsTranscriptionModelOptions</c>.</summary>
public sealed class ElevenLabsTranscriptionStreamingOptions
{
    /// <summary>When the transcript is committed.</summary>
    public ElevenLabsCommitStrategy? CommitStrategy { get; set; }

    /// <summary>Whether each word is labelled with its speaker. <c>scribe_v3_live</c> only.</summary>
    public bool? Diarize { get; set; }

    /// <summary>Whether ElevenLabs logs the session.</summary>
    public bool? EnableLogging { get; set; }

    /// <summary>
    /// Entities to detect in each committed transcript: <c>all</c>, a category such as <c>pii</c>, or entity types such as
    /// <c>email_address</c>. <c>scribe_v3_live</c> only.
    /// </summary>
    public IReadOnlyList<string>? EntityDetection { get; set; }

    /// <summary>Entities to redact from each committed transcript. Takes the values of <see cref="EntityDetection"/>. <c>scribe_v3_live</c> only.</summary>
    public IReadOnlyList<string>? EntityRedaction { get; set; }

    /// <summary>How redacted entities are written.</summary>
    public ElevenLabsEntityRedactionMode? EntityRedactionMode { get; set; }

    /// <summary>Whether background audio is filtered out.</summary>
    public bool? FilterBackgroundAudio { get; set; }

    /// <summary>Whether the detected language is returned.</summary>
    public bool? IncludeLanguageDetection { get; set; }

    /// <summary>Whether word timestamps are returned.</summary>
    public bool? IncludeTimestamps { get; set; }

    /// <summary>Up to 50 key terms of at most 20 characters each.</summary>
    public IReadOnlyList<string>? Keyterms { get; set; }

    /// <summary>Silence in milliseconds (50 to 2000) that commits a transcript.</summary>
    public int? MinSilenceDurationMs { get; set; }

    /// <summary>Speech in milliseconds (50 to 2000) that counts as speech.</summary>
    public int? MinSpeechDurationMs { get; set; }

    /// <summary>Whether to follow speakers who switch languages. <c>scribe_v3_live</c> only.</summary>
    public bool? MultilangMode { get; set; }

    /// <summary>Whether disfluencies are left out.</summary>
    public bool? NoVerbatim { get; set; }

    /// <summary>The text that came before the audio.</summary>
    public string? PreviousText { get; set; }

    /// <summary>Other languages the speaker may use.</summary>
    public IReadOnlyList<string>? SecondaryLanguages { get; set; }

    /// <summary>An instruction of 1 to 2000 characters that ElevenLabs applies to each committed transcript. <c>scribe_v3_live</c> only.</summary>
    public string? TranscriptEdit { get; set; }

    /// <summary>Seconds of silence (0.3 to 3) that commit a transcript with voice activity detection.</summary>
    public double? VadSilenceThresholdSecs { get; set; }

    /// <summary>Voice activity threshold, between 0.1 and 0.9.</summary>
    public double? VadThreshold { get; set; }
}

/// <summary>
/// ElevenLabs transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>ElevenLabsTranscriptionModelOptions</c> of <c>elevenlabs-transcription-model-options.ts</c>. Explicit
/// <c>null</c> values of a raw dictionary count as absent, like <c>nullish()</c>. Unknown keys are ignored, like zod.
/// </summary>
public sealed class ElevenLabsTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The language of the audio, as an ISO 639-1 or ISO 639-3 code.</summary>
    public string? LanguageCode { get; set; }

    /// <summary>Whether audio events such as laughter are tagged. Defaults to true.</summary>
    public bool? TagAudioEvents { get; set; }

    /// <summary>The number of speakers in the audio, between 1 and 32.</summary>
    public int? NumSpeakers { get; set; }

    /// <summary>The granularity of timestamps. Defaults to <c>word</c>.</summary>
    public ElevenLabsTimestampsGranularity? TimestampsGranularity { get; set; }

    /// <summary>Whether speakers are identified. Defaults to true.</summary>
    public bool? Diarize { get; set; }

    /// <summary>The format of the audio file. Defaults to <c>other</c>.</summary>
    public ElevenLabsFileFormat? FileFormat { get; set; }

    /// <summary>The URL of the audio to transcribe, instead of the uploaded audio.</summary>
    public string? SourceUrl { get; set; }

    /// <summary>How numbers are written in the transcript. <c>scribe_v3</c> only.</summary>
    public ElevenLabsNumbersFormat? NumbersFormat { get; set; }

    /// <summary>ISO 639-1 or ISO 639-3 codes of other languages that may be spoken. <c>scribe_v3</c> only.</summary>
    public IReadOnlyList<string>? SecondaryLanguageCodes { get; set; }

    /// <summary>Options for realtime transcription.</summary>
    public ElevenLabsTranscriptionStreamingOptions? Streaming { get; set; }

    /// <summary>Validates the options and returns them under <c>elevenlabs</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong shape or is out of range.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        json.Set("languageCode", LanguageCode);
        json.Set("tagAudioEvents", TagAudioEvents);
        json.Set("numSpeakers", NumSpeakers);
        json.Set("timestampsGranularity", TimestampsGranularity?.ToString().ToLowerInvariant());
        json.Set("diarize", Diarize);
        json.Set(
            "fileFormat",
            FileFormat switch
            {
                ElevenLabsFileFormat.PcmS16le16 => "pcm_s16le_16",
                ElevenLabsFileFormat.Other => "other",
                _ => null,
            }
        );
        json.Set("sourceUrl", SourceUrl);
        json.Set("numbersFormat", NumbersFormat?.ToString().ToLowerInvariant());
        json.Set("secondaryLanguageCodes", SecondaryLanguageCodes);
        if (Streaming is { } streaming)
        {
            var streamingJson = new JsonObject();
            streamingJson.Set(
                "commitStrategy",
                streaming.CommitStrategy switch
                {
                    ElevenLabsCommitStrategy.Manual => "manual",
                    ElevenLabsCommitStrategy.Vad => "vad",
                    ElevenLabsCommitStrategy.TurnPrediction => "turn_prediction",
                    _ => null,
                }
            );
            streamingJson.Set("diarize", streaming.Diarize);
            streamingJson.Set("entityDetection", streaming.EntityDetection);
            streamingJson.Set("entityRedaction", streaming.EntityRedaction);
            streamingJson.Set(
                "entityRedactionMode",
                streaming.EntityRedactionMode switch
                {
                    ElevenLabsEntityRedactionMode.Redacted => "redacted",
                    ElevenLabsEntityRedactionMode.EntityType => "entity_type",
                    ElevenLabsEntityRedactionMode.EnumeratedEntityType => "enumerated_entity_type",
                    _ => null,
                }
            );
            streamingJson.Set("enableLogging", streaming.EnableLogging);
            streamingJson.Set("filterBackgroundAudio", streaming.FilterBackgroundAudio);
            streamingJson.Set("includeLanguageDetection", streaming.IncludeLanguageDetection);
            streamingJson.Set("includeTimestamps", streaming.IncludeTimestamps);
            streamingJson.Set("keyterms", streaming.Keyterms);
            streamingJson.Set("minSilenceDurationMs", streaming.MinSilenceDurationMs);
            streamingJson.Set("minSpeechDurationMs", streaming.MinSpeechDurationMs);
            streamingJson.Set("multilangMode", streaming.MultilangMode);
            streamingJson.Set("noVerbatim", streaming.NoVerbatim);
            streamingJson.Set("previousText", streaming.PreviousText);
            streamingJson.Set("secondaryLanguages", streaming.SecondaryLanguages);
            streamingJson.Set("transcriptEdit", streaming.TranscriptEdit);
            streamingJson.Set("vadSilenceThresholdSecs", streaming.VadSilenceThresholdSecs);
            streamingJson.Set("vadThreshold", streaming.VadThreshold);
            json["streaming"] = streamingJson;
        }

        var options = AudioProviderOptionsJson.Under("elevenlabs", json);
        Validate(JsonSerializer.SerializeToElement(options));
        return options;
    }

    private const string Parameter = "providerOptions.elevenlabs";

    /// <summary>Validates the <c>elevenlabs</c> entry of the provider options. Maps to <c>parseProviderOptions</c> with <c>elevenLabsTranscriptionModelOptionsSchema</c>.</summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong shape or is out of range.</exception>
    internal static void Validate(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty("elevenlabs", out var options)
            || options.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return;
        }

        if (options.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("elevenlabs", "expected an object");
        }

        Text(options, "languageCode", "languageCode");
        Boolean(options, "tagAudioEvents", "tagAudioEvents");
        Number(options, "numSpeakers", "numSpeakers", 1, 32, true);
        OneOf(options, "timestampsGranularity", ["none", "word", "character"]);
        Boolean(options, "diarize", "diarize");
        OneOf(options, "fileFormat", ["pcm_s16le_16", "other"]);
        Text(options, "sourceUrl", "sourceUrl");
        OneOf(options, "numbersFormat", ["digits", "words"]);
        Strings(options, "secondaryLanguageCodes", "secondaryLanguageCodes", null, null);

        if (!Optional(options, "streaming", out var streaming))
        {
            return;
        }

        if (streaming.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("streaming", "expected an object");
        }

        OneOf(
            streaming,
            "commitStrategy",
            ["manual", "vad", "turn_prediction"],
            "streaming.commitStrategy"
        );
        Boolean(streaming, "diarize", "streaming.diarize");
        TextOrStrings(streaming, "entityDetection", "streaming.entityDetection");
        TextOrStrings(streaming, "entityRedaction", "streaming.entityRedaction");
        OneOf(
            streaming,
            "entityRedactionMode",
            ["redacted", "entity_type", "enumerated_entity_type"],
            "streaming.entityRedactionMode"
        );
        Boolean(streaming, "enableLogging", "streaming.enableLogging");
        Boolean(streaming, "filterBackgroundAudio", "streaming.filterBackgroundAudio");
        Boolean(streaming, "includeLanguageDetection", "streaming.includeLanguageDetection");
        Boolean(streaming, "includeTimestamps", "streaming.includeTimestamps");
        Strings(streaming, "keyterms", "streaming.keyterms", 50, 20);
        Number(streaming, "minSilenceDurationMs", "streaming.minSilenceDurationMs", 50, 2000, true);
        Number(streaming, "minSpeechDurationMs", "streaming.minSpeechDurationMs", 50, 2000, true);
        Boolean(streaming, "multilangMode", "streaming.multilangMode");
        Boolean(streaming, "noVerbatim", "streaming.noVerbatim");
        Text(streaming, "previousText", "streaming.previousText");
        Strings(streaming, "secondaryLanguages", "streaming.secondaryLanguages", null, null);
        Text(streaming, "transcriptEdit", "streaming.transcriptEdit");
        if (
            Optional(streaming, "transcriptEdit", out var transcriptEdit)
            && transcriptEdit.GetStringValue()!.Length is < 1 or > 2000
        )
        {
            throw Invalid("streaming.transcriptEdit", "expected 1 to 2000 characters");
        }

        Number(
            streaming,
            "vadSilenceThresholdSecs",
            "streaming.vadSilenceThresholdSecs",
            0.3,
            3,
            false
        );
        Number(streaming, "vadThreshold", "streaming.vadThreshold", 0.1, 0.9, false);
    }

    private static bool Optional(JsonElement parent, string name, out JsonElement value)
    {
        return parent.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null;
    }

    private static void Boolean(JsonElement parent, string name, string at)
    {
        if (
            Optional(parent, name, out var value)
            && value.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
        )
        {
            throw Invalid(at, "expected a boolean");
        }
    }

    private static void Text(JsonElement parent, string name, string at)
    {
        if (Optional(parent, name, out var value) && value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(at, "expected a string");
        }
    }

    // `z.union([z.string(), z.array(z.string())])`.
    private static void TextOrStrings(JsonElement parent, string name, string at)
    {
        if (Optional(parent, name, out var value) && value.ValueKind != JsonValueKind.String)
        {
            Strings(parent, name, at, null, null);
        }
    }

    private static void Number(
        JsonElement parent,
        string name,
        string at,
        double min,
        double max,
        bool integer
    )
    {
        if (!Optional(parent, name, out var value))
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.Number)
        {
            throw Invalid(at, "expected a number");
        }

        var number = value.GetDouble();
        if (integer && number != System.Math.Floor(number))
        {
            throw Invalid(at, "expected an integer");
        }

        if (number < min || number > max)
        {
            throw Invalid(at, $"expected {min} to {max}");
        }
    }

    private static void OneOf(JsonElement parent, string name, string[] allowed, string? at = null)
    {
        if (
            Optional(parent, name, out var value)
            && (
                value.ValueKind != JsonValueKind.String
                || System.Array.IndexOf(allowed, value.GetStringValue()) < 0
            )
        )
        {
            throw Invalid(at ?? name, "expected one of " + string.Join(", ", allowed));
        }
    }

    private static void Strings(
        JsonElement parent,
        string name,
        string at,
        int? maxItems,
        int? maxLength
    )
    {
        if (!Optional(parent, name, out var value))
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid(at, "expected an array");
        }

        if (maxItems != null && value.GetArrayLength() > maxItems)
        {
            throw Invalid(at, $"expected at most {maxItems} item(s)");
        }

        foreach (var item in value.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                throw Invalid(at + "[]", "expected a string");
            }

            if (maxLength != null && item.GetStringValue()!.Length > maxLength)
            {
                throw Invalid(at + "[]", $"expected a string of at most {maxLength} characters");
            }
        }
    }

    private static InvalidArgumentError Invalid(string at, string reason) =>
        new(Parameter, null, "invalid elevenlabs provider options: " + at + ": " + reason);
}
