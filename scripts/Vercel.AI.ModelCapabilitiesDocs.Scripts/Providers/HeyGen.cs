// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.HeyGen;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/heygen.mjs</c>.</summary>
internal static class HeyGen
{
    /// <summary>Upstream <c>heygenDocs</c>.</summary>
    public static ProviderDocs HeyGenDocs { get; } =
        new(
            "docs/articles/models/heygen.md",
            [
                .. HeyGenModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "heygen-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("First Frame", value =>
                            value.Inputs.FirstFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Last Frame", value =>
                            value.Inputs.LastFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Images", value =>
                            value.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Video", value =>
                            value.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Audio", value =>
                            value.GenerateAudio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Aspect Ratio", value =>
                            value.AspectRatio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Resolution", value =>
                            value.Resolution
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Duration", value => value.Duration),
                        CapabilityColumn.Of<VideoCapabilities>("FPS", value => value.Fps),
                        CapabilityColumn.Of<VideoCapabilities>("Seed", value => value.Seed),
                    ]
                ),
                new(
                    "heygen-decision",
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
            ProviderOptions = [new("video", HeyGenProviderOptions.Video)],
            ProviderOptionTables = [new("heygen-provider-options")],
        };
}
