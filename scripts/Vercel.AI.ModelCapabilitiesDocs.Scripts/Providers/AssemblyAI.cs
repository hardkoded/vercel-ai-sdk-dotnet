// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AssemblyAI;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/assemblyai.mjs</c>.</summary>
internal static class AssemblyAI
{
    /// <summary>Upstream <c>assemblyaiDocs</c>.</summary>
    public static ProviderDocs AssemblyaiDocs { get; } =
        new(
            "docs/articles/models/assemblyai.md",
            [
                .. AssemblyAIModelCatalog.AssemblyaiModelCatalog.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "assemblyai-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
                new(
                    "assemblyai-transcription",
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
                new("speech", AssemblyAIProviderOptions.Speech),
                new("transcription", AssemblyAIProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("assemblyai-provider-options")],
        };
}
