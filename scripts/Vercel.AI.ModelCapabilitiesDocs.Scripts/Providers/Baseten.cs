// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Baseten;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/baseten.mjs</c>.</summary>
internal static class Baseten
{
    /// <summary>Upstream <c>basetenDocs</c>.</summary>
    public static ProviderDocs BasetenDocs { get; } =
        new(
            "docs/articles/models/baseten.md",
            CatalogModel.From(BasetenModelCatalog.Entries),
            [
                new(
                    "baseten-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", x =>
                            x.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", x =>
                            x.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", x => x.Tools.Usage),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", x =>
                            x.Tools.Streaming
                        ),
                        CapabilityColumn.Of<BasetenLanguageCapabilities>("JSON Schema", x =>
                            x.StructuredOutput.JsonSchema
                        ),
                    ]
                ),
                new(
                    "baseten-decision",
                    model => model.Capabilities?.Decision,
                    [
                        CapabilityColumn.Of<DecisionCapabilities>("Boolean", x =>
                            x.QuestionTypes.Boolean
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Choice", x =>
                            x.QuestionTypes.Choice
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Score", x =>
                            x.QuestionTypes.Score
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Box", x => x.QuestionTypes.Box),
                        CapabilityColumn.Of<DecisionCapabilities>("Image Input", x =>
                            x.Inputs.Image
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Reasoning", x => x.Reasoning),
                        CapabilityColumn.Of<DecisionCapabilities>("Max Output Tokens", x =>
                            x.MaxOutputTokens
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("language", BasetenProviderOptions.Language),
                new("embedding", BasetenProviderOptions.Embedding),
            ],
            ProviderOptionTables = [new("baseten-provider-options")],
        };
}
