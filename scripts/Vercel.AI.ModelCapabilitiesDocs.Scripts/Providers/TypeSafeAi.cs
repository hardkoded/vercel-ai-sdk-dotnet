// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.TypeSafeAi;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/typesafe-ai.mjs</c>.</summary>
internal static class TypeSafeAi
{
    /// <summary>Upstream <c>typeSafeAiDocs</c>.</summary>
    public static ProviderDocs TypeSafeAiDocs { get; } =
        new(
            "docs/articles/models/typesafe.md",
            [
                .. TypeSafeAiModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "typesafe-ai-models",
                    model => model.Capabilities?.Decision,
                    [
                        CapabilityColumn.Of<DecisionCapabilities>(
                            "Description",
                            c => c.Description,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "typesafe-ai-decision",
                    model => model.Capabilities?.Decision,
                    [
                        CapabilityColumn.Of<DecisionCapabilities>("Boolean", c =>
                            c.QuestionTypes.Boolean
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Choice", c =>
                            c.QuestionTypes.Choice
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Score", c =>
                            c.QuestionTypes.Score
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Box", c => c.QuestionTypes.Box),
                        CapabilityColumn.Of<DecisionCapabilities>("Image Input", c =>
                            c.Inputs.Image
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Reasoning", c => c.Reasoning),
                        CapabilityColumn.Of<DecisionCapabilities>("Max Output Tokens", c =>
                            c.MaxOutputTokens
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions = [new("decision", TypeSafeAiProviderOptions.Decision)],
            ProviderOptionTables = [new("typesafe-ai-provider-options")],
        };
}
