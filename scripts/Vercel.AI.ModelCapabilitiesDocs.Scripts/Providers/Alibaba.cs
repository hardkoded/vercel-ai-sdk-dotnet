// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Alibaba;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/alibaba.mjs</c>.</summary>
internal static class Alibaba
{
    /// <summary>Upstream <c>alibabaDocs</c>.</summary>
    public static ProviderDocs AlibabaDocs { get; } =
        new(
            "docs/articles/models/alibaba.md",
            [
                .. AlibabaModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "alibaba-embedding",
                    model => Entry(model).Embedding?.Capabilities,
                    [
                        CapabilityColumn.Of<AlibabaEmbeddingCapabilities>(
                            "Default Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<AlibabaEmbeddingCapabilities>(
                            "Flexible Dimensions",
                            value => value.Dimensions,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<AlibabaEmbeddingCapabilities>(
                            "Max Values per Call",
                            value => value.MaxEmbeddingsPerCall,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "alibaba-video-t2v",
                    Video,
                    [
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Audio",
                            value => value.AudioMode,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Resolution",
                            value => value.ResolutionTiers,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Duration",
                            value => value.DurationRange,
                            CapabilityColumn.Text
                        ),
                    ]
                )
                {
                    Filter = model =>
                        Entry(model).Video
                            is { RequestConfig.Mode: "t2v", Capabilities.AudioMode: not null },
                },
                new(
                    "alibaba-video-i2v",
                    Video,
                    [
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Audio",
                            value => value.AudioMode,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Resolution",
                            value => value.ResolutionTiers,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Duration",
                            value => value.DurationRange,
                            CapabilityColumn.Text
                        ),
                    ]
                )
                {
                    Filter = model =>
                        Entry(model).Video
                            is { RequestConfig.Mode: "i2v", Capabilities.AudioMode: not null },
                },
                new(
                    "alibaba-video-r2v",
                    Video,
                    [
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Audio",
                            value => value.AudioMode,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Resolution",
                            value => value.ResolutionTiers,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>(
                            "Duration",
                            value => value.DurationRange,
                            CapabilityColumn.Text
                        ),
                    ]
                )
                {
                    Filter = model =>
                        Entry(model).Video
                            is { RequestConfig.Mode: "r2v", Capabilities.AudioMode: not null },
                },
                new(
                    "alibaba-language",
                    model => Entry(model).Language?.Capabilities,
                    [
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("Image Input", value =>
                            value.Language.Inputs.Image
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>(
                            "Object Generation",
                            value => value.Language.ObjectGeneration
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("Tool Usage", value =>
                            value.Language.Tools.Usage
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("Tool Streaming", value =>
                            value.Language.Tools.Streaming
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("JSON Schema", value =>
                            value.JsonSchema
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>(
                            "Preserved Thinking",
                            value => value.PreservedReasoning
                        ),
                    ]
                ),
                new(
                    "alibaba-video-all",
                    Video,
                    [
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Text Input", value =>
                            value.Video.Inputs.Text
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Image Input", value =>
                            value.Video.Inputs.Image
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("First Frame", value =>
                            value.Video.Inputs.FirstFrame
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Last Frame", value =>
                            value.Video.Inputs.LastFrame
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Reference Images", value =>
                            value.Video.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Reference Video", value =>
                            value.Video.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Audio", value =>
                            value.Video.GenerateAudio
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Aspect Ratio", value =>
                            value.Video.AspectRatio
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Resolution", value =>
                            value.Video.Resolution
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Duration", value =>
                            value.Video.Duration
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("FPS", value =>
                            value.Video.Fps
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Seed", value =>
                            value.Video.Seed
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("language", AlibabaProviderOptions.Language),
                new("embedding", AlibabaProviderOptions.Embedding),
                new("video", AlibabaProviderOptions.Video),
            ],
            ProviderOptionTables = [new("alibaba-provider-options")],
        };

    private static AlibabaModelEntry Entry(CatalogModel model) => (AlibabaModelEntry)model.Entry!;

    private static AlibabaVideoCapabilities? Video(CatalogModel model) =>
        Entry(model).Video?.Capabilities;
}
