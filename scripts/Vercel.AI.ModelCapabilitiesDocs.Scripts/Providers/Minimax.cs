// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.MiniMax;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/minimax.mjs</c>.</summary>
internal static class Minimax
{
    /// <summary>Upstream <c>minimaxDocs</c>.</summary>
    public static ProviderDocs MinimaxDocs { get; } =
        new(
            "docs/articles/models/minimax.md",
            Models(MiniMaxModelCatalog.Entries),
            [
                new(
                    "minimax-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", language =>
                            language.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", language =>
                            language.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", language =>
                            language.Tools.Usage
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", language =>
                            language.Tools.Streaming
                        ),
                    ]
                ),
                new(
                    "minimax-video",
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
            ]
        )
        {
            ProviderOptions =
            [
                new("image", MiniMaxProviderOptions.Image),
                new("language", MiniMaxProviderOptions.Language),
                new("video", MiniMaxProviderOptions.Video),
            ],
            ProviderOptionTables = [new("minimax-provider-options")],
        };

    private static List<CatalogModel> Models(
        IEnumerable<KeyValuePair<string, ModelEntry<object>>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
