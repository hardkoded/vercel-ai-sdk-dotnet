// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/deepgram.mjs</c>.</summary>
internal static class Deepgram
{
    /// <summary>Upstream <c>deepgramDocs</c>.</summary>
    public static ProviderDocs DeepgramDocs { get; } =
        new(
            "docs/articles/models/deepgram.md",
            [
                .. DeepgramModelCatalog.DeepgramSpeechModelIds.Select(id => new CatalogModel(
                    id,
                    new ModelCapabilities
                    {
                        Speech = DeepgramModelCatalog.GetDeepgramSpeechModelEntry(id).Capabilities,
                    }
                )),
                .. DeepgramModelCatalog.DeepgramTranscriptionModelIds.Select(id => new CatalogModel(
                    id,
                    new ModelCapabilities
                    {
                        Transcription = DeepgramModelCatalog
                            .GetDeepgramTranscriptionModelEntry(id)
                            .Capabilities,
                    }
                )),
            ],
            [
                new(
                    "deepgram-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
                new(
                    "deepgram-transcription",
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
            ]
        )
        {
            ProviderOptions =
            [
                new("speech", DeepgramProviderOptions.Speech),
                new("transcription", DeepgramProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("deepgram-provider-options")],
        };
}
