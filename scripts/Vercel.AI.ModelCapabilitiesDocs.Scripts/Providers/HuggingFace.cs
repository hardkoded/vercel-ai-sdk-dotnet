// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.HuggingFace;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/huggingface.mjs</c>.</summary>
internal static class HuggingFace
{
    /// <summary>Upstream <c>huggingfaceDocs</c>.</summary>
    public static ProviderDocs HuggingFaceDocs { get; } =
        new(
            "docs/articles/models/hugging-face.md",
            CatalogModel.From(HuggingFaceModelCatalog.Entries),
            [
                new(
                    "huggingface-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", x =>
                            x.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", x =>
                            x.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", x => x.Tools.Usage),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", x =>
                            x.Tools.Streaming
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions = [new("language", HuggingFaceProviderOptions.Language)],
            ProviderOptionTables = [new("huggingface-provider-options")],
        };
}
