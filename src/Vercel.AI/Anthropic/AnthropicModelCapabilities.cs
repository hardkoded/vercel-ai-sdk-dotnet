// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Anthropic;

/// <summary>What a Claude model id accepts on the Messages API.</summary>
public sealed class AnthropicModelCapabilities
{
    /// <summary>Creates a capability set.</summary>
    public AnthropicModelCapabilities(
        int maxOutputTokens,
        bool supportsStructuredOutput,
        bool supportsAdaptiveThinking,
        bool rejectsSamplingParameters,
        bool supportsXhighEffort,
        bool rejectsThinkingDisabledAboveHighEffort,
        bool rejectsThinkingDisabled,
        bool rejectsBudgetThinking,
        bool rejectsForcedToolUse,
        bool isKnownModel,
        bool supportsBetweenToolsThinking = false
    )
    {
        MaxOutputTokens = maxOutputTokens;
        SupportsStructuredOutput = supportsStructuredOutput;
        SupportsAdaptiveThinking = supportsAdaptiveThinking;
        RejectsSamplingParameters = rejectsSamplingParameters;
        SupportsXhighEffort = supportsXhighEffort;
        RejectsThinkingDisabledAboveHighEffort = rejectsThinkingDisabledAboveHighEffort;
        RejectsThinkingDisabled = rejectsThinkingDisabled;
        RejectsBudgetThinking = rejectsBudgetThinking;
        RejectsForcedToolUse = rejectsForcedToolUse;
        IsKnownModel = isKnownModel;
        SupportsBetweenToolsThinking = supportsBetweenToolsThinking;
    }

    /// <summary>Creates a capability set with the thinking recovery and schema enforcement facts.</summary>
    public AnthropicModelCapabilities(
        int maxOutputTokens,
        bool supportsStructuredOutput,
        bool supportsAdaptiveThinking,
        bool rejectsSamplingParameters,
        bool supportsXhighEffort,
        bool rejectsThinkingDisabledAboveHighEffort,
        bool rejectsThinkingDisabled,
        bool rejectsBudgetThinking,
        bool rejectsForcedToolUse,
        bool isKnownModel,
        bool supportsBetweenToolsThinking,
        AnthropicPrefixMismatchBehavior? defaultPrefixMismatchBehavior,
        bool strictSchemaEnforcement
    )
        : this(
            maxOutputTokens,
            supportsStructuredOutput,
            supportsAdaptiveThinking,
            rejectsSamplingParameters,
            supportsXhighEffort,
            rejectsThinkingDisabledAboveHighEffort,
            rejectsThinkingDisabled,
            rejectsBudgetThinking,
            rejectsForcedToolUse,
            isKnownModel,
            supportsBetweenToolsThinking
        )
    {
        DefaultPrefixMismatchBehavior = defaultPrefixMismatchBehavior;
        StrictSchemaEnforcement = strictSchemaEnforcement;
    }

    /// <summary>Model output token ceiling.</summary>
    public int MaxOutputTokens { get; }

    /// <summary>Native <c>output_config.format</c> is available.</summary>
    public bool SupportsStructuredOutput { get; }

    /// <summary>Thinking is adaptive rather than budget-based.</summary>
    public bool SupportsAdaptiveThinking { get; }

    /// <summary>Temperature, top-p, and top-k are rejected.</summary>
    public bool RejectsSamplingParameters { get; }

    /// <summary>Effort <c>xhigh</c> is accepted.</summary>
    public bool SupportsXhighEffort { get; }

    /// <summary>Thinking cannot be disabled at effort above <c>high</c>.</summary>
    public bool RejectsThinkingDisabledAboveHighEffort { get; }

    /// <summary>The model always thinks and rejects <c>disabled</c> thinking.</summary>
    public bool RejectsThinkingDisabled { get; }

    /// <summary>Budget-based thinking is rejected and sent as adaptive thinking.</summary>
    public bool RejectsBudgetThinking { get; }

    /// <summary>Forced tool choice is rejected.</summary>
    public bool RejectsForcedToolUse { get; }

    /// <summary>Thinking type <c>between_tools</c> is accepted. It is the lowest thinking setting on models that reject disabled thinking.</summary>
    public bool SupportsBetweenToolsThinking { get; }

    /// <summary>
    /// The thinking prefix recovery the provider sends when the caller sets none. Null on models that
    /// get no default.
    /// </summary>
    public AnthropicPrefixMismatchBehavior? DefaultPrefixMismatchBehavior { get; }

    /// <summary>Strict tools share the native schema restrictions and can fail when the message ends.</summary>
    public bool StrictSchemaEnforcement { get; }

    /// <summary>The id is a recognized Claude model rather than a forward-compatible guess.</summary>
    public bool IsKnownModel { get; }

    /// <summary>Resolves capabilities from a model id, including Bedrock-style prefixes. Maps to <c>getAnthropicModelCapabilities</c>.</summary>
    public static AnthropicModelCapabilities Get(string modelId) =>
        AnthropicModelCatalog.GetAnthropicModelCapabilities(modelId);
}
