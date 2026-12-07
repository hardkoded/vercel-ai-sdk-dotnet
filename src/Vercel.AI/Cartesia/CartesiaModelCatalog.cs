// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Cartesia;

/// <summary>Realtime capabilities of a Cartesia model. Maps to the <c>realtime</c> section of <c>getCartesiaRealtimeModelEntry</c>.</summary>
internal sealed class CartesiaRealtimeCapabilities : RealtimeCapabilities
{
    /// <summary>Upstream <c>transcription</c>.</summary>
    public bool Transcription { get; init; }

    /// <summary>Upstream <c>turnDetection</c>.</summary>
    public bool TurnDetection { get; init; }

    /// <summary>Upstream <c>keyterms</c>.</summary>
    public bool Keyterms { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.cartesia</c>. Maps to <c>cartesiaProviderOptions</c>.</summary>
internal static class CartesiaProviderOptions
{
    /// <summary>Maps to <c>cartesiaProviderOptions.speech</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Speech =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["container"] = new("Container format for the output audio (raw, wav, mp3)."),
            ["encoding"] = new(
                "Encoding type for the audio output (pcm_f32le, pcm_s16le, pcm_mulaw, pcm_alaw)."
            ),
            ["sampleRate"] = new(
                "Sample rate for the output audio in Hz (e.g. 8000, 16000, 22050, 24000, 44100, 48000)."
            ),
            ["bitRate"] = new(
                "Bitrate for mp3 output in bits per second (e.g. 32000, 64000, 128000, 192000)."
            ),
            ["speed"] = new("Controls the speed of the generated speech."),
            ["volume"] = new(
                "Volume of the generated speech, between 0.5 and 2. Sonic 3 and newer."
            ),
            ["emotion"] = new(
                "Emotion of the generated speech. Beta, works best with English. Sonic 3 and newer."
            ),
            ["language"] = new("The language to generate speech in (ISO 639-1 code)."),
            ["locale"] = new(
                "The regional locale code to generate speech in (e.g. 'en-GB', 'es-MX'). Supported for Sonic 3.6 and later."
            ),
            ["normalization"] = new(
                "Controls text normalization ('auto', 'off', or a language or locale code)."
            ),
            ["pronunciationDictionaryId"] = new(
                "ID of a pronunciation dictionary created with the Cartesia API. Sonic 3 and newer."
            ),
        };

    /// <summary>Maps to <c>cartesiaProviderOptions.transcription</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Transcription =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["language"] = new("The language of the audio (ISO 639-1 code). Defaults to English."),
            ["timestampGranularities"] = new(
                "The timestamp granularities to populate. Currently only `word` is supported."
            ),
            ["streaming"] = new("Options for realtime Ink 2 transcription over WebSocket."),
        };

    /// <summary>Maps to <c>cartesiaProviderOptions.realtime</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Realtime =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal);
}

/// <summary>Cartesia model catalog. Maps to <c>cartesia-model-catalog.ts</c>.</summary>
public static partial class CartesiaModelCatalog
{
    /// <summary>Maps to <c>cartesiaSpeechModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> SpeechModelIds =
    [
        "sonic-3.5",
        "sonic-3",
        "sonic-2",
        "sonic-turbo",
        "sonic-latest",
    ];

    /// <summary>Maps to <c>cartesiaTranscriptionModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> TranscriptionModelIds = ["ink-whisper", "ink-2"];

    /// <summary>Maps to <c>cartesiaRealtimeModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> RealtimeModelIds = ["ink-2"];

    /// <summary>Entries of every known model id. Maps to <c>cartesiaModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        BuildEntries();

    /// <summary>Returns the entry of a speech model. Maps to <c>getCartesiaSpeechModelEntry</c>.</summary>
    internal static ModelEntry<object> GetCartesiaSpeechModelEntry(string modelId)
    {
        var known = SpeechModelIds.Contains(modelId);
        var sonic3 = modelId is "sonic-3" or "sonic-3.5";
        var sonic3Only = !known
            ? ModelCapability.Unknown
            : sonic3
                ? ModelCapability.Supported
                : modelId == "sonic-latest"
                    ? ModelCapability.Unknown
                    : ModelCapability.Unsupported;
        var options = CartesiaProviderOptions.Speech.Keys.ToDictionary(
            key => key,
            _ => known ? ModelCapability.Supported : ModelCapability.Unknown,
            StringComparer.Ordinal
        );
        options["volume"] = sonic3Only;
        options["emotion"] = sonic3Only;
        options["pronunciationDictionaryId"] = sonic3Only;
        options["locale"] = ModelCapability.When(
            "Requires Sonic 3.6 or later; cannot be combined with language."
        );

        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Speech = new SpeechCapabilities { Instructions = ModelCapability.Unsupported },
            },
            ProviderOptions = new ModelProviderOptions { Speech = options },
        };
    }

    /// <summary>Returns the entry of a transcription model. Maps to <c>getCartesiaTranscriptionModelEntry</c>; named differently because the public <c>GetCartesiaTranscriptionModelEntry</c> already returns <see cref="CartesiaTranscriptionCapabilities"/>.</summary>
    internal static ModelEntry<object> CreateCartesiaTranscriptionModelEntry(string modelId)
    {
        // Preserve dated Ink Whisper aliases and the streaming fallback for future IDs.
        var streaming =
            modelId != "ink-whisper" && !modelId.StartsWith("ink-whisper-", StringComparison.Ordinal);
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Transcription = new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.From(!streaming),
                    Streaming = ModelCapability.From(streaming),
                    Duration = ModelCapability.Supported,
                    Segments = ModelCapability.From(!streaming),
                    Language = ModelCapability.Supported,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Transcription = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["language"] = streaming
                        ? ModelCapability.When(
                            "Streaming transcription currently supports English only."
                        )
                        : ModelCapability.Supported,
                    ["timestampGranularities"] = ModelCapability.From(!streaming),
                    ["streaming"] = ModelCapability.From(streaming),
                },
            },
        };
    }

    /// <summary>Returns the entry of a realtime model. Maps to <c>getCartesiaRealtimeModelEntry</c>.</summary>
    internal static ModelEntry<object> GetCartesiaRealtimeModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Realtime = new CartesiaRealtimeCapabilities
                {
                    Conversation = "continuous",
                    Transports = ["websocket"],
                    Connections = ["client-secret-websocket"],
                    Transcription = true,
                    TurnDetection = true,
                    Keyterms = true,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Realtime = new Dictionary<string, ModelCapability>(StringComparer.Ordinal),
            },
        };

    private static Dictionary<string, ModelEntry<object>> BuildEntries()
    {
        var catalog = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var id in SpeechModelIds)
        {
            Merge(catalog, id, GetCartesiaSpeechModelEntry(id));
        }

        foreach (var id in TranscriptionModelIds)
        {
            Merge(catalog, id, CreateCartesiaTranscriptionModelEntry(id));
        }

        foreach (var id in RealtimeModelIds)
        {
            Merge(catalog, id, GetCartesiaRealtimeModelEntry(id));
        }

        return catalog;
    }

    private static void Merge(
        Dictionary<string, ModelEntry<object>> catalog,
        string id,
        ModelEntry<object> entry
    )
    {
        if (!catalog.TryGetValue(id, out var previous))
        {
            catalog[id] = entry;
            return;
        }

        catalog[id] = new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Speech = entry.Capabilities.Speech ?? previous.Capabilities.Speech,
                Transcription =
                    entry.Capabilities.Transcription ?? previous.Capabilities.Transcription,
                Realtime = entry.Capabilities.Realtime ?? previous.Capabilities.Realtime,
            },
            ProviderOptions = new ModelProviderOptions
            {
                Speech = entry.ProviderOptions?.Speech ?? previous.ProviderOptions?.Speech,
                Transcription =
                    entry.ProviderOptions?.Transcription
                    ?? previous.ProviderOptions?.Transcription,
                Realtime = entry.ProviderOptions?.Realtime ?? previous.ProviderOptions?.Realtime,
            },
            RequestConfig = entry.RequestConfig ?? previous.RequestConfig,
        };
    }
}
