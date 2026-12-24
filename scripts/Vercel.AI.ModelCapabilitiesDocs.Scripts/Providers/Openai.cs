// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>
/// The inline entry of upstream <c>providers</c> in <c>model-capabilities-docs/providers.mjs</c> whose catalog is
/// <c>openaiModelCatalog</c>.
/// </summary>
internal static class Openai
{
    /// <summary>The <c>openaiModelCatalog</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs OpenaiDocs { get; } =
        new(
            "docs/articles/models/openai.md",
            [
                .. OpenAIModelCatalog.Catalog.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "openai-language",
                    model => Language(model),
                    [
                        CapabilityColumn.Of<LanguageSection>("Image Input", value =>
                            value.Capabilities.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageSection>("Audio Input", value =>
                            value.Entry.AudioInput
                        ),
                        CapabilityColumn.Of<LanguageSection>("Video Input", value =>
                            value.Entry.VideoInput
                        ),
                        CapabilityColumn.Of<LanguageSection>("Object Generation", value =>
                            value.Capabilities.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageSection>("Tool Usage", value =>
                            value.Capabilities.Tools.Usage
                        ),
                    ]
                ),
                new(
                    "openai-language-request",
                    model => Language(model),
                    [
                        CapabilityColumn.Of<LanguageSection>("Reasoning", value =>
                            value.Capabilities.Reasoning.Support
                        ),
                        CapabilityColumn.Of<LanguageSection>(
                            "Reasoning Efforts",
                            value => value.Capabilities.Reasoning.Efforts,
                            value =>
                                value is null ? "Not declared" : CapabilityColumn.CodeList(value)
                        ),
                        CapabilityColumn.Of<LanguageSection>(
                            "Temperature",
                            value => value.Capabilities.Sampling.Temperature,
                            CapabilityColumn.OptionalSupport
                        ),
                        CapabilityColumn.Of<LanguageSection>(
                            "Top P",
                            value => value.Capabilities.Sampling.TopP,
                            CapabilityColumn.OptionalSupport
                        ),
                    ]
                ),
                new(
                    "openai-realtime",
                    model => Entry(model).Realtime?.Capabilities,
                    [
                        CapabilityColumn.Of<RealtimeCapabilities>(
                            "Conversation",
                            value => value.Conversation,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<RealtimeCapabilities>(
                            "Transports",
                            value => value.Transports,
                            CapabilityColumn.Join
                        ),
                    ]
                ),
                new(
                    "openai-embedding",
                    model => Entry(model).Embedding,
                    [
                        CapabilityColumn.Of<EmbeddingCapabilities>(
                            "Default Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<EmbeddingCapabilities>("Custom Dimensions", value =>
                            value.CustomDimensions
                        ),
                    ]
                ),
                new(
                    "openai-image",
                    model => Entry(model).Image,
                    [
                        CapabilityColumn.Of<OpenAIImageCapabilities>(
                            "Generation Formats",
                            value => value.OutputFormats,
                            CapabilityColumn.Join
                        ),
                        CapabilityColumn.Of<OpenAIImageCapabilities>("Complexity", value =>
                            value.Complexity
                        ),
                        CapabilityColumn.Of<OpenAIImageCapabilities>(
                            "Sizes",
                            value => (object?)value.SizesDescription ?? value.Sizes,
                            CapabilityColumn.ListOrDescription
                        ),
                    ]
                ),
                new(
                    "openai-transcription",
                    model => Entry(model).Transcription,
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
                    "openai-speech-translation",
                    model => Entry(model).SpeechTranslation,
                    [
                        CapabilityColumn.Of<SpeechTranslationCapabilities>(
                            "Translated Audio",
                            value => value.TranslatedAudio
                        ),
                        CapabilityColumn.Of<SpeechTranslationCapabilities>(
                            "Translated Text",
                            value => value.TranslatedText
                        ),
                        CapabilityColumn.Of<SpeechTranslationCapabilities>(
                            "Source Transcript",
                            value => value.SourceTranscript
                        ),
                    ]
                ),
                new(
                    "openai-speech",
                    model => Entry(model).Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
            ]
        );

    private static OpenAIModelEntry Entry(CatalogModel model) => (OpenAIModelEntry)model.Entry!;

    private static LanguageSection? Language(CatalogModel model) =>
        Entry(model).Language is { } entry
            ? new(
                entry,
                OpenAIModelCapabilitiesLookup.CreateLanguageCapabilities(entry, responses: true)
            )
            : null;

    /// <summary>
    /// Upstream <c>capabilities.language</c>. Audio and video input come from the entry, because the endpoint view
    /// replaces their conditions.
    /// </summary>
    private sealed record LanguageSection(
        OpenAILanguageModelEntry Entry,
        OpenAILanguageCapabilities Capabilities
    );
}
