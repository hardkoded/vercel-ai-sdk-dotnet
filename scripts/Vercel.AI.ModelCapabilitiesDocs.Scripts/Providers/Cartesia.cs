// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cartesia;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/cartesia.mjs</c>.</summary>
internal static class Cartesia
{
    /// <summary>Upstream <c>cartesiaDocs</c>.</summary>
    public static ProviderDocs CartesiaDocs { get; } =
        new(
            "docs/articles/models/cartesia.md",
            [
                .. CartesiaModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "cartesia-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
                new(
                    "cartesia-transcription",
                    model => model.Capabilities?.Transcription,
                    [
                        CapabilityColumn.Of<TranscriptionCapabilities>("Transcription", value =>
                            value.Transcription
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Streaming", value =>
                            value.Streaming
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Duration", value =>
                            value.Duration
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Segments", value =>
                            value.Segments
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Language", value =>
                            value.Language
                        ),
                    ]
                ),
                new(
                    "cartesia-realtime",
                    model => model.Capabilities?.Realtime,
                    [
                        CapabilityColumn.Of<CartesiaRealtimeCapabilities>(
                            "Streaming Transcription",
                            value => value.Transcription
                        ),
                        CapabilityColumn.Of<CartesiaRealtimeCapabilities>("Turn Detection", value =>
                            value.TurnDetection
                        ),
                    ]
                ),
                new(
                    "cartesia-streaming-transcription",
                    model => model.Capabilities?.Realtime,
                    [
                        CapabilityColumn.Of<CartesiaRealtimeCapabilities>(
                            "Streaming Transcription",
                            value => value.Transcription
                        ),
                        CapabilityColumn.Of<CartesiaRealtimeCapabilities>("Turn Detection", value =>
                            value.TurnDetection
                        ),
                        CapabilityColumn.Of<CartesiaRealtimeCapabilities>("Keyterms", value =>
                            value.Keyterms
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("speech", CartesiaProviderOptions.Speech),
                new("transcription", CartesiaProviderOptions.Transcription),
                new("realtime", CartesiaProviderOptions.Realtime),
            ],
            ProviderOptionTables = [new("cartesia-provider-options")],
        };
}
