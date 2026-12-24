// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Groq;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>groq</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Groq
{
    /// <summary>The <c>groq-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs GroqDocs { get; } =
        new(
            "docs/articles/models/groq.md",
            [
                .. GroqModelCatalog.LanguageModelEntries.Select(pair => new CatalogModel(
                    pair.Key,
                    new ModelCapabilities { Language = pair.Value.Capabilities }
                )),
                .. GroqModelCatalog.DeclaredTranscriptionModelIds.Select(id => new CatalogModel(
                    id,
                    new ModelCapabilities
                    {
                        Transcription = GroqModelCatalog
                            .GetGroqTranscriptionModelEntry(id)
                            .Capabilities,
                    }
                )),
            ],
            [
                new(
                    "groq-language",
                    model => model.Capabilities?.Language,
                    [
                        .. CapabilityColumn.Language,
                        CapabilityColumn.Of<GroqLanguageCapabilities>("Browser Search", value =>
                            value.Tools.BrowserSearch
                        ),
                    ]
                ),
                new(
                    "groq-transcription",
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
        );
}
