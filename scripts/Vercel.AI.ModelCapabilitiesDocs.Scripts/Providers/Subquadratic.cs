// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Subquadratic;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/subquadratic.mjs</c>.</summary>
internal static class Subquadratic
{
    /// <summary>Upstream <c>subquadraticDocs</c>.</summary>
    public static ProviderDocs SubquadraticDocs { get; } =
        new(
            "docs/articles/models/subquadratic.md",
            [
                .. SubquadraticModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "subquadratic-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "Image Input",
                            value => value.Inputs.Image
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "Tool Streaming",
                            value => value.Tools.Streaming
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "JSON Schema",
                            value => value.StructuredOutput.JsonSchema
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>("Reasoning", value =>
                            value.Reasoning.Support
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "Reasoning Efforts",
                            value => value.Reasoning.Efforts,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<SubquadraticLanguageCapabilities>(
                            "Temperature",
                            value => value.Sampling.Temperature
                        ),
                    ]
                ),
                new(
                    "subquadratic-decision",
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
        )
        {
            ProviderOptions = [new("language", SubquadraticModelCatalog.ProviderOptions.Language!)],
            ProviderOptionTables = [new("subquadratic-provider-options")],
        };
}
