// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>Shared Gateway condition constants. Maps to <c>GATEWAY_CONDITIONS</c>.</summary>
public static class GatewayConditions
{
    /// <summary>Maps to <c>GATEWAY_CONDITIONS.byokOnlyResource</c>.</summary>
    public static readonly ModelCapability ByokOnlyResource = ModelCapability.When(
        "References provider-scoped state and requires a BYOK credential; rejected on Gateway system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.strippedOnSystem</c>.</summary>
    public static readonly ModelCapability StrippedOnSystem = ModelCapability.When(
        "Requires a BYOK credential; stripped on Gateway system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.storeForcedFalse</c>.</summary>
    public static readonly ModelCapability StoreForcedFalse = ModelCapability.When(
        "Forced to false on Gateway system credentials and ZDR-attested BYOK requests."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.safetyIdOverridden</c>.</summary>
    public static readonly ModelCapability SafetyIdOverridden = ModelCapability.When(
        "Overwritten with an opaque Gateway safety identifier on system credentials; preserved on BYOK."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.promptCacheKeyCapped</c>.</summary>
    public static readonly ModelCapability PromptCacheKeyCapped = ModelCapability.When(
        "Values longer than 64 characters are hashed to a 64-character SHA-256 digest by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicFastDirectOnly</c>.</summary>
    public static readonly ModelCapability AnthropicFastDirectOnly = ModelCapability.When(
        "First-party Anthropic only; stripped when routed to Bedrock, Vertex, or Claude on AWS."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicInferenceGeo</c>.</summary>
    public static readonly ModelCapability AnthropicInferenceGeo = ModelCapability.When(
        "First-party Anthropic only (unsupported on Bedrock, Vertex, and Claude on AWS). Non-global values require a configured regional inference endpoint; otherwise stripped by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicServiceTierDirectOnly</c>.</summary>
    public static readonly ModelCapability AnthropicServiceTierDirectOnly = ModelCapability.When(
        "First-party Anthropic and Claude on AWS only (`auto`, `standard_only`; unsupported on Bedrock and Vertex)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicFallbacksDirectOnly</c>.</summary>
    public static readonly ModelCapability AnthropicFallbacksDirectOnly = ModelCapability.When(
        "First-party Anthropic only (unsupported on Bedrock, Vertex, and Claude on AWS)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicCacheControlRelocated</c>.</summary>
    public static readonly ModelCapability AnthropicCacheControlRelocated = ModelCapability.When(
        "Top-level cacheControl is relocated to a message-level breakpoint when routed to Bedrock or Vertex."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicBetaSanitized</c>.</summary>
    public static readonly ModelCapability AnthropicBetaSanitized = ModelCapability.When(
        "Unsupported beta headers are stripped when routed to Bedrock or Vertex."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicSafeguardsBeta</c>.</summary>
    public static readonly ModelCapability AnthropicSafeguardsBeta = ModelCapability.When(
        "Requires a paired safeguards beta header."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicMcpServersGateway</c>.</summary>
    public static readonly ModelCapability AnthropicMcpServersGateway = ModelCapability.When(
        "First-party Anthropic and Claude on AWS only (unsupported on Bedrock and Vertex). Stripped on Gateway system credentials when zeroDataRetention is enabled."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicContainerGateway</c>.</summary>
    public static readonly ModelCapability AnthropicContainerGateway = ModelCapability.When(
        "First-party Anthropic and Claude on AWS only (unsupported on Bedrock and Vertex). Container IDs and custom skills require BYOK; stripped on system credentials when zeroDataRetention is enabled."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.anthropicUserIdOverridden</c>.</summary>
    public static readonly ModelCapability AnthropicUserIdOverridden = ModelCapability.When(
        "metadata.userId is overwritten with an opaque Gateway safety identifier on system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.bedrockAnthropicMerged</c>.</summary>
    public static readonly ModelCapability BedrockAnthropicMerged = ModelCapability.When(
        "Merged into anthropic options when routed to Bedrock (bedrock takes precedence on v3/v4)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.bedrockReasoningTranslated</c>.</summary>
    public static readonly ModelCapability BedrockReasoningTranslated = ModelCapability.When(
        "Translated into anthropic thinking/effort when routed to Bedrock for Claude models."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.vertexAnthropicMerged</c>.</summary>
    public static readonly ModelCapability VertexAnthropicMerged = ModelCapability.When(
        "Merged into anthropic options when routed to Vertex (googleVertex/vertex takes precedence on v3/v4)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.claudeAwsMerged</c>.</summary>
    public static readonly ModelCapability ClaudeAwsMerged = ModelCapability.When(
        "Merged into anthropic options when routed to Claude on AWS (claudeaws > anthropic-aws > anthropic)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.googleVertexLabels</c>.</summary>
    public static readonly ModelCapability GoogleVertexLabels = ModelCapability.When(
        "Only supported on Vertex AI; labels.safety_identifier is set by Gateway on system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.googleImageConfigGateway</c>.</summary>
    public static readonly ModelCapability GoogleImageConfigGateway = ModelCapability.When(
        "8K imageSize is rejected by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.googleInteractionsImageTask</c>.</summary>
    public static readonly ModelCapability GoogleInteractionsImageTask = ModelCapability.When(
        "upscale requires an explicit output size; 8K imageSize is rejected by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.googleInteractionsModalities</c>.</summary>
    public static readonly ModelCapability GoogleInteractionsModalities = ModelCapability.When(
        "Response modalities are normalized to lowercase by Gateway for the Interactions API."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.vertexFlexRequestType</c>.</summary>
    public static readonly ModelCapability VertexFlexRequestType = ModelCapability.When(
        "Managed by Gateway on Gateway system credentials; configurable on BYOK."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.xaiVideoOutputNoUpload</c>.</summary>
    public static readonly ModelCapability XaiVideoOutputNoUpload = ModelCapability.When(
        "output.uploadUrl is rejected by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.azureResponsesPrecedence</c>.</summary>
    public static readonly ModelCapability AzureResponsesPrecedence = ModelCapability.When(
        "When routed to Azure Responses, setting any key under azure selects the azure namespace as a whole over openai."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.azureDeepSeekOpenAICopy</c>.</summary>
    public static readonly ModelCapability AzureDeepSeekOpenAICopy = ModelCapability.When(
        "Copied from openai into azure when routed to Azure DeepSeek (minimal reasoningEffort maps to low)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.bedrockMantleOpenAI</c>.</summary>
    public static readonly ModelCapability BedrockMantleOpenAI = ModelCapability.When(
        "Bedrock serves this model via the OpenAI Responses API (reads providerOptions.openai, sets forceReasoning when reasoning options are present, and strips temperature/topP)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.metaResponsesReasoning</c>.</summary>
    public static readonly ModelCapability MetaResponsesReasoning = ModelCapability.When(
        "Gateway sets forceReasoning: true on Meta Responses and maps reasoningEffort \"none\" to \"minimal\"."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.humansandResponsesPrep</c>.</summary>
    public static readonly ModelCapability HumansandResponsesPrep = ModelCapability.When(
        "Gateway forces store: false and forceReasoning: true and strips temperature/topP."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.fireworksServiceTierForced</c>.</summary>
    public static readonly ModelCapability FireworksServiceTierForced = ModelCapability.When(
        "Managed by Gateway on Gateway system credentials; configurable on BYOK."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.deepInfraServiceTierStripped</c>.</summary>
    public static readonly ModelCapability DeepInfraServiceTierStripped = ModelCapability.When(
        "flex and priority tiers are stripped on Gateway system credentials; configurable on BYOK."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.minimaxPriorityStripped</c>.</summary>
    public static readonly ModelCapability MinimaxPriorityStripped = ModelCapability.When(
        "priority tier is stripped on Gateway system credentials across anthropic and minimax namespaces."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.alibabaThinkingForcedTool</c>.</summary>
    public static readonly ModelCapability AlibabaThinkingForcedTool = ModelCapability.When(
        "Defaults to false when forced tool choice conflicts with thinking."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.moonshotSamplingPinned</c>.</summary>
    public static readonly ModelCapability MoonshotSamplingPinned = ModelCapability.When(
        "Gateway pins temperature (0.6 when thinking is disabled, 1 otherwise) and topP (0.95) on Kimi models."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.zaiToolStreamRenamed</c>.</summary>
    public static readonly ModelCapability ZaiToolStreamRenamed = ModelCapability.When(
        "Renamed to tool_stream and defaulted to true when streaming with tools."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.cohereBedrockEmbedReconciled</c>.</summary>
    public static readonly ModelCapability CohereBedrockEmbedReconciled = ModelCapability.When(
        "Reconciled across cohere and bedrock/amazonBedrock namespaces by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.byteDanceVideoNoFlex</c>.</summary>
    public static readonly ModelCapability ByteDanceVideoNoFlex = ModelCapability.When(
        "flex service tier is rejected by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.tencentVideoMapped</c>.</summary>
    public static readonly ModelCapability TencentVideoMapped = ModelCapability.When(
        "Also accepts providerOptions.bytedance / providerOptions.klingai mapped into tencent by Gateway."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.heyGenRefVideos</c>.</summary>
    public static readonly ModelCapability HeyGenRefVideos = ModelCapability.When(
        "asset_id references are rejected by Gateway; HTTPS URLs are downloaded and base64-encoded (max 3 videos, 16 MB, 15s total)."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.assemblyAiBilledAddon</c>.</summary>
    public static readonly ModelCapability AssemblyAiBilledAddon = ModelCapability.When(
        "Rejected on Gateway system credentials; requires a BYOK AssemblyAI credential."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.recraftResponseFormatDefault</c>.</summary>
    public static readonly ModelCapability RecraftResponseFormatDefault = ModelCapability.When(
        "Defaults to b64_json on AI SDK v4 image requests."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.metaImagePassthrough</c>.</summary>
    public static readonly ModelCapability MetaImagePassthrough = ModelCapability.When(
        "Forwarded to Meta image endpoints; meta.model and meta.user are stripped as Gateway-managed fields."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayDecisionModels</c>.</summary>
    public static readonly ModelCapability GatewayDecisionModels = ModelCapability.When(
        "Accepts string fallback model IDs and one leading conditional { model, when } fallback."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayRealtimeByok</c>.</summary>
    public static readonly ModelCapability GatewayRealtimeByok = ModelCapability.When(
        "Not allowed on client-secret sessions."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayLiveByok</c>.</summary>
    public static readonly ModelCapability GatewayLiveByok = ModelCapability.When(
        "Supports openai credentials only; not allowed on client-secret sessions."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayRealtimeCompliance</c>.</summary>
    public static readonly ModelCapability GatewayRealtimeCompliance = ModelCapability.When(
        "Must match the pinned session value when using client-secret authentication."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayBatchIdempotency</c>.</summary>
    public static readonly ModelCapability GatewayBatchIdempotency = ModelCapability.When(
        "Applies to experimental_startBatch requests via the idempotency-key header."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayAutoCacheAnthropic</c>.</summary>
    public static readonly ModelCapability GatewayAutoCacheAnthropic = ModelCapability.When(
        "Injects up to 3 ephemeral cacheControl breakpoints."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayAutoCacheAlibaba</c>.</summary>
    public static readonly ModelCapability GatewayAutoCacheAlibaba = ModelCapability.When(
        "Injects up to 3 ephemeral cacheControl breakpoints."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayAutoCacheOpenAI</c>.</summary>
    public static readonly ModelCapability GatewayAutoCacheOpenAI = ModelCapability.When(
        "Applies automatic prompt caching via openai.promptCacheBreakpoint."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.gatewayVideoAsyncRegion</c>.</summary>
    public static readonly ModelCapability GatewayVideoAsyncRegion = ModelCapability.When(
        "Sync video only; async video jobs reject credential overlays."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.stealthPolicyAllowlisted</c>.</summary>
    public static readonly ModelCapability StealthPolicyAllowlisted = ModelCapability.When(
        "Only policy-allowlisted options pass through; unsupported keys are dropped or rejected."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.serviceTierFlexAndPriority</c>.</summary>
    public static readonly ModelCapability ServiceTierFlexAndPriority = ModelCapability.When(
        "Supports flex and priority on Gateway system credentials; other priced tiers require BYOK."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.serviceTierPriorityOnly</c>.</summary>
    public static readonly ModelCapability ServiceTierPriorityOnly = ModelCapability.When(
        "Supports priority (and fast, normalized to priority) on Gateway system credentials; flex is stripped on system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.serviceTierFlexOnly</c>.</summary>
    public static readonly ModelCapability ServiceTierFlexOnly = ModelCapability.When(
        "Supports flex on Gateway system credentials; priority is stripped on system credentials."
    );

    /// <summary>Maps to <c>GATEWAY_CONDITIONS.serviceTierUnpricedOnSystem</c>.</summary>
    public static readonly ModelCapability ServiceTierUnpricedOnSystem = ModelCapability.When(
        "Priced tiers (flex, priority) are stripped on Gateway system credentials; configurable on BYOK."
    );
}
