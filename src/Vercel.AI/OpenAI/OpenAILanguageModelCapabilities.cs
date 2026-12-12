// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.OpenAI;

/// <summary>Request limits of an OpenAI language model, read from the language model matrix.</summary>
public sealed class OpenAILanguageModelCapabilities
{
    internal OpenAILanguageModelCapabilities(
        bool isReasoningModel,
        string systemMessageMode,
        bool supportsFlexProcessing,
        bool supportsPriorityProcessing,
        bool supportsConfigurationUpdate,
        bool supportsAsyncToolCalling,
        IReadOnlyList<string>? supportedReasoningEfforts,
        bool supportsNonReasoningParameters,
        bool supportsChatFunctionToolsWithReasoning,
        bool responsesLogprobsRequireNonReasoning,
        bool videoUnderstanding,
        bool supportsAudioUnderstanding
    )
    {
        IsReasoningModel = isReasoningModel;
        SystemMessageMode = systemMessageMode;
        SupportsFlexProcessing = supportsFlexProcessing;
        SupportsPriorityProcessing = supportsPriorityProcessing;
        SupportsConfigurationUpdate = supportsConfigurationUpdate;
        SupportsAsyncToolCalling = supportsAsyncToolCalling;
        SupportedReasoningEfforts = supportedReasoningEfforts;
        SupportsNonReasoningParameters = supportsNonReasoningParameters;
        SupportsChatFunctionToolsWithReasoning = supportsChatFunctionToolsWithReasoning;
        ResponsesLogprobsRequireNonReasoning = responsesLogprobsRequireNonReasoning;
        VideoUnderstanding = videoUnderstanding;
        SupportsAudioUnderstanding = supportsAudioUnderstanding;
    }

    /// <summary>Whether sampling parameters such as temperature are limited.</summary>
    public bool IsReasoningModel { get; }

    /// <summary><c>system</c>, <c>developer</c>, or <c>remove</c>.</summary>
    public string SystemMessageMode { get; }

    /// <summary>Whether <c>service_tier: flex</c> is accepted.</summary>
    public bool SupportsFlexProcessing { get; }

    /// <summary>Whether <c>service_tier</c> <c>priority</c> or <c>fast</c> is accepted.</summary>
    public bool SupportsPriorityProcessing { get; }

    /// <summary>Whether GPT-6 configuration updates are accepted.</summary>
    public bool SupportsConfigurationUpdate { get; }

    /// <summary>Whether async tool calling is accepted.</summary>
    public bool SupportsAsyncToolCalling { get; }

    /// <summary>Allowed reasoning efforts. Null when the family does not constrain them.</summary>
    public IReadOnlyList<string>? SupportedReasoningEfforts { get; }

    /// <summary>Whether temperature and top_p stay when reasoning effort is <c>none</c>.</summary>
    public bool SupportsNonReasoningParameters { get; }

    /// <summary>Whether the Responses API rejects logprobs while the model reasons. Maps to <c>endpoints.responses.logprobsRequireNonReasoning</c>.</summary>
    public bool ResponsesLogprobsRequireNonReasoning { get; }

    /// <summary>Whether the Responses API accepts the <c>video_read</c> tool and video references. Maps to <c>endpoints.responses.videoUnderstanding</c>.</summary>
    public bool VideoUnderstanding { get; }

    /// <summary>Whether Chat Completions accepts function tools together with reasoning.</summary>
    public bool SupportsChatFunctionToolsWithReasoning { get; }

    /// <summary>Whether the Responses API accepts <c>input_audio</c>. Maps to <c>endpoints.responses.audioUnderstanding</c>.</summary>
    public bool SupportsAudioUnderstanding { get; }

    /// <summary>Reads the request limits from the language model matrix. Maps to <c>getOpenAILanguageModelCapabilities</c>.</summary>
    public static OpenAILanguageModelCapabilities ForModel(string modelId)
    {
        var entry = OpenAIModelCatalog.GetOpenAILanguageModelEntry(modelId);
        var row = entry.Row;
        return new OpenAILanguageModelCapabilities(
            row.ReasoningEfforts is not null,
            row.SystemMessageMode,
            row.FlexProcessing,
            row.PriorityProcessing,
            row.ConfigurationUpdates,
            row.AsyncTools,
            row.ReasoningEfforts,
            row.SamplingAtReasoningEffortNone,
            row.ChatFunctionToolsWithReasoning,
            row.ResponsesLogprobsRequireNonReasoning,
            row.VideoUnderstanding,
            entry.AudioUnderstanding
        );
    }

    // Unknown model families send the reasoning value directly.
    private static readonly string[] AllOpenAIReasoningEfforts =
    [
        "none",
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
        "max",
    ];

    /// <summary>
    /// Resolves the reasoning effort to send to OpenAI. A reasoning effort from provider options is sent unchanged.
    /// Otherwise the top-level reasoning value is mapped to the closest effort that the model family supports, or sent
    /// directly when the supported efforts are not known. Maps to <c>resolveOpenAIReasoningEffort</c>.
    /// </summary>
    internal static string? ResolveOpenAIReasoningEffort(
        string? providerReasoningEffort,
        string? reasoning,
        IReadOnlyList<string>? supportedReasoningEfforts,
        IList<OpenAICallWarning> warnings
    )
    {
        var modelWarnings = new List<ModelWarning>();
        var effort = ReasoningMap.MapReasoningToProviderEffort(
            reasoning,
            (supportedReasoningEfforts ?? AllOpenAIReasoningEfforts).ToDictionary(
                value => value,
                value => value
            ),
            modelWarnings,
            providerReasoningEffort
        );
        foreach (var warning in modelWarnings)
        {
            if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
            {
                warnings.Add(
                    new OpenAICallWarning(
                        callWarning.Type,
                        callWarning.Feature!,
                        callWarning.Message
                    )
                );
            }
        }

        return effort;
    }
}
