// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.RevAI;

/// <summary>Maps to <c>requestConfig.transcription</c> of a Rev.ai model entry.</summary>
internal sealed class RevAITranscriptionRequestConfig
{
    /// <summary>Upstream <c>pollingInterval</c>, in milliseconds.</summary>
    public int PollingInterval { get; init; }

    /// <summary>Upstream <c>timeoutMs</c>.</summary>
    public int TimeoutMs { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.revai</c>. Maps to <c>revaiProviderOptions</c>.</summary>
internal static class RevAIProviderOptions
{
    /// <summary>Maps to <c>revaiProviderOptions.transcription</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["pollTimeoutMs"] = new(
                "Time in milliseconds to poll a transcription job after submission."
            ),
            ["metadata"] = new("Optional metadata string to associate with the transcription job."),
            ["notification_config"] = new(
                "Configuration for webhook notifications when job is complete."
            ),
            ["delete_after_seconds"] = new(
                "Number of seconds after which the job will be automatically deleted."
            ),
            ["verbatim"] = new(
                "Whether to include filler words and false starts in the transcription."
            ),
            ["rush"] = new("Whether to prioritize the job for faster processing."),
            ["test_mode"] = new("Whether to run the job in test mode."),
            ["segments_to_transcribe"] = new("Specific segments of the audio to transcribe."),
            ["speaker_names"] = new("Names to assign to speakers in the transcription."),
            ["skip_diarization"] = new("Whether to skip speaker diarization."),
            ["skip_postprocessing"] = new("Whether to skip post-processing steps."),
            ["skip_punctuation"] = new("Whether to skip adding punctuation to the transcription."),
            ["remove_disfluencies"] = new(
                "Whether to remove disfluencies (um, uh, etc.) from the transcription."
            ),
            ["remove_atmospherics"] = new(
                "Whether to remove atmospheric sounds from the transcription."
            ),
            ["filter_profanity"] = new("Whether to filter profanity from the transcription."),
            ["speaker_channels_count"] = new("Number of speaker channels in the audio."),
            ["speakers_count"] = new("Expected number of speakers in the audio."),
            ["diarization_type"] = new("Type of diarization to use."),
            ["custom_vocabulary_id"] = new(
                "ID of a custom vocabulary to use for the transcription."
            ),
            ["custom_vocabularies"] = new("Custom vocabularies to use for the transcription."),
            ["strict_custom_vocabulary"] = new("Whether to strictly enforce custom vocabulary."),
            ["summarization_config"] = new(
                "Configuration for generating a summary of the transcription."
            ),
            ["translation_config"] = new("Configuration for translating the transcription."),
            ["language"] = new("Language of the audio content."),
            ["forced_alignment"] = new("Whether to perform forced alignment."),
        };
}

/// <summary>Rev.ai model catalog. Maps to <c>revai-model-catalog.ts</c>.</summary>
internal static class RevAIModelCatalog
{
    /// <summary>Maps to <c>legacyTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> LegacyTranscriptionModelIds = ["machine"];

    /// <summary>Maps to <c>revaiTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TranscriptionModelIds =
    [
        .. LegacyTranscriptionModelIds,
        "low_cost",
        "fusion",
    ];

    /// <summary>Entries of every known model id. Maps to <c>revaiModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<RevAITranscriptionRequestConfig>
    > Entries = TranscriptionModelIds.ToDictionary(
        id => id,
        GetRevAITranscriptionModelEntry,
        StringComparer.Ordinal
    );

    /// <summary>Returns the entry of a transcription model. Maps to <c>getRevaiTranscriptionModelEntry</c>.</summary>
    internal static ModelEntry<RevAITranscriptionRequestConfig> GetRevAITranscriptionModelEntry(
        string modelId
    )
    {
        var known = TranscriptionModelIds.Contains(modelId);
        var support = known ? ModelCapability.Supported : ModelCapability.Unknown;
        var options = RevAIProviderOptions.Transcription.Keys.ToDictionary(
            key => key,
            _ => support,
            StringComparer.Ordinal
        );
        options["rush"] = ModelCapability.When(
            "Only available for the human transcriber option; unavailable for HIPAA accounts."
        );
        options["skip_postprocessing"] = ModelCapability.When("English and Spanish only.");
        options["speaker_channels_count"] = ModelCapability.When(
            "English, Spanish, and French only."
        );
        options["speakers_count"] = ModelCapability.When("English, Spanish, and French only.");

        return new ModelEntry<RevAITranscriptionRequestConfig>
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
            RequestConfig = new RevAITranscriptionRequestConfig
            {
                PollingInterval = 1000,
                TimeoutMs = 60000,
            },
        };
    }
}
