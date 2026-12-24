// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Moonshot;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/moonshotai.mjs</c>.</summary>
internal static class Moonshotai
{
    /// <summary>Upstream <c>moonshotaiDocs</c>.</summary>
    public static ProviderDocs MoonshotaiDocs { get; } =
        new(
            "docs/articles/models/moonshot.md",
            Models(MoonshotModelCatalog.Entries),
            [
                new(
                    "moonshotai-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<MoonshotLanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<MoonshotLanguageCapabilities>("Video Input", value =>
                            value.Inputs.Video
                        ),
                        CapabilityColumn.Of<MoonshotLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<MoonshotLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<MoonshotLanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions = [new("language", MoonshotProviderOptions.Language)],
            ProviderOptionTables = [new("moonshotai-provider-options")],
        };

    private static List<CatalogModel> Models(
        IEnumerable<KeyValuePair<string, ModelEntry<object>>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
