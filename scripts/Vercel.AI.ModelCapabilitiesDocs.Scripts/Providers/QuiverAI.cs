// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.QuiverAI;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/quiverai.mjs</c>.</summary>
internal static class QuiverAI
{
    /// <summary>Upstream <c>quiveraiDocs</c>.</summary>
    public static ProviderDocs QuiveraiDocs { get; } =
        new(
            "docs/articles/models/quiverai.md",
            Models(),
            [
                new(
                    "quiverai-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", c =>
                            c.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", c => c.Tools.Usage),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", c =>
                            c.Tools.Streaming
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Reasoning", c =>
                            c.Reasoning.Support
                        ),
                    ]
                ),
                new(
                    "quiverai-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<QuiverAIImageCapabilities>("Image Input", c =>
                            c.FileInput
                        ),
                        CapabilityColumn.Of<QuiverAIImageCapabilities>("Mask Input", c =>
                            c.MaskInput
                        ),
                        CapabilityColumn.Of<QuiverAIImageCapabilities>("Animation", c =>
                            c.Animation
                        ),
                        CapabilityColumn.Of<QuiverAIImageCapabilities>("SVG Editing", c =>
                            c.Editing
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("language", QuiverAIProviderOptions.Language),
                new("image", QuiverAIProviderOptions.Image),
            ],
            ProviderOptionTables = [new("quiverai-provider-options")],
        };

    // Upstream quiveraiModelCatalog: the language ids first, then the image ids that are not language ids.
    private static List<CatalogModel> Models() =>
        [
            .. QuiverAIModelCatalog
                .LanguageModelIds.Union(QuiverAIModelCatalog.ImageModelIds)
                .Select(id => new CatalogModel(
                    id,
                    new ModelCapabilities
                    {
                        Language = QuiverAIModelCatalog.LanguageModelIds.Contains(id)
                            ? QuiverAIModelCatalog.GetQuiverAILanguageModelEntry(id).Capabilities
                            : null,
                        Image = QuiverAIModelCatalog.ImageModelIds.Contains(id)
                            ? QuiverAIModelCatalog.GetQuiverAIImageModelEntry(id).Capabilities
                            : null,
                    }
                )),
        ];
}
