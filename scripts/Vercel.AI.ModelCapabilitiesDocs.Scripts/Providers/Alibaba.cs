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
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>("JSON Schema", value =>
                            value.StructuredOutput.JsonSchema
                        ),
                        CapabilityColumn.Of<AlibabaLanguageCapabilities>(
                            "Preserved Thinking",
                            value => value.Reasoning.Preserved
                        ),
                    ]
                ),
                new(
                    "alibaba-video-all",
                    Video,
                    [
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Text Input", value =>
                            value.Inputs.Text
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("First Frame", value =>
                            value.Inputs.FirstFrame
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Last Frame", value =>
                            value.Inputs.LastFrame
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Reference Images", value =>
                            value.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Reference Video", value =>
                            value.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Audio", value =>
                            value.GenerateAudio
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Aspect Ratio", value =>
                            value.AspectRatio
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Resolution", value =>
                            value.Resolution
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Duration", value =>
                            value.Duration
                        ),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("FPS", value => value.Fps),
                        CapabilityColumn.Of<AlibabaVideoCapabilities>("Seed", value => value.Seed),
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
