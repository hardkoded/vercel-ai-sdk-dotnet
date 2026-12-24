// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GmiCloud;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/gmicloud.mjs</c>.</summary>
internal static class GmiCloud
{
    /// <summary>Upstream <c>gmicloudDocs</c>.</summary>
    public static ProviderDocs GmicloudDocs { get; } =
        new(
            "docs/articles/models/gmi-cloud.md",
            [
                .. GmiCloudModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "gmicloud-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", value =>
                            value.ObjectGeneration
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
        )
        {
            ProviderOptions = [new("language", GmiCloudProviderOptions.Language)],
            ProviderOptionTables = [new("gmicloud-provider-options")],
        };
}
