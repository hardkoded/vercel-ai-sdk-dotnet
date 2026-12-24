// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Parallel;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/parallel.mjs</c>.</summary>
internal static class Parallel
{
    /// <summary>Upstream <c>parallelDocs</c>.</summary>
    public static ProviderDocs ParallelDocs { get; } =
        new(
            "docs/articles/models/parallel.md",
            [
                .. ParallelModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "parallel-decision",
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
            ProviderOptions = [new("decision", ParallelProviderOptions.Decision)],
            ProviderOptionTables = [new("parallel-provider-options")],
        };
}
