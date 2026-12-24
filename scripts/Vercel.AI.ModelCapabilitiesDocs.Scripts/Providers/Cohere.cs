// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>cohere</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Cohere
{
    /// <summary>The <c>cohere-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs CohereDocs { get; } =
        new(
            "docs/articles/models/cohere.md",
            CatalogModel.From(CohereModelCatalog.Entries),
            [
                new(
                    "cohere-language",
                    model => model.Capabilities?.Language,
                    CapabilityColumn.Language
                ),
                new(
                    "cohere-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<CohereEmbeddingCapabilities>(
                            "Default Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<CohereEmbeddingCapabilities>(
                            "Supported Dimensions",
                            value => value.Dimensions,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<CohereEmbeddingCapabilities>(
                            "Custom Dimensions",
                            value => value.CustomDimensions
                        ),
                        CapabilityColumn.Of<CohereEmbeddingCapabilities>("Image Input", value =>
                            value.ImageInput
                        ),
                    ]
                ),
                new(
                    "cohere-reranking",
                    model => model.Capabilities?.Reranking,
                    [
                        CapabilityColumn.Of<CohereRerankingCapabilities>("Text Documents", value =>
                            value.Documents.Text
                        ),
                        CapabilityColumn.Of<CohereRerankingCapabilities>(
                            "Object Documents",
                            value => value.Documents.Object
                        ),
                        CapabilityColumn.Of<CohereRerankingCapabilities>("Top N", value =>
                            value.TopN
                        ),
                        CapabilityColumn.Of<CohereRerankingCapabilities>("Relevant Spans", value =>
                            value.RelevantSpans
                        ),
                    ]
                ),
                new(
                    "cohere-transcription",
                    model => model.Capabilities?.Transcription,
                    [
                        CapabilityColumn.Of<CohereTranscriptionCapabilities>("Duration", value =>
                            value.Duration
                        ),
                        CapabilityColumn.Of<CohereTranscriptionCapabilities>(
                            "Word Timestamps",
                            value => value.WordTimestamps
                        ),
                        CapabilityColumn.Of<CohereTranscriptionCapabilities>(
                            "Language Detection",
                            value => value.LanguageDetection
                        ),
                        CapabilityColumn.Of<CohereTranscriptionCapabilities>(
                            "Clean Transcripts",
                            value => value.CleanTranscripts
                        ),
                    ]
                ),
            ]
        );
}
