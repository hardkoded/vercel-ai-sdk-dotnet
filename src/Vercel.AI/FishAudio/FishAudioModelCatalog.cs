// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.FishAudio;

/// <summary>Maps to <c>requestConfig.transcription</c> of a Fish Audio model entry.</summary>
internal sealed class FishAudioTranscriptionRequestConfig
{
    /// <summary>Upstream <c>ignoreTimestamps</c>: the provider default.</summary>
    public bool IgnoreTimestamps { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Fish Audio model entry.</summary>
internal sealed class FishAudioRequestConfig
{
    /// <summary>Upstream <c>transcription</c>.</summary>
    public FishAudioTranscriptionRequestConfig? Transcription { get; init; }
}

/// <summary>Speech capabilities of a Fish Audio model. Maps to the <c>speech</c> section of <c>getFishAudioSpeechModelEntry</c>.</summary>
internal sealed class FishAudioSpeechCapabilities : SpeechCapabilities
{
    /// <summary>Upstream <c>multiSpeaker</c>.</summary>
    public ModelCapability MultiSpeaker { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>normalizeLoudness</c>.</summary>
    public ModelCapability NormalizeLoudness { get; init; } = ModelCapability.Unknown;
}

/// <summary>Known options accepted under <c>providerOptions.fishAudio</c>. Maps to <c>fishAudioProviderOptions</c>.</summary>
internal static class FishAudioProviderOptions
{
    /// <summary>Maps to <c>fishAudioProviderOptions.speech</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["referenceId"] = new(
                "Voice model ID(s). A single ID selects one speaker; an array enables multi-speaker dialogue (S2-Pro models), in which case the text must mark turns with speaker tokens such as `<|speaker:0|>`. The speaker index maps to the position in this array. Takes precedence over the top-level `voice` option."
            ),
            ["sampleRate"] = new(
                "Output sample rate in Hz. Falls back to the format default when unset (44100 Hz for wav/pcm/mp3, 48000 Hz for opus)."
            ),
            ["mp3Bitrate"] = new("Bitrate in kbps for mp3 output. Ignored for other formats."),
            ["opusBitrate"] = new(
                "Bitrate in bps for opus output, where `-1000` selects automatic. Ignored for other formats."
            ),
            ["latency"] = new(
                "Latency/quality tradeoff. `normal` gives the best quality, `balanced` reduces latency, and `low` is the fastest."
            ),
            ["volume"] = new("Volume offset in dB. Negative values are quieter."),
            ["normalizeLoudness"] = new(
                "Loudness normalization. Supported by the S2 family (`s2-pro` and `s2.1-pro`). Fish Audio accepts it on `s1` but ignores it, so the provider emits a warning in that case."
            ),
            ["temperature"] = new(
                "Governs expressiveness. Higher values are more varied, lower values more consistent."
            ),
            ["topP"] = new("Controls diversity via nucleus sampling."),
            ["chunkLength"] = new("Text segment size for processing."),
            ["minChunkLength"] = new("Minimum characters before splitting into a new chunk."),
            ["normalize"] = new(
                "Text normalization for English and Chinese. Helps stability with numbers."
            ),
            ["maxNewTokens"] = new("Maximum audio tokens to generate per text chunk."),
            ["repetitionPenalty"] = new("Values above 1.0 discourage repeated audio patterns."),
            ["conditionOnPreviousChunks"] = new(
                "Reuse prior audio as context for voice consistency across chunks."
            ),
            ["earlyStopThreshold"] = new("Early-stop threshold used in batch processing."),
            ["features"] = new(
                "Request-scoped flags passed through to the inference backend, e.g. `['quality-guard']`."
            ),
        };

    /// <summary>Maps to <c>fishAudioProviderOptions.transcription</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["language"] = new(
                "Language of the audio. A hint only. Fish Audio passes it to the model, but auto-detection is authoritative and overrides it, so this changes neither the transcript nor the reported language. The detected language is reported as `result.language`."
            ),
            ["ignoreTimestamps"] = new(
                "Whether to skip precise timestamps. Mirrors the Fish Audio `ignore_timestamps` parameter, whose API default is `true`. This provider defaults it to `false` so that `result.segments` is populated. Fish Audio documents an added latency cost for audio shorter than 30 seconds; set this to `true` to trade segments for that latency."
            ),
        };
}

/// <summary>Fish Audio model catalog. Maps to <c>fish-audio-model-catalog.ts</c>.</summary>
internal static class FishAudioModelCatalog
{
    /// <summary>Maps to <c>fishAudioSpeechModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> SpeechModelIds =
    [
        "s1",
        "s2-pro",
        "s2.1-pro",
        "s2.1-pro-free",
    ];

    /// <summary>Maps to <c>fishAudioTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TranscriptionModelIds = ["transcribe-1"];

    /// <summary>Entries of every known model id. Maps to <c>fishAudioModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<FishAudioRequestConfig>
    > Entries = BuildEntries();

    /// <summary>Returns the entry of a speech model. Maps to <c>getFishAudioSpeechModelEntry</c>.</summary>
    internal static ModelEntry<FishAudioRequestConfig> GetFishAudioSpeechModelEntry(string modelId)
    {
        // Maps to speechDefinitions: normalizeLoudness and multiSpeaker per model.
        (ModelCapability NormalizeLoudness, ModelCapability MultiSpeaker)? definition =
            modelId switch
            {
                "s1" => (ModelCapability.Unsupported, ModelCapability.Unsupported),
                "s2-pro" or "s2.1-pro" => (ModelCapability.Supported, ModelCapability.Supported),
                "s2.1-pro-free" => (ModelCapability.Unknown, ModelCapability.Unknown),
                _ => null,
            };
        var speech = new FishAudioSpeechCapabilities
        {
            Instructions = ModelCapability.Unsupported,
            MultiSpeaker = definition?.MultiSpeaker ?? ModelCapability.Unknown,
            NormalizeLoudness = definition?.NormalizeLoudness ?? ModelCapability.Unknown,
        };
        var options = FishAudioProviderOptions.Speech.Keys.ToDictionary(
            key => key,
            _ => definition is not null ? ModelCapability.Supported : ModelCapability.Unknown,
            StringComparer.Ordinal
        );
        options["referenceId"] = ModelCapability.When(
            "A string selects one voice; arrays require a multi-speaker S2 Pro model and speaker tokens in the prompt."
        );
        options["normalizeLoudness"] = speech.NormalizeLoudness;
        options["mp3Bitrate"] = ModelCapability.When("MP3 output only.");
        options["opusBitrate"] = ModelCapability.When("Opus output only.");

        return new ModelEntry<FishAudioRequestConfig>
        {
            Capabilities = new ModelCapabilities { Speech = speech },
            ProviderOptions = new ModelProviderOptions { Speech = options },
        };
    }

    /// <summary>Returns the entry of a transcription model. Maps to <c>getFishAudioTranscriptionModelEntry</c>.</summary>
    internal static ModelEntry<FishAudioRequestConfig> GetFishAudioTranscriptionModelEntry(
        string modelId
    )
    {
        var known = TranscriptionModelIds.Contains(modelId);
        return new ModelEntry<FishAudioRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Transcription = new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.Supported,
                    Streaming = ModelCapability.Unsupported,
                    Duration = ModelCapability.Supported,
                    Segments = ModelCapability.When("Returned unless ignoreTimestamps is true."),
                    Language = ModelCapability.Supported,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Transcription = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["language"] = ModelCapability.When(
                        "A hint only; automatic detection remains authoritative."
                    ),
                    ["ignoreTimestamps"] = known
                        ? ModelCapability.Supported
                        : ModelCapability.Unknown,
                },
            },
            RequestConfig = new FishAudioRequestConfig
            {
                Transcription = new FishAudioTranscriptionRequestConfig
                {
                    IgnoreTimestamps = false,
                },
            },
        };
    }

    private static Dictionary<string, ModelEntry<FishAudioRequestConfig>> BuildEntries()
    {
        var catalog = new Dictionary<string, ModelEntry<FishAudioRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var id in SpeechModelIds)
        {
            Merge(catalog, id, GetFishAudioSpeechModelEntry(id));
        }

        foreach (var id in TranscriptionModelIds)
        {
            Merge(catalog, id, GetFishAudioTranscriptionModelEntry(id));
        }

        return catalog;
    }

    private static void Merge(
        Dictionary<string, ModelEntry<FishAudioRequestConfig>> catalog,
        string id,
        ModelEntry<FishAudioRequestConfig> entry
    )
    {
        if (!catalog.TryGetValue(id, out var previous))
        {
            catalog[id] = entry;
            return;
        }

        catalog[id] = new ModelEntry<FishAudioRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Speech = entry.Capabilities.Speech ?? previous.Capabilities.Speech,
                Transcription = entry.Capabilities.Transcription
                    ?? previous.Capabilities.Transcription,
            },
            ProviderOptions = new ModelProviderOptions
            {
                Speech = entry.ProviderOptions?.Speech ?? previous.ProviderOptions?.Speech,
                Transcription = entry.ProviderOptions?.Transcription
                    ?? previous.ProviderOptions?.Transcription,
            },
            RequestConfig = entry.RequestConfig ?? previous.RequestConfig,
        };
    }
}
