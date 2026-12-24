// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Azure;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/azure.mjs</c>.</summary>
internal static class Azure
{
    /// <summary>Upstream <c>azureDocs</c>.</summary>
    public static ProviderDocs AzureDocs { get; } =
        new(
            "docs/articles/models/azure-openai.md",
            [
                .. AzureDeploymentModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value
                )),
            ],
            [
                new(
                    "azure-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            image => image.SizesDescription ?? string.Join(", ", image.Sizes!),
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "azure-transcription",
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
                    "azure-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", AzureProviderOptions.Image),
                new("speech", AzureProviderOptions.Speech),
                new("transcription", AzureProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("azure-provider-options")],
        };
}
