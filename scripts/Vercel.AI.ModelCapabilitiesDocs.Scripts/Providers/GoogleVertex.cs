// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/google-vertex.mjs</c>.</summary>
internal static class GoogleVertex
{
    /// <summary>Upstream <c>googleVertexDocs</c>.</summary>
    public static ProviderDocs GoogleVertexDocs { get; } =
        new(
            "docs/articles/models/google-generative-ai.md",
            Models(GoogleVertexModelCatalog.GoogleVertexModelCatalogEntries),
            [
                new(
                    "google-vertex-language",
                    capabilities => capabilities.Language,
                    [
                        Language("Image Input", language => language.Inputs.Image),
                        Language("Object Generation", language => language.ObjectGeneration),
                        Language("Tool Usage", language => language.Tools.Usage),
                        Language("Tool Streaming", language => language.Tools.Streaming),
                    ]
                ),
                new(
                    "google-vertex-embedding",
                    capabilities => capabilities.Embedding,
                    [
                        Embedding(
                            "Max Values Per Call",
                            embedding => embedding.MaxEmbeddingsPerCall,
                            Text
                        ),
                        Embedding("Parallel Calls", embedding => embedding.SupportsParallelCalls),
                        Embedding("Multimodal", embedding => embedding.Multimodal),
                    ]
                ),
                new(
                    "google-vertex-image",
                    capabilities => capabilities.Image,
                    [
                        Image("Image Generation", image => image.ImageGeneration),
                        Image("Image Editing", image => image.FileInput),
                        Image(
                            "Aspect Ratios",
                            image => image.AspectRatios,
                            value => string.Join(", ", (IReadOnlyList<string>)value!)
                        ),
                    ]
                )
                {
                    Filter = model =>
                        (model.Capabilities.Image as GoogleVertexImageCapabilities)?.ImageGeneration
                            is not null,
                },
                new(
                    "google-vertex-video",
                    capabilities => capabilities.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Audio Support", video =>
                            video.GenerateAudio
                        ),
                    ]
                ),
                new(
                    "google-vertex-speech",
                    capabilities => capabilities.Speech,
                    [
                        Speech("Multi-speaker", speech => speech.MultiSpeaker),
                        Speech("Style via instructions", speech => speech.Instructions),
                    ]
                ),
                new(
                    "google-vertex-transcription",
                    capabilities => capabilities.Transcription,
                    [
                        Transcription(
                            "Word timestamps",
                            transcription => transcription.WordTimestampDescription,
                            Text
                        ),
                        Transcription(
                            "Language detection",
                            transcription => transcription.LanguageDetectionDescription,
                            Text
                        ),
                    ]
                )
                {
                    Filter = model =>
                        (
                            model.Capabilities.Transcription
                            as GoogleVertexTranscriptionCapabilities
                        )?.WordTimestampDescription
                            is not null,
                },
                new(
                    "google-vertex-anthropic",
                    capabilities => capabilities.Language,
                    [
                        Language("Image Input", language => language.Inputs.Image),
                        Language("Object Generation", language => language.ObjectGeneration),
                        Language("Tool Usage", language => language.Tools.Usage),
                        Language("Tool Streaming", language => language.Tools.Streaming),
                        Language("Computer Use", language =>
                            ((GoogleVertexAnthropicToolCapabilities)language.Tools).ComputerUse
                        ),
                    ]
                )
                {
                    Entries = Models(GoogleVertexModelCatalog.GoogleVertexAnthropicModelCatalog),
                },
                new(
                    "google-vertex-xai",
                    capabilities => capabilities.Language,
                    [Language("Reasoning", language => language.Reasoning.Support)]
                )
                {
                    Entries = Models(GoogleVertexModelCatalog.GoogleVertexXaiModelCatalog),
                },
                new(
                    "google-vertex-maas",
                    capabilities => capabilities.Language,
                    [
                        CapabilityColumn.Of<GoogleVertexMaasLanguageCapabilities>(
                            "Provider",
                            language => language.Publisher,
                            Text
                        ),
                    ]
                )
                {
                    Entries = Models(GoogleVertexModelCatalog.GoogleVertexMaasModelCatalog),
                },
                new(
                    "google-vertex-transcription-all",
                    capabilities => capabilities.Transcription,
                    [
                        Transcription("Transcription", transcription =>
                            transcription.Transcription
                        ),
                        Transcription("Streaming", transcription => transcription.Streaming),
                        Transcription("Duration", transcription => transcription.Duration),
                        Transcription("Segments", transcription => transcription.Segments),
                        Transcription("Language", transcription => transcription.Language),
                    ]
                ),
            ]
        )
        {
            // The order of upstream googleVertexProviderOptions.
            ProviderOptions =
            [
                new("language", GoogleVertexProviderOptions.Language),
                new("image", GoogleVertexProviderOptions.Image),
                new("embedding", GoogleVertexProviderOptions.Embedding),
                new("speech", GoogleVertexProviderOptions.Speech),
                new("transcription", GoogleVertexProviderOptions.Transcription),
                new("video", GoogleVertexProviderOptions.Video),
            ],
            ProviderOptionTables = [new("google-vertex-provider-options")],
        };

    private static List<CatalogModel> Models(
        IReadOnlyDictionary<string, ModelEntry<VertexRequestConfig>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];

    private static string Text(object? value) =>
        Convert.ToString(value, CultureInfo.InvariantCulture)
        ?? throw new InvalidOperationException("Missing capability value.");

    private static CapabilityColumn Language(
        string heading,
        Func<LanguageCapabilities, object?> value
    ) => CapabilityColumn.Of(heading, value);

    private static CapabilityColumn Embedding(
        string heading,
        Func<GoogleVertexEmbeddingCapabilities, object?> value,
        Func<object?, string>? format = null
    ) => CapabilityColumn.Of(heading, value, format);

    private static CapabilityColumn Image(
        string heading,
        Func<GoogleVertexImageCapabilities, object?> value,
        Func<object?, string>? format = null
    ) => CapabilityColumn.Of(heading, value, format);

    private static CapabilityColumn Speech(
        string heading,
        Func<GoogleVertexSpeechCapabilities, object?> value
    ) => CapabilityColumn.Of(heading, value);

    private static CapabilityColumn Transcription(
        string heading,
        Func<GoogleVertexTranscriptionCapabilities, object?> value,
        Func<object?, string>? format = null
    ) => CapabilityColumn.Of(heading, value, format);
}
