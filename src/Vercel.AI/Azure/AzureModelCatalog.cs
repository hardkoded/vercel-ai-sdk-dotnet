// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Azure;

/// <summary>Request routing of an Azure-owned model. Maps to <c>AzureRequestConfig</c> in <c>azure-model-catalog.ts</c>.</summary>
public sealed class AzureModelRequestConfig
{
    internal AzureModelRequestConfig(
        bool maiImage,
        string? speechVoiceModel,
        string? transcribeName,
        bool transcribeSupportsTimestamps,
        bool maiStreamingTranscription,
        IReadOnlyDictionary<string, bool>? imageProviderOptions = null
    )
    {
        ImageProviderOptions = imageProviderOptions;
        MaiImage = maiImage;
        SpeechVoiceModel = speechVoiceModel;
        TranscribeName = transcribeName;
        TranscribeSupportsTimestamps = transcribeSupportsTimestamps;
        MaiStreamingTranscription = maiStreamingTranscription;
    }

    /// <summary>Image provider options the model supports, by name. Null for models without an image entry. Maps to <c>providerOptions.image</c>.</summary>
    public IReadOnlyDictionary<string, bool>? ImageProviderOptions { get; }

    /// <summary>True when the model uses the MAI image API. Maps to <c>image.api === 'mai'</c>.</summary>
    public bool MaiImage { get; }

    /// <summary>Voice model name for the Azure Speech API, for example <c>MAI-Voice-2</c>. Maps to <c>speech.voiceModel</c>.</summary>
    public string? SpeechVoiceModel { get; }

    /// <summary>Model name for the Azure Speech transcription API. Maps to <c>transcription.name</c>.</summary>
    public string? TranscribeName { get; }

    /// <summary>True when the Speech transcription model returns timestamps. Maps to <c>transcription.supportsTimestamps</c>.</summary>
    public bool TranscribeSupportsTimestamps { get; }

    /// <summary>True when the model uses MAI streaming transcription. Maps to <c>transcription.api === 'mai'</c>.</summary>
    public bool MaiStreamingTranscription { get; }
}

/// <summary>Azure-owned models. Maps to <c>azureModelCatalog</c> in <c>azure-model-catalog.ts</c>.</summary>
public static class AzureModelCatalog
{
    private static readonly Dictionary<string, AzureModelRequestConfig> Entries = new(
        StringComparer.Ordinal
    )
    {
        ["mai-image-2.5"] = Image(),
        ["mai-image-2.5-flash"] = Image(),
        ["mai-image-2.5-pro"] = Image(),
        ["mai-image-2.6"] = Image(webGrounding: true),
        ["mai-image-2.6-flash"] = Image(webGrounding: true),
        ["mai-image-2.7"] = Image(webGrounding: true, background: true),
        ["mai-image-2.7-flash"] = Image(webGrounding: true, background: true),
        ["mai-voice-2.1-flash"] = Speech("MAI-Voice-2.1-Flash"),
        ["mai-voice-2.1"] = Speech("MAI-Voice-2.1"),
        ["mai-voice-2-flash"] = Speech("MAI-Voice-2-Flash"),
        ["mai-voice-2"] = Speech("MAI-Voice-2"),
        ["mai-transcribe-2.5"] = new AzureModelRequestConfig(
            false,
            null,
            "MAI-Transcribe-2.5",
            true,
            false
        ),
        ["mai-transcribe-2"] = new AzureModelRequestConfig(
            false,
            null,
            "MAI-Transcribe-2",
            true,
            false
        ),
        ["mai-transcribe-1.5"] = new AzureModelRequestConfig(
            false,
            null,
            "MAI-Transcribe-1.5",
            false,
            false
        ),
        ["mai-transcribe-2-streaming"] = new AzureModelRequestConfig(
            false,
            null,
            null,
            false,
            true
        ),
    };

    /// <summary>
    /// The <c>capabilities</c> of the entries of <c>azureModelCatalog</c>, in catalog order.
    /// </summary>
    internal static IReadOnlyList<KeyValuePair<string, ModelCapabilities>> Capabilities =>
        [
            .. Entries.Select(pair => new KeyValuePair<string, ModelCapabilities>(
                pair.Key,
                CreateCapabilities(pair.Value)
            )),
        ];

    private static ModelCapabilities CreateCapabilities(AzureModelRequestConfig config)
    {
        if (config.MaiImage)
        {
            return new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    SizesDescription = "Sides must be multiples of 16 and at least 768 pixels.",
                    FileInput = ModelCapability.Supported,
                    MaskInput = ModelCapability.Unsupported,
                    MaxImagesPerCall = 1,
                },
            };
        }

        if (config.SpeechVoiceModel is not null)
        {
            return new ModelCapabilities
            {
                Speech = new SpeechCapabilities { Instructions = ModelCapability.Unsupported },
            };
        }

        if (config.MaiStreamingTranscription)
        {
            return new ModelCapabilities
            {
                Transcription = new TranscriptionCapabilities
                {
                    Transcription = ModelCapability.Unsupported,
                    Streaming = ModelCapability.Supported,
                    Duration = ModelCapability.When(
                        "Requires an audio format with a known byte rate."
                    ),
                    Segments = ModelCapability.Unsupported,
                    Language = ModelCapability.When("Reports the configured language hint."),
                },
            };
        }

        return new ModelCapabilities
        {
            Transcription = new TranscriptionCapabilities
            {
                Transcription = ModelCapability.Supported,
                Streaming = ModelCapability.Unsupported,
                Duration = ModelCapability.Supported,
                Segments = ModelCapability.From(config.TranscribeSupportsTimestamps),
                Language = ModelCapability.Supported,
            },
        };
    }

    /// <summary>Returns the entry for <paramref name="modelId"/>, case-insensitively, or null. Maps to <c>getAzureModelEntry</c>.</summary>
    public static AzureModelRequestConfig? GetAzureModelEntry(string modelId)
    {
        return Entries.TryGetValue(modelId.ToLowerInvariant(), out var entry) ? entry : null;
    }

    private static AzureModelRequestConfig Image(bool webGrounding = false, bool background = false)
    {
        return new AzureModelRequestConfig(
            true,
            null,
            null,
            false,
            false,
            new Dictionary<string, bool>(StringComparer.Ordinal)
            {
                ["api"] = true,
                ["autoAspectRatio"] = webGrounding,
                ["webGrounding"] = webGrounding,
                ["background"] = background,
            }
        );
    }

    private static AzureModelRequestConfig Speech(string voiceModel)
    {
        return new AzureModelRequestConfig(false, voiceModel, null, false, false);
    }
}
