// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tencent;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/tencent.mjs</c>.</summary>
internal static class Tencent
{
    /// <summary>Upstream <c>tencentDocs</c>.</summary>
    public static ProviderDocs TencentDocs { get; } =
        new(
            "docs/articles/models/tencent-cloud.md",
            [
                .. TencentModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "tencent-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<TencentLanguageCapabilities>("Chat Completions", c =>
                            c.ChatCompletions
                        ),
                    ]
                ),
                new(
                    "tencent-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Text Input", c => c.Inputs.Text),
                        CapabilityColumn.Of<VideoCapabilities>("Image Input", c => c.Inputs.Image),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Image", c =>
                            c.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Video", c =>
                            c.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Audio Generation", c =>
                            c.GenerateAudio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Seed", c => c.Seed),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("language", TencentProviderOptions.Language),
                new("video", TencentProviderOptions.Video),
            ],
            ProviderOptionTables = [new("tencent-provider-options")],
        };
}
