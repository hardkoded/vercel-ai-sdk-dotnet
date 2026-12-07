// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Gladia;

/// <summary>Maps to <c>requestConfig.transcription</c> of a Gladia model entry.</summary>
internal sealed class GladiaTranscriptionRequestConfig
{
    /// <summary>Upstream <c>singleLanguage</c>.</summary>
    public bool SingleLanguage { get; init; }

    /// <summary>Upstream <c>omitModel</c>.</summary>
    public bool OmitModel { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Gladia model entry.</summary>
internal sealed class GladiaRequestConfig
{
    /// <summary>Upstream <c>transcription</c>.</summary>
    public GladiaTranscriptionRequestConfig? Transcription { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.gladia</c>. Maps to <c>gladiaProviderOptions</c>.</summary>
internal static class GladiaProviderOptions
{
    /// <summary>Maps to <c>gladiaProviderOptions.transcription</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["contextPrompt"] = new("Deprecated and ignored with an unsupported warning."),
            ["customVocabulary"] = new(
                "Custom vocabulary to improve transcription accuracy. Can be a boolean or an array of custom terms."
            ),
            ["customVocabularyConfig"] = new("Configuration for custom vocabulary."),
            ["detectLanguage"] = new("Whether to automatically detect the language of the audio."),
            ["enableCodeSwitching"] = new(
                "Whether to enable code switching (multiple languages in the same audio)."
            ),
            ["codeSwitchingConfig"] = new("Configuration for code switching."),
            ["language"] = new("Specific language for transcription."),
            ["languageConfig"] = new("Language configuration for transcription."),
            ["callback"] = new("Whether to enable callback when transcription is complete."),
            ["callbackConfig"] = new("Configuration for callback."),
            ["subtitles"] = new("Whether to generate subtitles."),
            ["subtitlesConfig"] = new("Configuration for subtitles generation."),
            ["diarization"] = new(
                "Whether to enable speaker diarization (speaker identification)."
            ),
            ["diarizationConfig"] = new("Configuration for diarization."),
            ["translation"] = new("Whether to translate the transcription."),
            ["translationConfig"] = new("Configuration for translation."),
            ["summarization"] = new("Whether to generate a summary of the transcription."),
            ["summarizationConfig"] = new("Configuration for summarization."),
            ["moderation"] = new("Deprecated and ignored with an unsupported warning."),
            ["namedEntityRecognition"] = new("Whether to enable named entity recognition."),
            ["chapterization"] = new("Deprecated and ignored with an unsupported warning."),
            ["nameConsistency"] = new("Deprecated and ignored with an unsupported warning."),
            ["customSpelling"] = new("Whether to enable custom spelling."),
            ["customSpellingConfig"] = new("Configuration for custom spelling."),
            ["structuredDataExtraction"] = new(
                "Deprecated and ignored with an unsupported warning."
            ),
            ["structuredDataExtractionConfig"] = new(
                "Deprecated and ignored with an unsupported warning."
            ),
            ["sentimentAnalysis"] = new(
                "Whether to perform sentiment analysis on the transcription."
            ),
            ["audioToLlm"] = new("Whether to send audio to a language model for processing."),
            ["audioToLlmConfig"] = new("Configuration for audio to language model processing."),
            ["piiRedaction"] = new("Whether to enable PII redaction."),
            ["piiRedactionConfig"] = new("Configuration for PII redaction."),
            ["customMetadata"] = new("Custom metadata to include with the transcription."),
            ["sentences"] = new("Whether to include sentence-level segmentation."),
            ["displayMode"] = new("Deprecated and ignored with an unsupported warning."),
            ["punctuationEnhanced"] = new("Whether to enhance punctuation in the transcription."),
            ["pollIntervalMs"] = new(
                "Interval between job status checks, in milliseconds; overrides the provider setting."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum polling time in milliseconds; overrides the provider setting."
            ),
        };
}

/// <summary>Gladia model catalog. Maps to <c>gladia-model-catalog.ts</c>.</summary>
internal static class GladiaModelCatalog
{
    /// <summary>Maps to <c>gladiaTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TranscriptionModelIds =
    [
        "solaria-1",
        "solaria-3",
    ];

    /// <summary>Entries of every known model id. Maps to <c>gladiaModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<GladiaRequestConfig>> Entries =
        TranscriptionModelIds.ToDictionary(
            id => id,
            GetGladiaTranscriptionModelEntry,
            StringComparer.Ordinal
        );

    /// <summary>Returns the entry of a transcription model. Maps to <c>getGladiaTranscriptionModelEntry</c>.</summary>
    internal static ModelEntry<GladiaRequestConfig> GetGladiaTranscriptionModelEntry(string modelId)
    {
        // Maps to modelPolicies: singleLanguage and omitModel per model; the default policy applies to unlisted ids.
        (bool SingleLanguage, bool OmitModel)? policy = modelId switch
        {
            "solaria-1" => (false, false),
            "solaria-3" => (true, false),
            "default" => (false, true),
            _ => null,
        };
        var singleLanguage = policy?.SingleLanguage ?? false;
        var support = policy is not null ? ModelCapability.Supported : ModelCapability.Unknown;
        var options = GladiaProviderOptions.Transcription.Keys.ToDictionary(
            key => key,
            _ => support,
            StringComparer.Ordinal
        );
        foreach (
            var key in new[]
            {
                "contextPrompt",
                "moderation",
                "chapterization",
                "nameConsistency",
                "structuredDataExtraction",
                "structuredDataExtractionConfig",
                "displayMode",
            }
        )
        {
            options[key] = ModelCapability.Unsupported;
        }

        var multiLanguage = singleLanguage ? ModelCapability.Unsupported : support;
        options["detectLanguage"] = multiLanguage;
        options["enableCodeSwitching"] = multiLanguage;
        options["codeSwitchingConfig"] = multiLanguage;
        options["languageConfig"] = singleLanguage
            ? ModelCapability.When(
                "Solaria-3 requires exactly one language and does not support code switching."
            )
            : support;

        return new ModelEntry<GladiaRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Transcription = new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.Supported,
                    Streaming = ModelCapability.Unsupported,
                    Duration = ModelCapability.Supported,
                    Segments = ModelCapability.Supported,
                    Language = ModelCapability.Supported,
                },
            },
            ProviderOptions = new ModelProviderOptions { Transcription = options },
            RequestConfig = new GladiaRequestConfig
            {
                Transcription = new GladiaTranscriptionRequestConfig
                {
                    SingleLanguage = singleLanguage,
                    OmitModel = policy?.OmitModel ?? false,
                },
            },
        };
    }
}
