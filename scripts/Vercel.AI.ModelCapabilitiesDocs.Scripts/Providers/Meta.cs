// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/meta.mjs</c>.</summary>
internal static class Meta
{
    /// <summary>Upstream <c>metaDocs</c>.</summary>
    public static ProviderDocs MetaDocs { get; } =
        new(
            "docs/articles/models/meta.md",
            [
                .. MetaModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "meta-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", value =>
                            value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Reasoning", value =>
                            value.Reasoning.Support
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>(
                            "Reasoning Efforts",
                            value => value.Reasoning.Efforts,
                            CapabilityColumn.Join
                        ),
                    ]
                ),
                new(
                    "meta-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            value => value.Sizes ?? (object?)value.SizesDescription,
                            Sizes
                        ),
                        CapabilityColumn.Of<ImageCapabilities>("Image Editing", value =>
                            value.FileInput
                        ),
                        CapabilityColumn.Of<ImageCapabilities>("Mask Input", value =>
                            value.MaskInput
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Max Images Per Call",
                            value => value.MaxImagesPerCall,
                            NotDeclared
                        ),
                    ]
                ),
                new(
                    "meta-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("First Frame", value =>
                            value.Inputs.FirstFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Last Frame", value =>
                            value.Inputs.LastFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Images", value =>
                            value.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Video", value =>
                            value.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Audio", value =>
                            value.GenerateAudio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Aspect Ratio", value =>
                            value.AspectRatio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Resolution", value =>
                            value.Resolution
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Duration", value => value.Duration),
                        CapabilityColumn.Of<VideoCapabilities>("FPS", value => value.Fps),
                        CapabilityColumn.Of<VideoCapabilities>("Seed", value => value.Seed),
                    ]
                ),
                new(
                    "meta-realtime",
                    model => model.Capabilities?.Realtime,
                    [
                        CapabilityColumn.Of<RealtimeCapabilities>(
                            "Conversation",
                            value => value.Conversation,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<RealtimeCapabilities>(
                            "Transports",
                            value => value.Transports,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<RealtimeCapabilities>(
                            "Connections",
                            value => value.Connections,
                            CapabilityColumn.Join
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("language", MetaProviderOptions.Language),
                new("image", MetaProviderOptions.Image),
                new("video", MetaProviderOptions.Video),
                new("realtime", MetaProviderOptions.Realtime),
            ],
            ProviderOptionTables = [new("meta-provider-options")],
        };

    // Upstream `v => (Array.isArray(v) ? v.join(', ') : v.description)`.
    private static string Sizes(object? value) =>
        value is string description ? description : CapabilityColumn.Join(value);

    // Upstream `v => v ?? 'Not declared'`.
    private static string NotDeclared(object? value) =>
        value is null ? "Not declared" : CapabilityColumn.Text(value);
}
