// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Liquid;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/liquid.mjs</c>.</summary>
internal static class Liquid
{
    /// <summary>Upstream <c>liquidDocs</c>.</summary>
    public static ProviderDocs LiquidDocs { get; } =
        new(
            "docs/articles/models/liquid.md",
            [
                .. LiquidModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "liquid-decision",
                    model => model.Capabilities?.Decision,
                    [
                        CapabilityColumn.Of<DecisionCapabilities>("Boolean", value =>
                            value.QuestionTypes.Boolean
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Choice", value =>
                            value.QuestionTypes.Choice
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Score", value =>
                            value.QuestionTypes.Score
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Box", value =>
                            value.QuestionTypes.Box
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Reasoning", value =>
                            value.Reasoning
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Max Output Tokens", value =>
                            value.MaxOutputTokens
                        ),
                    ]
                ),
            ]
        );
}
