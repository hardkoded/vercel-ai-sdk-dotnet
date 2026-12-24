// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Tool support of an OpenAI language endpoint. Upstream <c>tools</c> of the <c>responses</c> and <c>chat</c> endpoints.</summary>
public sealed class OpenAIToolCapabilities : LanguageToolCapabilities
{
    /// <summary>Upstream <c>withReasoning</c>: function tools can be combined with reasoning.</summary>
    public bool WithReasoning { get; init; }

    /// <summary>Upstream <c>async</c>: async tool calling. Declared on the Responses endpoint only.</summary>
    public bool? Async { get; init; }

    /// <summary>Upstream <c>videoRead</c>: the <c>video_read</c> tool. Declared on the Responses endpoint only.</summary>
    public bool? VideoRead { get; init; }
}

/// <summary>Input support of an OpenAI language endpoint. Upstream <c>inputs</c>, which OpenAI extends with <c>video</c>.</summary>
public sealed class OpenAILanguageInputCapabilities : LanguageInputCapabilities
{
    /// <summary>Upstream <c>video</c>. Video input is supported by the Responses API only.</summary>
    public ModelCapability Video { get; init; } = ModelCapability.Unknown;
}

/// <summary>Service tier support of an OpenAI language model. Upstream <c>serviceTiers</c>.</summary>
public sealed class OpenAIServiceTierCapabilities
{
    /// <summary>Upstream <c>flex</c>.</summary>
    public bool Flex { get; init; }

    /// <summary>Upstream <c>priority</c>.</summary>
    public bool Priority { get; init; }
}

/// <summary>Prompt cache support of an OpenAI language model. Upstream <c>promptCache</c>.</summary>
public sealed class OpenAIPromptCacheCapabilities
{
    /// <summary>Upstream <c>retention</c>.</summary>
    public bool Retention { get; init; }

    /// <summary>Upstream <c>options</c>.</summary>
    public ModelCapability Options { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>breakpoints</c>. <c>false</c> means the model rejects <c>prompt_cache_breakpoint</c>.</summary>
    public ModelCapability Breakpoints { get; init; } = ModelCapability.Unknown;
}

/// <summary>
/// Language capabilities of an OpenAI endpoint. The shared <see cref="LanguageCapabilities"/> section does not carry
/// everything OpenAI declares, so this class adds the service tiers, the prompt cache and the configuration updates,
/// and <see cref="Tools"/> becomes an <see cref="OpenAIToolCapabilities"/>.
/// </summary>
public sealed class OpenAILanguageCapabilities : LanguageCapabilities
{
    /// <summary>Creates the capabilities with empty sections.</summary>
    public OpenAILanguageCapabilities()
    {
        base.Tools = new OpenAIToolCapabilities();
    }

    /// <summary>Upstream <c>inputs</c>, extended with <c>video</c>.</summary>
    public new OpenAILanguageInputCapabilities Inputs
    {
        get =>
            base.Inputs as OpenAILanguageInputCapabilities
            ?? new OpenAILanguageInputCapabilities
            {
                Image = base.Inputs.Image,
                Audio = base.Inputs.Audio,
            };
        init => base.Inputs = value;
    }

    /// <summary>Upstream <c>tools</c>.</summary>
    public new OpenAIToolCapabilities Tools
    {
        get =>
            base.Tools as OpenAIToolCapabilities
            ?? new OpenAIToolCapabilities
            {
                Usage = base.Tools.Usage,
                Streaming = base.Tools.Streaming,
            };
        init => base.Tools = value;
    }

    /// <summary>Upstream <c>serviceTiers</c>.</summary>
    public OpenAIServiceTierCapabilities ServiceTiers { get; init; } = new();

    /// <summary>Upstream <c>promptCache</c>.</summary>
    public OpenAIPromptCacheCapabilities PromptCache { get; init; } = new();

    /// <summary>Upstream <c>configurationUpdates</c>. Declared on the Responses endpoint only.</summary>
    public bool? ConfigurationUpdates { get; init; }
}

/// <summary>
/// Image capabilities of an OpenAI model. Maps to <c>OpenAIImageCapabilities</c> of <c>openai-model-catalog.ts</c>.
/// </summary>
public sealed class OpenAIImageCapabilities : ImageCapabilities
{
    /// <summary>Maps to <c>outputFormats</c>: formats available for generation. Edits exclude <c>gif</c>.</summary>
    public IReadOnlyList<string>? OutputFormats { get; init; }

    /// <summary>Maps to <c>complexity</c>.</summary>
    public bool? Complexity { get; init; }
}

/// <summary>
/// Transcription capabilities of an OpenAI model. Maps to <c>OpenAITranscriptionCapabilities</c> of
/// <c>openai-model-catalog.ts</c>.
/// </summary>
public sealed class OpenAITranscriptionCapabilities : TranscriptionCapabilities
{
    /// <summary>Maps to <c>streamingKeywords</c>: the realtime session accepts <c>keywords</c>.</summary>
    public ModelCapability StreamingKeywords { get; init; } = ModelCapability.Unknown;

    /// <summary>Maps to <c>streamingPrompt</c>: the realtime session accepts a <c>prompt</c>.</summary>
    public ModelCapability StreamingPrompt { get; init; } = ModelCapability.Unknown;
}

/// <summary>Public model capability lookup. Upstream <c>openaiModelCapabilities</c>.</summary>
public static class OpenAIModelCapabilitiesLookup
{
    /// <summary>
    /// Returns endpoint-specific catalog metadata, or null for an unlisted id. Provider options are included where
    /// the catalog declares their descriptions and model support (currently the Responses API). The language section
    /// of the <c>responses</c> and <c>chat</c> endpoints is an <see cref="OpenAILanguageCapabilities"/>.
    /// </summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (modelId is null || OpenAIModelCatalog.FindModelEntry(modelId) is not { } entry)
        {
            return null;
        }

        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        var declared = OpenAIModelCatalog.DeclaredEndpoints(modelId);
        if (entry.Language is { } language)
        {
            if (declared.Contains("responses"))
            {
                endpoints["responses"] = new ModelEndpointCapabilities(
                    "language",
                    new ModelCapabilities
                    {
                        Language = CreateLanguageCapabilities(language, responses: true),
                    },
                    OpenAIProviderOptions.Language.ToDictionary(
                        pair => pair.Key,
                        pair => new ModelProviderOptionSupport(
                            pair.Value.Description,
                            language.ProviderOptions.TryGetValue(pair.Key, out var support)
                                ? support
                                : ModelCapability.Unknown
                        ),
                        StringComparer.Ordinal
                    )
                );
            }

            if (declared.Contains("chat"))
            {
                endpoints["chat"] = new ModelEndpointCapabilities(
                    "language",
                    new ModelCapabilities
                    {
                        Language = CreateLanguageCapabilities(language, responses: false),
                    }
                );
            }
        }

        if (entry.Embedding is { } embedding)
        {
            endpoints["embedding"] = new ModelEndpointCapabilities(
                "embedding",
                new ModelCapabilities { Embedding = embedding }
            );
        }

        if (entry.Image is { } image)
        {
            endpoints["image"] = new ModelEndpointCapabilities(
                "image",
                new ModelCapabilities { Image = image }
            );
        }

        if (entry.Transcription is { } transcription)
        {
            endpoints["transcription"] = new ModelEndpointCapabilities(
                "transcription",
                new ModelCapabilities { Transcription = transcription }
            );
        }

        if (entry.SpeechTranslation is { } speechTranslation)
        {
            endpoints["speechTranslation"] = new ModelEndpointCapabilities(
                "speechTranslation",
                new ModelCapabilities { SpeechTranslation = speechTranslation }
            );
        }

        if (entry.Speech is { } speech)
        {
            endpoints["speech"] = new ModelEndpointCapabilities(
                "speech",
                new ModelCapabilities { Speech = speech }
            );
        }

        if (entry.Decision is { } decision)
        {
            endpoints["decision"] = new ModelEndpointCapabilities(
                "decision",
                new ModelCapabilities { Decision = decision }
            );
        }

        if (entry.Realtime is { } realtime)
        {
            endpoints[realtime.Api == "live" ? "live" : "realtime"] = new ModelEndpointCapabilities(
                "realtime",
                new ModelCapabilities { Realtime = realtime.Capabilities }
            );
        }

        return new ModelCapabilitiesResult("openai", modelId, endpoints);
    }

    /// <summary>The language capabilities of one endpoint of an entry. Also read by the documentation generator.</summary>
    internal static OpenAILanguageCapabilities CreateLanguageCapabilities(
        OpenAILanguageModelEntry entry,
        bool responses
    )
    {
        var row = entry.Row;
        var documented = row.Documented ? ModelCapability.Supported : ModelCapability.Unknown;
        var usage = row.Tools is { } tools ? ModelCapability.From(tools.Usage) : documented;
        var streaming = row.Tools is { } t ? ModelCapability.From(t.Streaming) : documented;
        var reasoning = row.ReasoningEfforts is not null;
        var chatLogprobs =
            !responses && reasoning
                ? row.SamplingAtReasoningEffortNone
                    ? OpenAIModelConditions.AtReasoningEffortNone
                    : ModelCapability.Unsupported
                : row.Logprobs;

        return new OpenAILanguageCapabilities
        {
            Inputs = new OpenAILanguageInputCapabilities
            {
                Image = documented,
                Audio = ModelCapability.From(responses && entry.AudioUnderstanding),
                Video = responses
                    ? ModelCapability.From(row.VideoUnderstanding)
                    : ModelCapability.Unsupported,
            },
            ObjectGeneration = row.ObjectGeneration is { } generation
                ? ModelCapability.From(generation)
                : documented,
            Tools = new OpenAIToolCapabilities
            {
                Usage = usage,
                Streaming = streaming,
                WithReasoning =
                    usage.IsSupported
                    && reasoning
                    && (responses || row.ChatFunctionToolsWithReasoning),
                Async = responses ? row.AsyncTools : null,
                VideoRead = responses ? row.VideoUnderstanding : null,
            },
            Reasoning = new LanguageReasoningCapabilities
            {
                Support = ModelCapability.From(reasoning),
                Efforts = responses
                    ? row.ReasoningEfforts
                    : row.ReasoningEfforts?.Where(effort => effort != "max").ToArray(),
            },
            Sampling = new LanguageSamplingCapabilities
            {
                Temperature = row.Temperature,
                TopP = row.TopP,
                Logprobs = chatLogprobs,
            },
            ServiceTiers = new OpenAIServiceTierCapabilities
            {
                Flex = row.FlexProcessing,
                Priority = row.PriorityProcessing,
            },
            PromptCache = new OpenAIPromptCacheCapabilities
            {
                Retention = row.PromptCacheRetention,
                Options = ModelCapability.From(row.PromptCacheOptions),
                Breakpoints = row.PromptCacheBreakpoints,
            },
            ConfigurationUpdates = responses ? row.ConfigurationUpdates : null,
        };
    }
}
