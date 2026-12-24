// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/anthropic-aws.mjs</c>.</summary>
internal static class AnthropicAws
{
    /// <summary>Upstream <c>anthropicAwsDocs</c>.</summary>
    public static ProviderDocs AnthropicAwsDocs { get; } =
        new(
            "docs/articles/models/anthropic-aws.md",
            [
                .. AnthropicModelCatalog.LanguageModelEntries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "anthropic-aws-language",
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
                        CapabilityColumn.Of<AnthropicLanguageCapabilities>(
                            "Tool Streaming",
                            value => value.Tools.Streaming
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
        )
        {
            ProviderOptions = [new("language", AnthropicProviderOptions.Language)],
            ProviderOptionTables = [new("anthropic-aws-provider-options")],
        };

    private static AnthropicLanguageModelEntry Entry(CatalogModel model) =>
        (AnthropicLanguageModelEntry)model.Entry!;
}
