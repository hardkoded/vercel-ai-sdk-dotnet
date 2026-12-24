// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gladia;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/gladia.mjs</c>.</summary>
internal static class Gladia
{
    /// <summary>Upstream <c>gladiaDocs</c>.</summary>
    public static ProviderDocs GladiaDocs { get; } =
        new(
            "docs/articles/models/gladia.md",
            [
                .. GladiaModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "gladia-transcription",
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
            ProviderOptions = [new("transcription", GladiaProviderOptions.Transcription)],
            ProviderOptionTables = [new("gladia-provider-options")],
        };
}
