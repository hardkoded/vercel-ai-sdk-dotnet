// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Inworld;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/inworld.mjs</c>.</summary>
internal static class Inworld
{
    /// <summary>Upstream <c>inworldDocs</c>.</summary>
    public static ProviderDocs InworldDocs { get; } =
        new(
            "docs/articles/models/inworld.md",
            [
                .. InworldModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "inworld-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Delivery Mode", c =>
                            c.DeliveryMode
                        ),
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Temperature", c =>
                            c.Temperature
                        ),
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Steering", c => c.Steering),
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Reasoning", c =>
                            c.Reasoning
                        ),
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Custom Pronunciation", c =>
                            c.CustomPronunciation
                        ),
                        CapabilityColumn.Of<InworldSpeechCapabilities>("Instructions", c =>
                            c.Instructions
                        ),
                    ]
                ),
                new(
                    "inworld-transcription",
                    model => model.Capabilities?.Transcription,
                    [
                        CapabilityColumn.Of<TranscriptionCapabilities>("Transcription", c =>
                            c.Transcription
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Streaming", c =>
                            c.Streaming
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Duration", c => c.Duration),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Segments", c => c.Segments),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Language", c => c.Language),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("speech", InworldProviderOptions.Speech),
                new("transcription", InworldProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("inworld-provider-options")],
        };
}
