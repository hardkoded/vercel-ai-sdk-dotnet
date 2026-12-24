// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Hume;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/hume.mjs</c>.</summary>
internal static class Hume
{
    /// <summary>Upstream <c>humeDocs</c>.</summary>
    public static ProviderDocs HumeDocs { get; } =
        new(
            "docs/articles/models/hume.md",
            [
                .. HumeModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "hume-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<HumeSpeechCapabilities>("Instructions", c =>
                            c.Instructions
                        ),
                        CapabilityColumn.Of<HumeSpeechCapabilities>("Speed", c => c.Speed),
                        CapabilityColumn.Of<HumeSpeechCapabilities>(
                            "Output Formats",
                            c => c.OutputFormats,
                            CapabilityColumn.Join
                        ),
                    ]
                )
                {
                    FormatModelId = id => id.Length == 0 ? "default" : id,
                },
            ]
        )
        {
            ProviderOptions = [new("speech", HumeProviderOptions.Speech)],
            ProviderOptionTables = [new("hume-provider-options")],
        };
}
