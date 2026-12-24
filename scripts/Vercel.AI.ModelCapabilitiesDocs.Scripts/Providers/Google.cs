// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>
/// The inline entry of upstream <c>providers</c> in <c>model-capabilities-docs/providers.mjs</c> whose catalog is
/// <c>googleModelCatalog</c>.
/// </summary>
internal static class Google
{
    /// <summary>The <c>googleModelCatalog</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs GoogleDocs { get; } =
        new(
            "docs/articles/models/google-generative-ai.md",
            [
                .. GoogleModelCatalog.GoogleModelCatalogEntries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "google-language",
                    model => Entry(model).Capabilities,
                    [
                        CapabilityColumn.Of<GoogleLanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<GoogleLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<GoogleLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<GoogleLanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                        CapabilityColumn.Of<GoogleLanguageCapabilities>("Google Search", value =>
                            value.Tools.GoogleSearch
                        ),
                        CapabilityColumn.Of<GoogleLanguageCapabilities>("URL Context", value =>
                            value.Tools.UrlContext
                        ),
                    ]
                ),
            ]
        );

    private static GoogleLanguageModelEntry Entry(CatalogModel model) =>
        (GoogleLanguageModelEntry)model.Entry!;
}
