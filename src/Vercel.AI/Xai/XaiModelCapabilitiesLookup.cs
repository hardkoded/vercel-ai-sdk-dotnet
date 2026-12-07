// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Xai;

/// <summary>Public model capability lookup. Upstream <c>xaiModelCapabilities</c>.</summary>
public static class XaiModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = XaiProviderOptions.Language,
        Image = XaiProviderOptions.Image,
        Speech = XaiProviderOptions.Speech,
        Transcription = XaiProviderOptions.Transcription,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["responses"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        ModelEntry<object> entry;
        if (XaiModelCatalog.Entries.TryGetValue(modelId, out var catalogEntry))
        {
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = catalogEntry.Language is { } language
                        ? new LanguageCapabilities
                        {
                            Inputs = language.Inputs,
                            ObjectGeneration = language.ObjectGeneration,
                            Tools = language.Tools,
                            Reasoning = new LanguageReasoningCapabilities
                            {
                                Support = language.Reasoning.Support,
                                Efforts = language.Reasoning.Efforts,
                            },
                            Sampling = language.Sampling,
                        }
                        : null,
                    Image = catalogEntry.Image is { } image
                        ? new ImageCapabilities
                        {
                            SizesDescription = image.SizesDescription,
                            FileInput = image.FileInput,
                            MaskInput = image.MaskInput,
                            MaxImagesPerCall = image.MaxImagesPerCall,
                        }
                        : null,
                    Speech = catalogEntry.Speech is { } speech
                        ? new SpeechCapabilities { Instructions = speech.Instructions }
                        : null,
                    Transcription = catalogEntry.Transcription is { } transcription
                        ? new TranscriptionCapabilities
                        {
                            Transcription = transcription.Transcription,
                            Streaming = transcription.Streaming,
                            Duration = transcription.Duration,
                            Segments = transcription.Segments,
                            Language = transcription.Language,
                        }
                        : null,
                    Realtime = catalogEntry.Realtime,
                },
                ProviderOptions = catalogEntry.ProviderOptions,
            };
        }
        else if (Array.IndexOf(XaiModelCatalog.VideoModelIds.ToArray(), modelId) >= 0)
        {
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Video = new VideoCapabilities() },
            };
        }
        else
        {
            return null;
        }

        return GetModelCapabilities.Invoke(
            "xai",
            modelId,
            new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal)
            {
                [modelId] = entry,
            },
            s_providerOptions,
            s_endpoints
        );
    }
}
