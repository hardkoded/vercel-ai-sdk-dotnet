// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mistral;

/// <summary>
/// Result of <see cref="MistralModelCapabilitiesLookup.Get"/>: the shared metadata plus the model's availability.
/// </summary>
public sealed class MistralModelCapabilitiesResult : ModelCapabilitiesResult
{
    /// <summary>Creates the result.</summary>
    public MistralModelCapabilitiesResult(
        ModelCapabilitiesResult metadata,
        MistralModelAvailability availability
    )
        : base(metadata.Provider, metadata.ModelId, metadata.Endpoints)
    {
        Availability = availability;
    }

    /// <summary>Upstream <c>availability</c>: whether the model is active or deprecated, and why.</summary>
    public MistralModelAvailability Availability { get; }
}

/// <summary>Public model capability lookup. Upstream <c>mistralModelCapabilities</c>.</summary>
public static class MistralModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = MistralProviderOptions.Language,
        Embedding = MistralProviderOptions.Embedding,
        Transcription = MistralProviderOptions.Transcription,
        Speech = MistralProviderOptions.Speech,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>
    /// Looks up endpoint-specific metadata for a catalog model. Language models also expose a <c>conversation</c>
    /// endpoint. Returns null for an unlisted id.
    /// </summary>
    public static MistralModelCapabilitiesResult? Get(string modelId)
    {
        if (!MistralModelCatalog.Entries.TryGetValue(modelId, out var catalogEntry))
        {
            return null;
        }

        var entry = new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = catalogEntry.Language is { } language
                    ? ToLanguageCapabilities(language.Language, conversation: false)
                    : null,
                Transcription = catalogEntry.Transcription?.Transcription is { } transcription
                    ? ToTranscriptionCapabilities(transcription)
                    : null,
                Speech = catalogEntry.Speech?.Speech is { } speech
                    ? new SpeechCapabilities { Instructions = speech.Instructions }
                    : null,
                Embedding = catalogEntry.Embedding?.Embedding,
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = catalogEntry.Language?.ProviderOptions,
                Transcription = catalogEntry.Transcription?.ProviderOptions,
                Speech = catalogEntry.Speech?.ProviderOptions,
                Embedding = catalogEntry.Embedding?.ProviderOptions,
            },
        };
        var metadata = GetModelCapabilities.Invoke(
            "mistral",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions,
            s_endpoints
        );
        if (metadata is null)
        {
            return null;
        }

        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        foreach (var pair in metadata.Endpoints)
        {
            endpoints[pair.Key] = pair.Value;
        }
        if (
            catalogEntry.Language is { } languageEntry
            && metadata.Endpoints.TryGetValue("chat", out var chat)
        )
        {
            endpoints["conversation"] = new ModelEndpointCapabilities(
                "language",
                new ModelCapabilities
                {
                    Language = ToLanguageCapabilities(languageEntry.Language, conversation: true),
                },
                chat.ProviderOptions
            );
        }

        return new MistralModelCapabilitiesResult(
            new ModelCapabilitiesResult(metadata.Provider, metadata.ModelId, endpoints),
            catalogEntry.Availability
        );
    }

    // The conversation endpoint shares the model's capabilities, overriding reasoning and tools.
    private static LanguageCapabilities ToLanguageCapabilities(
        MistralLanguageCapabilities source,
        bool conversation
    )
    {
        var reasoning = conversation ? source.Endpoints.Conversation.Reasoning : source.Reasoning;
        return new LanguageCapabilities
        {
            Inputs = source.Inputs,
            ObjectGeneration = source.ObjectGeneration,
            Tools = conversation ? source.Endpoints.Conversation.Tools : source.Tools,
            Reasoning = new LanguageReasoningCapabilities
            {
                Support = ModelCapability.From(reasoning.Support),
                Efforts = reasoning.Efforts,
            },
            Sampling = source.Sampling,
        };
    }

    private static TranscriptionCapabilities ToTranscriptionCapabilities(
        MistralTranscriptionCapabilities source
    ) =>
        new()
        {
            Transcription = source.Transcription,
            Streaming = source.Streaming,
            Duration = source.Duration,
            Segments = source.Segments,
            Language = source.Language,
        };
}
