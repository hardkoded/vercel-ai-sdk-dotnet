// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cerebras;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>cerebras</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Cerebras
{
    /// <summary>The <c>cerebras-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs CerebrasDocs { get; } =
        new(
            "docs/articles/models/cerebras.md",
            [
                .. CerebrasModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    new ModelCapabilities { Language = pair.Value.Language }
                )),
            ],
            [
                new(
                    "cerebras-language",
                    model => model.Capabilities?.Language,
                    [
                        .. CapabilityColumn.Language,
                        CapabilityColumn.Of<LanguageCapabilities>("Reasoning", value =>
                            value.Reasoning.Support
                        ),
                    ]
                ),
            ]
        );
}
