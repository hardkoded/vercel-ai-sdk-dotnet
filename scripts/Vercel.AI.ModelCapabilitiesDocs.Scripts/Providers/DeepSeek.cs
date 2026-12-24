// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.DeepSeek;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>deepseek</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class DeepSeek
{
    /// <summary>The <c>deepseek-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs DeepSeekDocs { get; } =
        new(
            "docs/articles/models/deepseek.md",
            [
                .. DeepSeekModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    new ModelCapabilities { Language = pair.Value.Language }
                )),
            ],
            [
                new(
                    "deepseek-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<DeepSeekLanguageCapabilities>(
                            "Text Generation",
                            value => value.TextGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", value =>
                            value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                    ]
                ),
            ]
        );
}
