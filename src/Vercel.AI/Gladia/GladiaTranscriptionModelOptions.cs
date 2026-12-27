// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gladia;

/// <summary>Gladia transcription provider options shape. Maps to <c>gladia-transcription-model-options.ts</c>.</summary>
internal static class GladiaTranscriptionModelOptionsSchema
{
    /// <summary>
    /// Shape of the <c>gladia</c> provider options (camelCase keys). Maps to <c>gladiaTranscriptionModelOptionsSchema</c>.
    /// Source of truth: https://api.gladia.io/openapi.json, InitTranscriptionRequest.
    /// </summary>
    public static Dictionary<string, OptionValidator> GladiaTranscriptionModelOptionsShape()
    {
        var text = ProviderOptionShape.String();
        var flag = ProviderOptionShape.Boolean();
        var number = ProviderOptionShape.Number();
        var strings = ProviderOptionShape.ArrayOf(text);
        var vocabularyEntry = ProviderOptionShape.Union(
            text,
            ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["value"] = text,
                    ["intensity"] = ProviderOptionShape.Nullish(number),
                    ["pronunciations"] = ProviderOptionShape.Nullish(strings),
                    ["language"] = ProviderOptionShape.Nullish(text),
                },
                false,
                "value"
            )
        );
        return new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["contextPrompt"] = ProviderOptionShape.Nullish(text),
            ["customVocabulary"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.Union(
                    flag,
                    ProviderOptionShape.ArrayOf(new OptionValidator(_ => null))
                )
            ),
            ["customVocabularyConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["vocabulary"] = ProviderOptionShape.ArrayOf(vocabularyEntry),
                        ["defaultIntensity"] = ProviderOptionShape.Nullish(number),
                    },
                    false,
                    "vocabulary"
                )
            ),
            ["detectLanguage"] = ProviderOptionShape.Nullish(flag),
            ["enableCodeSwitching"] = ProviderOptionShape.Nullish(flag),
            ["codeSwitchingConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["languages"] = ProviderOptionShape.Nullish(strings),
                    }
                )
            ),
            ["language"] = ProviderOptionShape.Nullish(text),
            ["languageConfig"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["languages"] = strings,
                    ["codeSwitching"] = flag,
                }
            ),
            ["callback"] = ProviderOptionShape.Nullish(flag),
            ["callbackConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["url"] = text,
                        ["method"] = ProviderOptionShape.Nullish(
                            ProviderOptionShape.Enum("POST", "PUT")
                        ),
                    },
                    false,
                    "url"
                )
            ),
            ["subtitles"] = ProviderOptionShape.Nullish(flag),
            ["subtitlesConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["formats"] = ProviderOptionShape.Nullish(
                            ProviderOptionShape.ArrayOf(ProviderOptionShape.Enum("srt", "vtt"))
                        ),
                        ["minimumDuration"] = ProviderOptionShape.Nullish(number),
                        ["maximumDuration"] = ProviderOptionShape.Nullish(number),
                        ["maximumCharactersPerRow"] = ProviderOptionShape.Nullish(number),
                        ["maximumRowsPerCaption"] = ProviderOptionShape.Nullish(number),
                        ["style"] = ProviderOptionShape.Nullish(
                            ProviderOptionShape.Enum("default", "compliance")
                        ),
                    }
                )
            ),
            ["diarization"] = ProviderOptionShape.Nullish(flag),
            ["diarizationConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["numberOfSpeakers"] = ProviderOptionShape.Nullish(number),
                        ["minSpeakers"] = ProviderOptionShape.Nullish(number),
                        ["maxSpeakers"] = ProviderOptionShape.Nullish(number),
                        ["enhanced"] = ProviderOptionShape.Nullish(flag),
                    }
                )
            ),
            ["translation"] = ProviderOptionShape.Nullish(flag),
            ["translationConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["targetLanguages"] = strings,
                        ["model"] = ProviderOptionShape.Nullish(
                            ProviderOptionShape.Enum("base", "batch", "enhanced")
                        ),
                        ["matchOriginalUtterances"] = ProviderOptionShape.Nullish(flag),
                        ["lipsync"] = flag,
                        ["contextAdaptation"] = flag,
                        ["context"] = text,
                        ["informal"] = flag,
                    },
                    false,
                    "targetLanguages"
                )
            ),
            ["summarization"] = ProviderOptionShape.Nullish(flag),
            ["summarizationConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["type"] = ProviderOptionShape.Nullish(
                            ProviderOptionShape.Enum("general", "bullet_points", "concise")
                        ),
                    }
                )
            ),
            ["moderation"] = ProviderOptionShape.Nullish(flag),
            ["namedEntityRecognition"] = ProviderOptionShape.Nullish(flag),
            ["chapterization"] = ProviderOptionShape.Nullish(flag),
            ["nameConsistency"] = ProviderOptionShape.Nullish(flag),
            ["customSpelling"] = ProviderOptionShape.Nullish(flag),
            ["customSpellingConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["spellingDictionary"] = new OptionValidator(value =>
                            value.ValueKind != System.Text.Json.JsonValueKind.Object
                                ? "expected object"
                                : value
                                    .EnumerateObject()
                                    .Select(entry => strings.Validate(entry.Value))
                                    .FirstOrDefault(error => error != null)
                        ),
                    },
                    false,
                    "spellingDictionary"
                )
            ),
            ["structuredDataExtraction"] = ProviderOptionShape.Nullish(flag),
            ["structuredDataExtractionConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["classes"] = strings,
                    },
                    false,
                    "classes"
                )
            ),
            ["sentimentAnalysis"] = ProviderOptionShape.Nullish(flag),
            ["audioToLlm"] = ProviderOptionShape.Nullish(flag),
            ["audioToLlmConfig"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.ObjectOf(
                    new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                    {
                        ["prompts"] = strings,
                        ["model"] = text,
                    },
                    false,
                    "prompts"
                )
            ),
            ["piiRedaction"] = flag,
            ["piiRedactionConfig"] = ProviderOptionShape.ObjectOf(
                new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
                {
                    ["entityTypes"] = strings,
                    ["processedTextType"] = ProviderOptionShape.Enum("MARKER", "MASK"),
                }
            ),
            ["customMetadata"] = ProviderOptionShape.Nullish(
                new OptionValidator(value =>
                    value.ValueKind == System.Text.Json.JsonValueKind.Object
                        ? null
                        : "expected object"
                )
            ),
            ["sentences"] = ProviderOptionShape.Nullish(flag),
            ["displayMode"] = ProviderOptionShape.Nullish(flag),
            ["punctuationEnhanced"] = ProviderOptionShape.Nullish(flag),
            ["pollIntervalMs"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.Number(min: 1, integer: true)
            ),
            ["pollTimeoutMs"] = ProviderOptionShape.Nullish(
                ProviderOptionShape.Number(min: 1, integer: true)
            ),
        };
    }
}

/// <summary>HTTP method of a Gladia callback. Maps to the <c>callbackConfig.method</c> enum.</summary>
public enum GladiaCallbackMethod
{
    /// <summary><c>POST</c>.</summary>
    Post,

    /// <summary><c>PUT</c>.</summary>
    Put,
}

/// <summary>Subtitle format. Maps to the <c>subtitlesConfig.formats</c> enum.</summary>
public enum GladiaSubtitleFormat
{
    /// <summary><c>srt</c>.</summary>
    Srt,

    /// <summary><c>vtt</c>.</summary>
    Vtt,
}

/// <summary>Subtitle style. Maps to the <c>subtitlesConfig.style</c> enum.</summary>
public enum GladiaSubtitleStyle
{
    /// <summary><c>default</c>.</summary>
    Default,

    /// <summary><c>compliance</c>.</summary>
    Compliance,
}

/// <summary>Translation model. Maps to the <c>translationConfig.model</c> enum.</summary>
public enum GladiaTranslationModel
{
    /// <summary><c>base</c>.</summary>
    Base,

    /// <summary><c>batch</c>.</summary>
    Batch,

    /// <summary><c>enhanced</c>.</summary>
    Enhanced,
}

/// <summary>Summary type. Maps to the <c>summarizationConfig.type</c> enum.</summary>
public enum GladiaSummarizationType
{
    /// <summary><c>general</c>.</summary>
    General,

    /// <summary><c>bullet_points</c>.</summary>
    BulletPoints,

    /// <summary><c>concise</c>.</summary>
    Concise,
}

/// <summary>How redacted text is represented. Maps to the <c>piiRedactionConfig.processedTextType</c> enum.</summary>
public enum GladiaPiiProcessedTextType
{
    /// <summary><c>MARKER</c>.</summary>
    Marker,

    /// <summary><c>MASK</c>.</summary>
    Mask,
}

/// <summary>A custom vocabulary entry: a plain word, or a word with an intensity, pronunciations and a language.</summary>
public sealed class GladiaVocabularyEntry
{
    /// <summary>The word or phrase.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>How strongly the word is boosted.</summary>
    public double? Intensity { get; set; }

    /// <summary>Alternative pronunciations of the word.</summary>
    public IReadOnlyList<string>? Pronunciations { get; set; }

    /// <summary>The language of the word.</summary>
    public string? Language { get; set; }

    /// <summary>A plain word entry.</summary>
    public static implicit operator GladiaVocabularyEntry(string value) =>
        new GladiaVocabularyEntry { Value = value };
}

/// <summary>Maps to the <c>customVocabularyConfig</c> option.</summary>
public sealed class GladiaCustomVocabularyConfig
{
    /// <summary>The vocabulary entries.</summary>
    public IReadOnlyList<GladiaVocabularyEntry> Vocabulary { get; set; } =
        Array.Empty<GladiaVocabularyEntry>();

    /// <summary>The default intensity of entries without one.</summary>
    public double? DefaultIntensity { get; set; }
}

/// <summary>Maps to the deprecated <c>codeSwitchingConfig</c> option.</summary>
public sealed class GladiaCodeSwitchingConfig
{
    /// <summary>Languages to consider for code switching.</summary>
    public IReadOnlyList<string>? Languages { get; set; }
}

/// <summary>Maps to the <c>languageConfig</c> option.</summary>
public sealed class GladiaLanguageConfig
{
    /// <summary>Languages to use for transcription. If empty, language is auto-detected.</summary>
    public IReadOnlyList<string>? Languages { get; set; }

    /// <summary>If true, language is auto-detected on each utterance.</summary>
    public bool? CodeSwitching { get; set; }
}

/// <summary>Maps to the <c>callbackConfig</c> option.</summary>
public sealed class GladiaCallbackConfig
{
    /// <summary>The URL Gladia calls when the transcription is complete.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>The HTTP method of the callback.</summary>
    public GladiaCallbackMethod? Method { get; set; }
}

/// <summary>Maps to the <c>subtitlesConfig</c> option.</summary>
public sealed class GladiaSubtitlesConfig
{
    /// <summary>The subtitle formats to generate.</summary>
    public IReadOnlyList<GladiaSubtitleFormat>? Formats { get; set; }

    /// <summary>Minimum duration of a caption, in seconds.</summary>
    public double? MinimumDuration { get; set; }

    /// <summary>Maximum duration of a caption, in seconds.</summary>
    public double? MaximumDuration { get; set; }

    /// <summary>Maximum characters per row.</summary>
    public double? MaximumCharactersPerRow { get; set; }

    /// <summary>Maximum rows per caption.</summary>
    public double? MaximumRowsPerCaption { get; set; }

    /// <summary>The subtitle style.</summary>
    public GladiaSubtitleStyle? Style { get; set; }
}

/// <summary>Maps to the <c>diarizationConfig</c> option.</summary>
public sealed class GladiaDiarizationConfig
{
    /// <summary>Exact number of speakers in the audio.</summary>
    public double? NumberOfSpeakers { get; set; }

    /// <summary>Minimum number of speakers in the audio.</summary>
    public double? MinSpeakers { get; set; }

    /// <summary>Maximum number of speakers in the audio.</summary>
    public double? MaxSpeakers { get; set; }

    /// <summary>Whether to use enhanced diarization. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? Enhanced { get; set; }
}

/// <summary>Maps to the <c>translationConfig</c> option.</summary>
public sealed class GladiaTranslationConfig
{
    /// <summary>Target languages of the translation.</summary>
    public IReadOnlyList<string> TargetLanguages { get; set; } = Array.Empty<string>();

    /// <summary>The translation model.</summary>
    public GladiaTranslationModel? Model { get; set; }

    /// <summary>Whether to match the original utterances.</summary>
    public bool? MatchOriginalUtterances { get; set; }

    /// <summary>Whether to adapt the translation for lip sync.</summary>
    public bool? Lipsync { get; set; }

    /// <summary>Whether to adapt the translation to the context.</summary>
    public bool? ContextAdaptation { get; set; }

    /// <summary>Context of the translation.</summary>
    public string? Context { get; set; }

    /// <summary>Whether to use the informal register.</summary>
    public bool? Informal { get; set; }
}

/// <summary>Maps to the <c>summarizationConfig</c> option.</summary>
public sealed class GladiaSummarizationConfig
{
    /// <summary>The summary type.</summary>
    public GladiaSummarizationType? Type { get; set; }
}

/// <summary>Maps to the <c>customSpellingConfig</c> option.</summary>
public sealed class GladiaCustomSpellingConfig
{
    /// <summary>Maps each spelling to the spoken variants it replaces.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> SpellingDictionary { get; set; } =
        new Dictionary<string, IReadOnlyList<string>>();
}

/// <summary>Maps to the <c>structuredDataExtractionConfig</c> option.</summary>
public sealed class GladiaStructuredDataExtractionConfig
{
    /// <summary>Classes of data to extract.</summary>
    public IReadOnlyList<string> Classes { get; set; } = Array.Empty<string>();
}

/// <summary>Maps to the <c>audioToLlmConfig</c> option.</summary>
public sealed class GladiaAudioToLlmConfig
{
    /// <summary>Prompts to run on the audio.</summary>
    public IReadOnlyList<string> Prompts { get; set; } = Array.Empty<string>();

    /// <summary>The model that runs the prompts.</summary>
    public string? Model { get; set; }
}

/// <summary>Maps to the <c>piiRedactionConfig</c> option.</summary>
public sealed class GladiaPiiRedactionConfig
{
    /// <summary>Entity types to redact.</summary>
    public IReadOnlyList<string>? EntityTypes { get; set; }

    /// <summary>How redacted text should be represented.</summary>
    public GladiaPiiProcessedTextType? ProcessedTextType { get; set; }
}

/// <summary>
/// Gladia transcription options, sent under <c>providerOptions.gladia</c>. Assign it to
/// <c>GladiaTranscriptionRequest.ProviderOptions</c> as it is. Maps to <c>GladiaTranscriptionModelOptions</c> of
/// <c>gladia-transcription-model-options.ts</c>. Source of truth: https://api.gladia.io/openapi.json,
/// InitTranscriptionRequest.
/// </summary>
public sealed class GladiaTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Context to guide the transcription. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public string? ContextPrompt { get; set; }

    /// <summary>Whether to use custom vocabulary. The terms go in <see cref="CustomVocabularyConfig"/>.</summary>
    public bool? CustomVocabulary { get; set; }

    /// <summary>Custom vocabulary configuration.</summary>
    public GladiaCustomVocabularyConfig? CustomVocabularyConfig { get; set; }

    /// <summary>Whether to detect the language automatically. Deprecated upstream: use <see cref="LanguageConfig"/>.</summary>
    public bool? DetectLanguage { get; set; }

    /// <summary>Whether to enable code switching. Deprecated upstream: use <see cref="LanguageConfig"/>.</summary>
    public bool? EnableCodeSwitching { get; set; }

    /// <summary>Configuration for code switching. Deprecated upstream: use <see cref="LanguageConfig"/>.</summary>
    public GladiaCodeSwitchingConfig? CodeSwitchingConfig { get; set; }

    /// <summary>Specific language for transcription. Deprecated upstream: use <see cref="LanguageConfig"/>.</summary>
    public string? Language { get; set; }

    /// <summary>Language configuration for transcription.</summary>
    public GladiaLanguageConfig? LanguageConfig { get; set; }

    /// <summary>Whether to enable a callback when the transcription is complete.</summary>
    public bool? Callback { get; set; }

    /// <summary>Configuration of the callback.</summary>
    public GladiaCallbackConfig? CallbackConfig { get; set; }

    /// <summary>Whether to generate subtitles.</summary>
    public bool? Subtitles { get; set; }

    /// <summary>Configuration of the subtitles.</summary>
    public GladiaSubtitlesConfig? SubtitlesConfig { get; set; }

    /// <summary>Whether to enable speaker diarization.</summary>
    public bool? Diarization { get; set; }

    /// <summary>Configuration of the diarization.</summary>
    public GladiaDiarizationConfig? DiarizationConfig { get; set; }

    /// <summary>Whether to translate the transcription.</summary>
    public bool? Translation { get; set; }

    /// <summary>Configuration of the translation.</summary>
    public GladiaTranslationConfig? TranslationConfig { get; set; }

    /// <summary>Whether to generate a summary.</summary>
    public bool? Summarization { get; set; }

    /// <summary>Configuration of the summary.</summary>
    public GladiaSummarizationConfig? SummarizationConfig { get; set; }

    /// <summary>Whether to moderate the content. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? Moderation { get; set; }

    /// <summary>Whether to recognize named entities.</summary>
    public bool? NamedEntityRecognition { get; set; }

    /// <summary>Whether to split the transcription into chapters. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? Chapterization { get; set; }

    /// <summary>Whether to keep names consistent. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? NameConsistency { get; set; }

    /// <summary>Whether to apply custom spelling.</summary>
    public bool? CustomSpelling { get; set; }

    /// <summary>Configuration of the custom spelling.</summary>
    public GladiaCustomSpellingConfig? CustomSpellingConfig { get; set; }

    /// <summary>Whether to extract structured data. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? StructuredDataExtraction { get; set; }

    /// <summary>Configuration of the structured data extraction. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public GladiaStructuredDataExtractionConfig? StructuredDataExtractionConfig { get; set; }

    /// <summary>Whether to analyze sentiment.</summary>
    public bool? SentimentAnalysis { get; set; }

    /// <summary>Whether to run prompts on the audio.</summary>
    public bool? AudioToLlm { get; set; }

    /// <summary>Configuration of the audio to LLM step.</summary>
    public GladiaAudioToLlmConfig? AudioToLlmConfig { get; set; }

    /// <summary>Whether to redact personally identifiable information.</summary>
    public bool? PiiRedaction { get; set; }

    /// <summary>Configuration of the PII redaction.</summary>
    public GladiaPiiRedactionConfig? PiiRedactionConfig { get; set; }

    /// <summary>Custom metadata attached to the transcription.</summary>
    public IReadOnlyDictionary<string, string>? CustomMetadata { get; set; }

    /// <summary>Whether to include sentence-level segmentation.</summary>
    public bool? Sentences { get; set; }

    /// <summary>Whether to enable display mode. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.</summary>
    public bool? DisplayMode { get; set; }

    /// <summary>Whether to enhance punctuation in the transcription.</summary>
    public bool? PunctuationEnhanced { get; set; }

    /// <summary>Polling interval in milliseconds. Defaults to 3000.</summary>
    public int? PollIntervalMs { get; set; }

    /// <summary>Maximum wait time in milliseconds for the transcription. Defaults to 60000.</summary>
    public int? PollTimeoutMs { get; set; }

    /// <summary>Validates the options and returns them under <c>gladia</c>. Options that are not set are omitted.</summary>
    /// <exception cref="Operations.InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (PollIntervalMs is < 1)
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions",
                "pollIntervalMs",
                "pollIntervalMs must be a positive integer."
            );
        }

        if (PollTimeoutMs is < 1)
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions",
                "pollTimeoutMs",
                "pollTimeoutMs must be a positive integer."
            );
        }

        var json = new JsonObject();
        Set(json, "contextPrompt", ContextPrompt);
        Set(json, "customVocabulary", CustomVocabulary);
        if (CustomVocabularyConfig is { } vocabulary)
        {
            var entries = new JsonArray();
            foreach (var entry in vocabulary.Vocabulary)
            {
                if (
                    entry.Intensity is null
                    && entry.Pronunciations is null
                    && entry.Language is null
                )
                {
                    entries.Add(entry.Value);
                    continue;
                }

                var node = new JsonObject { ["value"] = entry.Value };
                Set(node, "intensity", entry.Intensity);
                SetStrings(node, "pronunciations", entry.Pronunciations);
                Set(node, "language", entry.Language);
                entries.Add(node);
            }

            var config = new JsonObject { ["vocabulary"] = entries };
            Set(config, "defaultIntensity", vocabulary.DefaultIntensity);
            json["customVocabularyConfig"] = config;
        }

        Set(json, "detectLanguage", DetectLanguage);
        Set(json, "enableCodeSwitching", EnableCodeSwitching);
        if (CodeSwitchingConfig is { } codeSwitching)
        {
            var config = new JsonObject();
            SetStrings(config, "languages", codeSwitching.Languages);
            json["codeSwitchingConfig"] = config;
        }

        Set(json, "language", Language);
        if (LanguageConfig is { } languageConfig)
        {
            var config = new JsonObject();
            SetStrings(config, "languages", languageConfig.Languages);
            Set(config, "codeSwitching", languageConfig.CodeSwitching);
            json["languageConfig"] = config;
        }

        Set(json, "callback", Callback);
        if (CallbackConfig is { } callbackConfig)
        {
            var config = new JsonObject { ["url"] = callbackConfig.Url };
            Set(config, "method", callbackConfig.Method?.ToString().ToUpperInvariant());
            json["callbackConfig"] = config;
        }

        Set(json, "subtitles", Subtitles);
        if (SubtitlesConfig is { } subtitlesConfig)
        {
            var config = new JsonObject();
            if (subtitlesConfig.Formats is { } formats)
            {
                var array = new JsonArray();
                foreach (var format in formats)
                {
                    array.Add(format.ToString().ToLowerInvariant());
                }

                config["formats"] = array;
            }

            Set(config, "minimumDuration", subtitlesConfig.MinimumDuration);
            Set(config, "maximumDuration", subtitlesConfig.MaximumDuration);
            Set(config, "maximumCharactersPerRow", subtitlesConfig.MaximumCharactersPerRow);
            Set(config, "maximumRowsPerCaption", subtitlesConfig.MaximumRowsPerCaption);
            Set(config, "style", subtitlesConfig.Style?.ToString().ToLowerInvariant());
            json["subtitlesConfig"] = config;
        }

        Set(json, "diarization", Diarization);
        if (DiarizationConfig is { } diarizationConfig)
        {
            var config = new JsonObject();
            Set(config, "numberOfSpeakers", diarizationConfig.NumberOfSpeakers);
            Set(config, "minSpeakers", diarizationConfig.MinSpeakers);
            Set(config, "maxSpeakers", diarizationConfig.MaxSpeakers);
            Set(config, "enhanced", diarizationConfig.Enhanced);
            json["diarizationConfig"] = config;
        }

        Set(json, "translation", Translation);
        if (TranslationConfig is { } translationConfig)
        {
            var config = new JsonObject();
            SetStrings(config, "targetLanguages", translationConfig.TargetLanguages);
            Set(config, "model", translationConfig.Model?.ToString().ToLowerInvariant());
            Set(config, "matchOriginalUtterances", translationConfig.MatchOriginalUtterances);
            Set(config, "lipsync", translationConfig.Lipsync);
            Set(config, "contextAdaptation", translationConfig.ContextAdaptation);
            Set(config, "context", translationConfig.Context);
            Set(config, "informal", translationConfig.Informal);
            json["translationConfig"] = config;
        }

        Set(json, "summarization", Summarization);
        if (SummarizationConfig is { } summarizationConfig)
        {
            var config = new JsonObject();
            Set(
                config,
                "type",
                summarizationConfig.Type switch
                {
                    GladiaSummarizationType.General => "general",
                    GladiaSummarizationType.BulletPoints => "bullet_points",
                    GladiaSummarizationType.Concise => "concise",
                    _ => null,
                }
            );
            json["summarizationConfig"] = config;
        }

        Set(json, "moderation", Moderation);
        Set(json, "namedEntityRecognition", NamedEntityRecognition);
        Set(json, "chapterization", Chapterization);
        Set(json, "nameConsistency", NameConsistency);
        Set(json, "customSpelling", CustomSpelling);
        if (CustomSpellingConfig is { } spellingConfig)
        {
            var dictionary = new JsonObject();
            foreach (var pair in spellingConfig.SpellingDictionary)
            {
                SetStrings(dictionary, pair.Key, pair.Value);
            }

            json["customSpellingConfig"] = new JsonObject { ["spellingDictionary"] = dictionary };
        }

        Set(json, "structuredDataExtraction", StructuredDataExtraction);
        if (StructuredDataExtractionConfig is { } extractionConfig)
        {
            var config = new JsonObject();
            SetStrings(config, "classes", extractionConfig.Classes);
            json["structuredDataExtractionConfig"] = config;
        }

        Set(json, "sentimentAnalysis", SentimentAnalysis);
        Set(json, "audioToLlm", AudioToLlm);
        if (AudioToLlmConfig is { } audioToLlmConfig)
        {
            var config = new JsonObject();
            SetStrings(config, "prompts", audioToLlmConfig.Prompts);
            Set(config, "model", audioToLlmConfig.Model);
            json["audioToLlmConfig"] = config;
        }

        Set(json, "piiRedaction", PiiRedaction);
        if (PiiRedactionConfig is { } piiConfig)
        {
            var config = new JsonObject();
            SetStrings(config, "entityTypes", piiConfig.EntityTypes);
            Set(
                config,
                "processedTextType",
                piiConfig.ProcessedTextType?.ToString().ToUpperInvariant()
            );
            json["piiRedactionConfig"] = config;
        }

        if (CustomMetadata is not null)
        {
            var metadata = new JsonObject();
            foreach (var pair in CustomMetadata)
            {
                metadata[pair.Key] = pair.Value;
            }

            json["customMetadata"] = metadata;
        }

        Set(json, "sentences", Sentences);
        Set(json, "displayMode", DisplayMode);
        Set(json, "punctuationEnhanced", PunctuationEnhanced);
        Set(json, "pollIntervalMs", PollIntervalMs);
        Set(json, "pollTimeoutMs", PollTimeoutMs);
        return new Dictionary<string, JsonElement>
        {
            [GladiaProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }

    private static void Set<T>(JsonObject json, string name, T? value)
    {
        if (value is not null)
        {
            json[name] = JsonValue.Create(value);
        }
    }

    private static void SetStrings(JsonObject json, string name, IReadOnlyList<string>? values)
    {
        if (values is null)
        {
            return;
        }

        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(value);
        }

        json[name] = array;
    }
}
