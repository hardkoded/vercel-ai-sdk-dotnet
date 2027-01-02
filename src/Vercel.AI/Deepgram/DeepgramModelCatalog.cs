// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Deepgram;

/// <summary>Known options accepted under <c>providerOptions.deepgram</c>. Maps to <c>deepgramProviderOptions</c>.</summary>
public static class DeepgramProviderOptions
{
    /// <summary>Speech options (<c>deepgramProviderOptions.speech</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["bitRate"] = new(
                "Bitrate of the audio in bits per second. Can be a number or predefined enum value."
            ),
            ["container"] = new("Container format for the output audio (mp3, wav, etc.)."),
            ["encoding"] = new("Encoding type for the audio output (linear16, mulaw, alaw, etc.)."),
            ["sampleRate"] = new(
                "Sample rate for the output audio in Hz (8000, 16000, 24000, 44100, 48000)."
            ),
            ["callback"] = new(
                "URL to which Deepgram would deliver the audio asynchronously. Deepgram answers callback requests with a JSON acknowledgement instead of audio, so `generateSpeech` rejects this option."
            ),
            ["callbackMethod"] = new(
                "HTTP method by which the callback request will be made (POST or PUT)."
            ),
            ["expressivity"] = new(
                "Flux TTS only (beta): delivery register from -2 (calm) to 2 (animated)."
            ),
            ["mipOptOut"] = new("Opts out requests from the Deepgram Model Improvement Program."),
            ["tag"] = new(
                "Label your requests for the purpose of identification during usage reporting."
            ),
        };

    /// <summary>Transcription options (<c>deepgramProviderOptions.transcription</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["language"] = new(
                "Language to use for transcription. If not specified, Deepgram defaults to English. Use `detectLanguage: true` to enable automatic language detection."
            ),
            ["detectLanguage"] = new(
                "Whether to enable automatic language detection. When true, Deepgram will detect the language of the audio."
            ),
            ["smartFormat"] = new(
                "Whether to use smart formatting, which formats written-out numbers, dates, times, etc."
            ),
            ["punctuate"] = new("Whether to add punctuation to the transcript."),
            ["paragraphs"] = new("Whether to format the transcript into paragraphs."),
            ["summarize"] = new(
                "Whether to generate a summary of the transcript. Use 'v2' for the latest version or false to disable."
            ),
            ["topics"] = new("Whether to identify topics in the transcript."),
            ["intents"] = new("Whether to identify intents in the transcript."),
            ["sentiment"] = new("Whether to analyze sentiment in the transcript."),
            ["detectEntities"] = new("Whether to detect and tag named entities in the transcript."),
            ["redact"] = new(
                "Specify terms or patterns to redact from the transcript. Can be a string or array of strings."
            ),
            ["replace"] = new("Find and replace terms in the transcript, as `find:replacement`."),
            ["search"] = new("Term or phrase to search for in the transcript."),
            ["keyterm"] = new(
                "Key terms to boost recognition of. Each list entry is sent as a separate `keyterm` parameter; a single string is one term."
            ),
            ["diarize"] = new("Whether to identify different speakers in the audio."),
            ["utterances"] = new("Whether to segment the transcript into utterances."),
            ["uttSplit"] = new(
                "Minimum duration of silence (in seconds) to trigger a new utterance."
            ),
            ["fillerWords"] = new(
                "Whether to include filler words (um, uh, etc.) in the transcript."
            ),
            ["mipOptOut"] = new("Opts out requests from the Deepgram Model Improvement Program."),
            ["redactUsage"] = new(
                "Store `[REDACTED]` in Deepgram's usage records in place of the user-supplied text parameters (such as `keyterm`, `replace` and `search`). Does not change the transcription or the response."
            ),
            ["streaming"] = new(
                "Options for live transcription over the /v1/listen (Nova) and /v2/listen (Flux) WebSockets."
            ),
        };
}

/// <summary>Capabilities of a Deepgram transcription model. Maps to <c>getDeepgramTranscriptionModelEntry</c>'s result.</summary>
public sealed class DeepgramTranscriptionCapabilities
{
    internal DeepgramTranscriptionCapabilities(
        bool flux,
        TranscriptionCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        Flux = flux;
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
        Streaming = capabilities.Streaming.IsSupported;
        MipOptOut = providerOptions["mipOptOut"].IsSupported;
    }

    /// <summary>True for Flux models, which only the turn-based <c>/v2/listen</c> WebSocket serves. Maps to <c>requestConfig.transcription.flux</c>.</summary>
    public bool Flux { get; }

    /// <summary>True when the model lists <c>mipOptOut</c> as a supported transcription option.</summary>
    public bool MipOptOut { get; }

    /// <summary>True when the model streams: Nova models over <c>/v1/listen</c> and Flux models over <c>/v2/listen</c>.</summary>
    public bool Streaming { get; }

    /// <summary>Upstream <c>capabilities.transcription</c>.</summary>
    public TranscriptionCapabilities Capabilities { get; }

    /// <summary>Upstream <c>providerOptions.transcription</c>, keyed by the options of <see cref="DeepgramProviderOptions.Transcription"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>A Deepgram speech voice family. Maps to <c>requestConfig.speech.voiceFamily</c>.</summary>
public sealed class DeepgramSpeechVoiceFamily
{
    internal DeepgramSpeechVoiceFamily(string name, string defaultVoice)
    {
        Name = name;
        DefaultVoice = defaultVoice;
    }

    /// <summary>The family id: <c>aura</c>, <c>aura-2</c> or <c>flux</c>.</summary>
    public string Name { get; }

    /// <summary>The English voice used when no voice is set.</summary>
    public string DefaultVoice { get; }
}

/// <summary>Request configuration of a Deepgram speech model id. Maps to <c>getDeepgramSpeechModelEntry</c>'s result.</summary>
public sealed class DeepgramSpeechCapabilities
{
    internal DeepgramSpeechCapabilities(
        DeepgramSpeechVoiceFamily? voiceFamily,
        bool flux,
        SpeechCapabilities capabilities,
        IReadOnlyDictionary<string, ModelCapability> providerOptions
    )
    {
        VoiceFamily = voiceFamily;
        Flux = flux;
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>Set for a bare family id (<c>aura</c>, <c>aura-2</c>, <c>flux</c>) that composes the model id from the voice and language; otherwise null.</summary>
    public DeepgramSpeechVoiceFamily? VoiceFamily { get; }

    /// <summary>True for Flux voices (<c>flux-&lt;voice&gt;-&lt;language&gt;</c>), served only by <c>/v2/speak</c>. Aura voices are served only by <c>/v1/speak</c>.</summary>
    public bool Flux { get; }

    /// <summary>Upstream <c>capabilities.speech</c>.</summary>
    public SpeechCapabilities Capabilities { get; }

    /// <summary>Upstream <c>providerOptions.speech</c>, keyed by the options of <see cref="DeepgramProviderOptions.Speech"/>.</summary>
    public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
}

/// <summary>Deepgram model catalog. Maps to <c>deepgram-model-catalog.ts</c>.</summary>
public static class DeepgramModelCatalog
{
    /// <summary>Known speech voice family ids. Maps to <c>deepgramSpeechModelIds</c>.</summary>
    internal static readonly string[] DeepgramSpeechModelIds = ["aura", "aura-2", "flux"];

    // English voices used when no voice is set, by voice family. Maps to `deepgramSpeechDefaultVoices`.
    private static readonly Dictionary<string, string> DeepgramSpeechDefaultVoices = new(
        StringComparer.Ordinal
    )
    {
        // The default of Deepgram's API.
        ["aura"] = "asteria",
        // The first featured voice, https://developers.deepgram.com/docs/tts-models.
        ["aura-2"] = "thalia",
        // The default of Deepgram's CLI.
        ["flux"] = "alexis",
    };

    /// <summary>Known transcription model ids. Maps to <c>deepgramTranscriptionModelIds</c>.</summary>
    internal static readonly string[] DeepgramTranscriptionModelIds =
    [
        "base",
        "base-general",
        "base-meeting",
        "base-phonecall",
        "base-finance",
        "base-conversationalai",
        "base-voicemail",
        "base-video",
        "enhanced",
        "enhanced-general",
        "enhanced-meeting",
        "enhanced-phonecall",
        "enhanced-finance",
        "flux-general-en",
        "flux-general-multi",
        "nova",
        "nova-general",
        "nova-phonecall",
        "nova-medical",
        "nova-2",
        "nova-2-general",
        "nova-2-meeting",
        "nova-2-phonecall",
        "nova-2-finance",
        "nova-2-conversationalai",
        "nova-2-voicemail",
        "nova-2-video",
        "nova-2-medical",
        "nova-2-drivethru",
        "nova-2-automotive",
        "nova-2-atc",
        "nova-3",
        "nova-3-general",
        "nova-3-medical",
    ];

    /// <summary>Returns the request configuration of a speech model id. Maps to <c>getDeepgramSpeechModelEntry</c>.</summary>
    public static DeepgramSpeechCapabilities GetDeepgramSpeechModelEntry(string modelId)
    {
        modelId ??= string.Empty;
        // The listed ids are voice families: the voice and language call options select the upstream model.
        var voiceFamily = DeepgramSpeechDefaultVoices.TryGetValue(modelId, out var defaultVoice)
            ? new DeepgramSpeechVoiceFamily(modelId, defaultVoice)
            : null;
        // Flux TTS voices (`flux-<voice>-<language>`) are served only by /v2/speak; Aura voices only by /v1/speak.
        var flux = modelId == "flux" || modelId.StartsWith("flux-", StringComparison.Ordinal);
        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var key in DeepgramProviderOptions.Speech.Keys)
        {
            providerOptions[key] = voiceFamily is not null
                ? ModelCapability.Supported
                : ModelCapability.Unknown;
        }

        providerOptions["callback"] = ModelCapability.Unsupported;
        providerOptions["callbackMethod"] = ModelCapability.Unsupported;
        providerOptions["expressivity"] =
            flux ? ModelCapability.Supported
            : voiceFamily is not null ? ModelCapability.Unsupported
            : ModelCapability.Unknown;
        return new DeepgramSpeechCapabilities(
            voiceFamily,
            flux,
            new SpeechCapabilities { Instructions = ModelCapability.Unsupported },
            providerOptions
        );
    }

    /// <summary>Returns the capabilities of a transcription model id. Maps to <c>getDeepgramTranscriptionModelEntry</c>.</summary>
    public static DeepgramTranscriptionCapabilities GetDeepgramTranscriptionModelEntry(
        string modelId
    )
    {
        modelId ??= string.Empty;
        var providerOptions = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);

        // Flux models are served only by the turn-based /v2/listen WebSocket; the /v1/listen batch and live endpoints
        // reject them.
        if (modelId.StartsWith("flux", StringComparison.Ordinal))
        {
            var multilingual = modelId.StartsWith("flux-general-multi", StringComparison.Ordinal);
            foreach (var key in DeepgramProviderOptions.Transcription.Keys)
            {
                providerOptions[key] = ModelCapability.Unsupported;
            }

            providerOptions["language"] = multilingual
                ? ModelCapability.When("Used as a single language hint.")
                : ModelCapability.Unsupported;
            providerOptions["redact"] = ModelCapability.When(
                "Number redaction only (numbers, aggressive_numbers)."
            );
            providerOptions["keyterm"] = ModelCapability.Supported;
            providerOptions["mipOptOut"] = ModelCapability.Supported;
            providerOptions["redactUsage"] = ModelCapability.Supported;
            providerOptions["streaming"] = ModelCapability.When(
                "Flux turn options only (eotThreshold, eagerEotThreshold, eotTimeoutMs, languageHints)."
            );
            return new DeepgramTranscriptionCapabilities(
                true,
                new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.Unsupported,
                    Streaming = ModelCapability.Supported,
                    Duration = ModelCapability.When(
                        "Computed from the audio that was sent; Flux reports no duration."
                    ),
                    Segments = ModelCapability.Supported,
                    Language = multilingual
                        ? ModelCapability.When("Returned when a language is detected.")
                        : ModelCapability.Supported,
                },
                providerOptions
            );
        }

        var known = Array.IndexOf(DeepgramTranscriptionModelIds, modelId) >= 0;
        foreach (var key in DeepgramProviderOptions.Transcription.Keys)
        {
            providerOptions[key] = known ? ModelCapability.Supported : ModelCapability.Unknown;
        }

        providerOptions["streaming"] = ModelCapability.When(
            "Streaming transcription only; the Flux turn options are ignored."
        );
        var batchOnly = ModelCapability.When("Batch transcription only.");
        foreach (
            var key in new[]
            {
                "detectLanguage",
                "paragraphs",
                "summarize",
                "topics",
                "intents",
                "sentiment",
                "utterances",
                "uttSplit",
            }
        )
        {
            providerOptions[key] = batchOnly;
        }

        // Deepgram supports entity detection on streaming for Nova, Nova-2, Nova-3 and Enhanced, not for Base models.
        if (modelId.StartsWith("base", StringComparison.Ordinal))
        {
            providerOptions["detectEntities"] = batchOnly;
        }

        // Deepgram offers keyterm prompting on Nova-3 models and Flux only.
        if (known && !modelId.StartsWith("nova-3", StringComparison.Ordinal))
        {
            providerOptions["keyterm"] = ModelCapability.Unsupported;
        }

        return new DeepgramTranscriptionCapabilities(
            false,
            new TranscriptionCapabilities
            {
                Transcription = ModelCapability.Supported,
                Streaming = ModelCapability.Supported,
                Duration = ModelCapability.Supported,
                Segments = ModelCapability.Supported,
                Language = ModelCapability.When(
                    "Returned when automatic language detection is enabled and the API supplies detected_language."
                ),
            },
            providerOptions
        );
    }
}
