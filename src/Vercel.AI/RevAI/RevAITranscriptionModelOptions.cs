// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.RevAI;

/// <summary>Type of diarization.</summary>
public enum RevAIDiarizationType
{
    /// <summary><c>standard</c>.</summary>
    Standard,

    /// <summary><c>premium</c>.</summary>
    Premium,
}

/// <summary>Model of a summary or a translation.</summary>
public enum RevAIModelTier
{
    /// <summary><c>standard</c>.</summary>
    Standard,

    /// <summary><c>premium</c>.</summary>
    Premium,
}

/// <summary>Format of a summary.</summary>
public enum RevAISummaryType
{
    /// <summary><c>paragraph</c>.</summary>
    Paragraph,

    /// <summary><c>bullets</c>.</summary>
    Bullets,
}

/// <summary>Authorization headers of a notification.</summary>
public sealed class RevAIAuthHeaders
{
    /// <summary>The <c>Authorization</c> header.</summary>
    public string? Authorization { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Authorization is { } authorizationValue)
        {
            json["Authorization"] = authorizationValue;
        }

        return json;
    }
}

/// <summary>Webhook notification when the job is complete.</summary>
public sealed class RevAINotificationConfig
{
    /// <summary>URL of the notification. Required.</summary>
    public string? Url { get; set; }

    /// <summary>Headers of the notification request.</summary>
    public RevAIAuthHeaders? AuthHeaders { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Url is { } urlValue)
        {
            json["url"] = urlValue;
        }

        if (AuthHeaders is { } authHeadersValue)
        {
            json["auth_headers"] = authHeadersValue.ToJson();
        }

        return json;
    }
}

/// <summary>A segment of the audio to transcribe.</summary>
public sealed class RevAISegment
{
    /// <summary>Start in seconds. Required.</summary>
    public double? Start { get; set; }

    /// <summary>End in seconds. Required.</summary>
    public double? End { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Start is { } startValue)
        {
            json["start"] = startValue;
        }

        if (End is { } endValue)
        {
            json["end"] = endValue;
        }

        return json;
    }
}

/// <summary>Name of a speaker.</summary>
public sealed class RevAISpeakerName
{
    /// <summary>Display name. Required.</summary>
    public string? DisplayName { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (DisplayName is { } displayNameValue)
        {
            json["display_name"] = displayNameValue;
        }

        return json;
    }
}

/// <summary>A custom vocabulary. Upstream's schema has no members.</summary>
public sealed class RevAICustomVocabulary
{
    internal JsonNode ToJson() => new JsonObject();
}

/// <summary>Summary of the transcription.</summary>
public sealed class RevAISummarizationConfig
{
    /// <summary>Model. Defaults to <c>standard</c>.</summary>
    public RevAIModelTier? Model { get; set; }

    /// <summary>Format. Defaults to <c>paragraph</c>.</summary>
    public RevAISummaryType? Type { get; set; }

    /// <summary>Custom prompt.</summary>
    public string? Prompt { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Model is { } modelValue)
        {
            json["model"] = ProviderOptionsJson.Lower(modelValue);
        }

        if (Type is { } typeValue)
        {
            json["type"] = ProviderOptionsJson.Lower(typeValue);
        }

        if (Prompt is { } promptValue)
        {
            json["prompt"] = promptValue;
        }

        return json;
    }
}

/// <summary>A translation target.</summary>
public sealed class RevAITargetLanguage
{
    /// <summary>Language code: <c>en</c>, <c>en-us</c>, <c>en-gb</c>, <c>ar</c>, <c>pt</c>, <c>pt-br</c>, <c>pt-pt</c>, <c>fr</c>, <c>fr-ca</c>, <c>es</c>, <c>es-es</c>, <c>es-la</c>, <c>it</c>, <c>ja</c>, <c>ko</c>, <c>de</c>, <c>ru</c>. Required.</summary>
    public string? Language { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Language is { } languageValue)
        {
            json["language"] = languageValue;
        }

        return json;
    }
}

/// <summary>Translation of the transcription.</summary>
public sealed class RevAITranslationConfig
{
    /// <summary>Target languages. Required.</summary>
    public IReadOnlyList<RevAITargetLanguage>? TargetLanguages { get; set; }

    /// <summary>Model. Defaults to <c>standard</c>.</summary>
    public RevAIModelTier? Model { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (TargetLanguages is { } targetLanguagesValue)
        {
            json["target_languages"] = ProviderOptionsJson.Array(targetLanguagesValue, entry =>
                entry.ToJson()
            );
        }

        if (Model is { } modelValue)
        {
            json["model"] = ProviderOptionsJson.Lower(modelValue);
        }

        return json;
    }
}

/// <summary>
/// Rev.ai transcription options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>RevaiTranscriptionModelOptions</c>.
/// </summary>
public sealed class RevAITranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Polling timeout in milliseconds. Defaults to 60000.</summary>
    public int? PollTimeoutMs { get; set; }

    /// <summary>Metadata of the job.</summary>
    public string? Metadata { get; set; }

    /// <summary>Webhook notification.</summary>
    public RevAINotificationConfig? NotificationConfig { get; set; }

    /// <summary>Deletes the job after this many seconds.</summary>
    public double? DeleteAfterSeconds { get; set; }

    /// <summary>Includes filler words and false starts.</summary>
    public bool? Verbatim { get; set; }

    /// <summary>Prioritizes the job.</summary>
    public bool? Rush { get; set; }

    /// <summary>Runs the job in test mode.</summary>
    public bool? TestMode { get; set; }

    /// <summary>Segments to transcribe.</summary>
    public IReadOnlyList<RevAISegment>? SegmentsToTranscribe { get; set; }

    /// <summary>Names of the speakers.</summary>
    public IReadOnlyList<RevAISpeakerName>? SpeakerNames { get; set; }

    /// <summary>Skips diarization.</summary>
    public bool? SkipDiarization { get; set; }

    /// <summary>Skips post-processing.</summary>
    public bool? SkipPostprocessing { get; set; }

    /// <summary>Skips punctuation.</summary>
    public bool? SkipPunctuation { get; set; }

    /// <summary>Removes disfluencies.</summary>
    public bool? RemoveDisfluencies { get; set; }

    /// <summary>Removes atmospheric sounds.</summary>
    public bool? RemoveAtmospherics { get; set; }

    /// <summary>Filters profanity.</summary>
    public bool? FilterProfanity { get; set; }

    /// <summary>Number of speaker channels.</summary>
    public int? SpeakerChannelsCount { get; set; }

    /// <summary>Expected number of speakers.</summary>
    public int? SpeakersCount { get; set; }

    /// <summary>Type of diarization.</summary>
    public RevAIDiarizationType? DiarizationType { get; set; }

    /// <summary>Id of a custom vocabulary.</summary>
    public string? CustomVocabularyId { get; set; }

    /// <summary>Custom vocabularies.</summary>
    public IReadOnlyList<RevAICustomVocabulary>? CustomVocabularies { get; set; }

    /// <summary>Strictly enforces the custom vocabulary.</summary>
    public bool? StrictCustomVocabulary { get; set; }

    /// <summary>Summary of the transcription.</summary>
    public RevAISummarizationConfig? SummarizationConfig { get; set; }

    /// <summary>Translation of the transcription.</summary>
    public RevAITranslationConfig? TranslationConfig { get; set; }

    /// <summary>Language of the audio. Defaults to <c>en</c>.</summary>
    public string? Language { get; set; }

    /// <summary>Performs forced alignment.</summary>
    public bool? ForcedAlignment { get; set; }

    /// <summary>Returns the options under <c>revai</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (PollTimeoutMs is { } pollTimeoutMsValue)
        {
            json["pollTimeoutMs"] = pollTimeoutMsValue;
        }

        if (Metadata is { } metadataValue)
        {
            json["metadata"] = metadataValue;
        }

        if (NotificationConfig is { } notificationConfigValue)
        {
            json["notification_config"] = notificationConfigValue.ToJson();
        }

        if (DeleteAfterSeconds is { } deleteAfterSecondsValue)
        {
            json["delete_after_seconds"] = deleteAfterSecondsValue;
        }

        if (Verbatim is { } verbatimValue)
        {
            json["verbatim"] = verbatimValue;
        }

        if (Rush is { } rushValue)
        {
            json["rush"] = rushValue;
        }

        if (TestMode is { } testModeValue)
        {
            json["test_mode"] = testModeValue;
        }

        if (SegmentsToTranscribe is { } segmentsToTranscribeValue)
        {
            json["segments_to_transcribe"] = ProviderOptionsJson.Array(
                segmentsToTranscribeValue,
                entry => entry.ToJson()
            );
        }

        if (SpeakerNames is { } speakerNamesValue)
        {
            json["speaker_names"] = ProviderOptionsJson.Array(speakerNamesValue, entry =>
                entry.ToJson()
            );
        }

        if (SkipDiarization is { } skipDiarizationValue)
        {
            json["skip_diarization"] = skipDiarizationValue;
        }

        if (SkipPostprocessing is { } skipPostprocessingValue)
        {
            json["skip_postprocessing"] = skipPostprocessingValue;
        }

        if (SkipPunctuation is { } skipPunctuationValue)
        {
            json["skip_punctuation"] = skipPunctuationValue;
        }

        if (RemoveDisfluencies is { } removeDisfluenciesValue)
        {
            json["remove_disfluencies"] = removeDisfluenciesValue;
        }

        if (RemoveAtmospherics is { } removeAtmosphericsValue)
        {
            json["remove_atmospherics"] = removeAtmosphericsValue;
        }

        if (FilterProfanity is { } filterProfanityValue)
        {
            json["filter_profanity"] = filterProfanityValue;
        }

        if (SpeakerChannelsCount is { } speakerChannelsCountValue)
        {
            json["speaker_channels_count"] = speakerChannelsCountValue;
        }

        if (SpeakersCount is { } speakersCountValue)
        {
            json["speakers_count"] = speakersCountValue;
        }

        if (DiarizationType is { } diarizationTypeValue)
        {
            json["diarization_type"] = ProviderOptionsJson.Lower(diarizationTypeValue);
        }

        if (CustomVocabularyId is { } customVocabularyIdValue)
        {
            json["custom_vocabulary_id"] = customVocabularyIdValue;
        }

        if (CustomVocabularies is { } customVocabulariesValue)
        {
            json["custom_vocabularies"] = ProviderOptionsJson.Array(
                customVocabulariesValue,
                entry => entry.ToJson()
            );
        }

        if (StrictCustomVocabulary is { } strictCustomVocabularyValue)
        {
            json["strict_custom_vocabulary"] = strictCustomVocabularyValue;
        }

        if (SummarizationConfig is { } summarizationConfigValue)
        {
            json["summarization_config"] = summarizationConfigValue.ToJson();
        }

        if (TranslationConfig is { } translationConfigValue)
        {
            json["translation_config"] = translationConfigValue.ToJson();
        }

        if (Language is { } languageValue)
        {
            json["language"] = languageValue;
        }

        if (ForcedAlignment is { } forcedAlignmentValue)
        {
            json["forced_alignment"] = forcedAlignmentValue;
        }

        return ProviderOptionsJson.Wrap(RevAIProvider.ProviderId, json);
    }
}
