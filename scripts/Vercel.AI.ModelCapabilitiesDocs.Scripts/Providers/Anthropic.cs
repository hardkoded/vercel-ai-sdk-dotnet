// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>
/// The inline entry of upstream <c>providers</c> in <c>model-capabilities-docs/providers.mjs</c> whose catalog is
/// <c>anthropicModelCatalog</c>.
/// </summary>
internal static class Anthropic
{
    /// <summary>The <c>anthropicModelCatalog</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs AnthropicDocs { get; } =
        new(
            "docs/articles/models/anthropic.md",
            [
                .. AnthropicModelCatalog.LanguageModelEntries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "anthropic-language",
                    model => Entry(model).Capabilities,
                    [
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Computer Use", value =>
                            value.Tools.ComputerUse
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Web Search", value =>
                            value.Tools.WebSearch
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Tool Search", value =>
                            value.Tools.ToolSearch
                        ),
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>("Compaction", value =>
                            value.Compaction
                        ),
                    ]
                ),
            ]
        );

    private static AnthropicLanguageModelEntry Entry(CatalogModel model) =>
        (AnthropicLanguageModelEntry)model.Entry!;
}
