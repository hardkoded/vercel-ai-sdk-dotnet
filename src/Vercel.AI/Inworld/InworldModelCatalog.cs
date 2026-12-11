// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Inworld;

/// <summary>Maps to <c>requestConfig.transcription</c> of an Inworld model entry.</summary>
internal sealed class InworldTranscriptionRequestConfig
{
    /// <summary>Upstream <c>includeWordTimestamps</c>: the provider default.</summary>
    public bool IncludeWordTimestamps { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of an Inworld model entry.</summary>
internal sealed class InworldRequestConfig
{
    /// <summary>Upstream <c>transcription</c>.</summary>
    public InworldTranscriptionRequestConfig? Transcription { get; init; }
}

/// <summary>Speech capabilities of an Inworld model. Maps to the <c>speech</c> section of <c>getInworldSpeechModelEntry</c>.</summary>
internal sealed class InworldSpeechCapabilities : SpeechCapabilities
{
    /// <summary>Upstream <c>deliveryMode</c>.</summary>
    public ModelCapability DeliveryMode { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>temperature</c>.</summary>
    public ModelCapability Temperature { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>steering</c>.</summary>
    public ModelCapability Steering { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>reasoning</c>.</summary>
    public ModelCapability Reasoning { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>customPronunciation</c>.</summary>
    public ModelCapability CustomPronunciation { get; init; } = ModelCapability.Unknown;
}

/// <summary>Known options accepted under <c>providerOptions.inworld</c>. Maps to <c>inworldProviderOptions</c>.</summary>
internal static class InworldProviderOptions
{
    /// <summary>Maps to <c>inworldProviderOptions.speech</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["sampleRate"] = new(
                "Synthesis sample rate in Hz (8000 to 48000). Mapped to `audioConfig.sampleRateHertz`."
            ),
            ["bitRate"] = new(
                "Bitrate in bits per second for compressed audio formats (`MP3`, `OGG_OPUS`). Defaults to 128000 on the API. Mapped to `audioConfig.bitRate`."
            ),
            ["deliveryMode"] = new(
                "Controls how varied the output is (`STABLE`, `BALANCED`, or `CREATIVE`). Only supported by `inworld-tts-2`; ignored on other models."
            ),
            ["temperature"] = new(
                "Sampling temperature between 0 and 2 (default 1.0). Ignored on `inworld-tts-2` (use `deliveryMode` instead)."
            ),
            ["timestampType"] = new(
                "Controls timestamp alignment metadata returned with the audio (`WORD` or `CHARACTER`)."
            ),
            ["applyTextNormalization"] = new(
                "Controls automatic text normalization for numbers, dates, times, and abbreviations (`ON` or `OFF`)."
            ),
            ["enhanceGeneration"] = new(
                "Applies denoising to the synthesized audio to reduce background noise and artifacts."
            ),
            ["synthesisContext"] = new(
                "Context from earlier requests in the session (`previousRequests`) and optional steering reasoning (`reasoning`, `reasoningContext` on `inworld-tts-2`)."
            ),
            ["enableCustomPronunciation"] = new(
                "Applies workspace custom pronunciations saved in the Inworld Portal. Requires `inworld-tts-2` and a matching `language`. Do not combine with `pronunciationDictionarySettings`."
            ),
            ["pronunciationDictionarySettings"] = new(
                "Selects saved pronunciation dictionaries by resource name in priority order. Requires `inworld-tts-2` and an explicit `language`. Do not combine with `enableCustomPronunciation`."
            ),
            ["lipsyncConfig"] = new(
                "Requests viseme timing for lip-sync in `timestampInfo.lipsyncAlignment`. Passing an empty object enables lip-sync with the default `OPENXR` viseme set."
            ),
        };

    /// <summary>Maps to <c>inworldProviderOptions.transcription</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["audioEncoding"] = new(
                "Audio encoding sent in `transcribeConfig.audioEncoding` (`AUTO_DETECT`, `LINEAR16`, `MP3`, `OGG_OPUS`, `FLAC`, `MP4`, `MXF`, or `WEBM`). Defaults to `AUTO_DETECT`. The synchronous endpoint requires a container format (WAV, MP3, OGG, FLAC, M4A, or WebM)."
            ),
            ["language"] = new(
                "Language hint in ISO 639-1 or BCP-47 format (e.g. `en`, `en-US`). Biases recognition and constrains the output script for supported languages."
            ),
            ["sampleRate"] = new(
                "Sample rate of the audio in Hz (`sampleRateHertz`). Optional for container formats where the sample rate is read from the file header."
            ),
            ["numberOfChannels"] = new(
                "Number of audio channels. Optional for container formats where the channel count is read from the file header."
            ),
            ["prompts"] = new(
                "Custom vocabulary terms (names, jargon, acronyms) that softly bias recognition (up to 100 prompts per request)."
            ),
            ["includeWordTimestamps"] = new(
                "Whether to include per-word timing information in the response. Defaults to `true` in this provider so that `result.segments` is populated; set to `false` to disable."
            ),
            ["voiceProfile"] = new(
                "Voice profile detection settings (`enableVoiceProfile`, `topN`, `allowedLabels`). Mapped to `transcribeConfig.voiceProfileConfig`."
            ),
        };
}

/// <summary>Inworld model catalog. Maps to <c>inworld-model-catalog.ts</c>.</summary>
internal static class InworldModelCatalog
{
    /// <summary>Maps to <c>inworldSpeechModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> SpeechModelIds =
    [
        "inworld-tts-2",
        "inworld-tts-2-flash",
    ];

    /// <summary>Maps to <c>inworldTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TranscriptionModelIds =
    [
        "inworld/inworld-stt-1",
    ];

    /// <summary>Entries of every known model id. Maps to <c>inworldModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<InworldRequestConfig>> Entries =
        BuildEntries();

    /// <summary>Returns the entry of a speech model. Maps to <c>getInworldSpeechModelEntry</c>.</summary>
    internal static ModelEntry<InworldRequestConfig> GetInworldSpeechModelEntry(string modelId)
    {
        // Maps to speechDefinitions: deliveryMode, temperature, steering, reasoning and customPronunciation per model.
        (
            bool DeliveryMode,
            bool Temperature,
            bool Steering,
            bool Reasoning,
            bool CustomPronunciation
        )? definition = modelId switch
        {
            "inworld-tts-2" => (true, false, true, true, true),
            "inworld-tts-2-flash" => (false, true, false, false, false),
            _ => null,
        };
        var speech = new InworldSpeechCapabilities
        {
            Instructions = ModelCapability.Unsupported,
            DeliveryMode = Capability(definition?.DeliveryMode),
            Temperature = Capability(definition?.Temperature),
            Steering = Capability(definition?.Steering),
            Reasoning = Capability(definition?.Reasoning),
            CustomPronunciation = Capability(definition?.CustomPronunciation),
        };
        var options = InworldProviderOptions.Speech.Keys.ToDictionary(
            key => key,
            _ => definition is not null ? ModelCapability.Supported : ModelCapability.Unknown,
            StringComparer.Ordinal
        );
        options["bitRate"] = ModelCapability.When(
            "Applies to compressed formats (MP3 and OGG_OPUS) only."
        );
        options["deliveryMode"] = speech.DeliveryMode;
        options["temperature"] = speech.Temperature;
        options["synthesisContext"] =
            definition is null ? ModelCapability.Unknown
            : speech.Reasoning.IsSupported ? ModelCapability.Supported
            : ModelCapability.When(
                "previousRequests is supported; reasoning and reasoningContext require inworld-tts-2."
            );
        options["enableCustomPronunciation"] = speech.CustomPronunciation;
        options["pronunciationDictionarySettings"] = speech.CustomPronunciation;

        return new ModelEntry<InworldRequestConfig>
        {
            Capabilities = new ModelCapabilities { Speech = speech },
            ProviderOptions = new ModelProviderOptions { Speech = options },
        };
    }

    /// <summary>Returns the entry of a transcription model. Maps to <c>getInworldTranscriptionModelEntry</c>.</summary>
    internal static ModelEntry<InworldRequestConfig> GetInworldTranscriptionModelEntry(
        string modelId
    )
    {
        var known = TranscriptionModelIds.Contains(modelId);
        var options = InworldProviderOptions.Transcription.Keys.ToDictionary(
            key => key,
            _ => known ? ModelCapability.Supported : ModelCapability.Unknown,
            StringComparer.Ordinal
        );
        options["language"] = ModelCapability.When(
            "A hint only; the model detects the spoken language and does not return a detected language code."
        );
        return new ModelEntry<InworldRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Transcription = new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.Supported,
                    Streaming = ModelCapability.Unsupported,
                    Duration = ModelCapability.Supported,
                    Segments = ModelCapability.When(
                        "Returned when includeWordTimestamps is true (the default)."
                    ),
                    Language = ModelCapability.Unsupported,
                },
            },
            ProviderOptions = new ModelProviderOptions { Transcription = options },
            RequestConfig = new InworldRequestConfig
            {
                Transcription = new InworldTranscriptionRequestConfig
                {
                    IncludeWordTimestamps = true,
                },
            },
        };
    }

    private static ModelCapability Capability(bool? value) =>
        value is { } known ? ModelCapability.From(known) : ModelCapability.Unknown;

    private static Dictionary<string, ModelEntry<InworldRequestConfig>> BuildEntries()
    {
        var catalog = new Dictionary<string, ModelEntry<InworldRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var id in SpeechModelIds)
        {
            Merge(catalog, id, GetInworldSpeechModelEntry(id));
        }

        foreach (var id in TranscriptionModelIds)
        {
            Merge(catalog, id, GetInworldTranscriptionModelEntry(id));
        }

        return catalog;
    }

    private static void Merge(
        Dictionary<string, ModelEntry<InworldRequestConfig>> catalog,
        string id,
        ModelEntry<InworldRequestConfig> entry
    )
    {
        if (!catalog.TryGetValue(id, out var previous))
        {
            catalog[id] = entry;
            return;
        }

        catalog[id] = new ModelEntry<InworldRequestConfig>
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
