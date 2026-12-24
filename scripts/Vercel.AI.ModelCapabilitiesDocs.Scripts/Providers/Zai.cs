// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Zai;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/zai.mjs</c>.</summary>
internal static class Zai
{
    /// <summary>Upstream <c>zaiDocs</c>.</summary>
    public static ProviderDocs ZaiDocs { get; } =
        new(
            "docs/articles/models/z-ai.md",
            Models(ZaiModelCatalog.Entries),
            [
                new(
                    "zai-language",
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
            ]
        )
        {
            ProviderOptions = [new("language", ZaiProviderOptions.Language)],
            ProviderOptionTables = [new("zai-provider-options")],
        };

    private static List<CatalogModel> Models(
        IEnumerable<KeyValuePair<string, ModelEntry<object>>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
