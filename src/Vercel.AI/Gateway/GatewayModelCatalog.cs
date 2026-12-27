// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Gateway;

/// <summary>
/// Complete AI Gateway model catalog mapping every known model ID to its modality, serving providers, and valid
/// <c>providerOptions</c> across <c>gateway</c> and every serving or reconciled upstream provider namespace. Maps to
/// <c>gateway-model-catalog.ts</c>.
/// </summary>
internal static class GatewayModelCatalog
{
    // BEGIN GENERATED GATEWAY MODEL DEFINITIONS
    /// <summary>
    /// Per-model Gateway routing and option specifications, grouped by model type. Maps to <c>gatewayModelDefinitions</c>.
    /// </summary>
    internal static readonly IReadOnlyDictionary<
        GatewayModelType,
        IReadOnlyDictionary<string, GatewayModelRowSpec>
    > Definitions = new Dictionary<
        GatewayModelType,
        IReadOnlyDictionary<string, GatewayModelRowSpec>
    >
    {
        [GatewayModelType.Language] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["alibaba/qwen-3-14b"] = new() { Providers = ["deepinfra"], Reasoning = true },
            ["alibaba/qwen-3-30b"] = new() { Providers = ["deepinfra"], Reasoning = true },
            ["alibaba/qwen-3-32b"] = new()
            {
                Providers = ["bedrock", "deepinfra"],
                Reasoning = true,
            },
            ["alibaba/qwen3-coder-30b-a3b"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["alibaba/qwen3-coder-next"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["alibaba/qwen3-next-80b-a3b-instruct"] = new()
            {
                Providers = ["deepinfra"],
                Reasoning = false,
            },
            ["alibaba/qwen3-vl-instruct"] = new() { Providers = ["deepinfra"], Reasoning = false },
            ["alibaba/qwen3.5-flash"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.5-plus"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.6-27b"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.6-35b-a3b"] = new()
            {
                Providers = ["alibaba", "parasail"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.6-plus"] = new()
            {
                Providers = ["alibaba", "togetherai"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.7-flash"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.7-max"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["preserveThinking"] = ModelCapability.Supported,
                    },
                },
            },
            ["alibaba/qwen3.7-plus"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-2.4t-a95b"] = new()
            {
                Providers = ["fireworks", "novita"],
                Reasoning = true,
            },
            ["alibaba/qwen3.8-27b"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "cerebras",
                    "deepinfra",
                    "novita",
                    "parasail",
                    "runinfra",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-flash"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-max"] = new()
            {
                Providers = ["alibaba", "fireworks"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-max-0902"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-max-prime"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen3.8-omni-flash"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen4-35b-a3b"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["alibaba/qwen4-max"] = new()
            {
                Providers = ["alibaba"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["preserveThinking"] = ModelCapability.Supported,
                    },
                },
            },
            ["amazon/ergo-1.0"] = new()
            {
                Providers =
                [
                    "bedrock",
                    "boundless",
                    "inference-net",
                    "morph",
                    "pareto",
                    "relace",
                    "wafer",
                ],
                Reasoning = true,
            },
            ["amazon/nova-2-lite"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["amazon/nova-lite"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["amazon/nova-micro"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["amazon/nova-pro"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["anthropic/claude-fable-5"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-fable-5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-fable-5.1"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-fable-5.1-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-fable-5.2"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-fable-5.2-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-fable-5.2-fast"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-haiku-4.5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["effort"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                        ["inferenceGeo"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                        ["contextManagement"] = ModelCapability.When(
                            "Use clear_tool_uses_20250919; compaction edits are unsupported."
                        ),
                        ["anthropicBeta"] = ModelCapability.When(
                            "Unsupported betas (including thinking-token-count-2026-05-13 on Haiku 4.5) are stripped when routed to Vertex or Bedrock."
                        ),
                    },
                },
            },
            ["anthropic/claude-haiku-4.5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["effort"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                        ["inferenceGeo"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                        ["contextManagement"] = ModelCapability.When(
                            "Use clear_tool_uses_20250919; compaction edits are unsupported."
                        ),
                    },
                },
            },
            ["anthropic/claude-haiku-5.5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-haiku-5.5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.5"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                        ["inferenceGeo"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                        ["contextManagement"] = ModelCapability.When(
                            "Use clear_tool_uses_20250919; compaction edits are unsupported."
                        ),
                    },
                },
            },
            ["anthropic/claude-opus-4.5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                        ["inferenceGeo"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                        ["contextManagement"] = ModelCapability.When(
                            "Use clear_tool_uses_20250919; compaction edits are unsupported."
                        ),
                    },
                },
            },
            ["anthropic/claude-opus-4.6"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.6-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.7"] = new()
            {
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.7-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.8"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-4.8-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-4.8-fast"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5-fast"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5.5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5.5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5.5-fast"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-opus-5.6"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                    },
                },
            },
            ["anthropic/claude-sonnet-4.5"] = new()
            {
                Providers = ["bedrock"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["effort"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                        ["inferenceGeo"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                        ["contextManagement"] = ModelCapability.When(
                            "Use clear_tool_uses_20250919; compaction edits are unsupported."
                        ),
                    },
                },
            },
            ["anthropic/claude-sonnet-4.6"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-4.6-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["midConversationSystemMessages"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unsupported,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-5.5"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-5.5-batch"] = new()
            {
                Providers = ["anthropic"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-sonnet-5.6"] = new()
            {
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["anthropic"] = new Dictionary<string, ModelCapability>
                    {
                        ["structuredOutputMode"] = ModelCapability.When(
                            "Use auto or outputFormat; jsonTool is converted to outputFormat."
                        ),
                        ["fallbacks"] = ModelCapability.Unsupported,
                        ["taskBudget"] = ModelCapability.Unknown,
                        ["speed"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["bytedance/seed-2.1-turbo"] = new() { Providers = ["bytedance"], Reasoning = true },
            ["callstack/apex"] = new() { Providers = ["callstack"], Reasoning = true },
            ["cohere/command-a"] = new() { Providers = ["cohere"], Reasoning = false },
            ["deepseek/deepseek-r1"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["deepseek/deepseek-v3.1"] = new() { Providers = ["deepinfra"], Reasoning = true },
            ["deepseek/deepseek-v3.2"] = new()
            {
                Providers = ["bedrock", "deepinfra"],
                Reasoning = false,
            },
            ["deepseek/deepseek-v3.2-thinking"] = new()
            {
                Providers = ["bedrock", "deepinfra"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4-flash"] = new()
            {
                Providers = ["alibaba", "azure", "baseten", "deepinfra", "novita", "wafer"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                AzureDeepSeek = true,
            },
            ["deepseek/deepseek-v4-flash-0731"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "deepinfra",
                    "digitalocean",
                    "morph",
                    "novita",
                    "parasail",
                    "relace",
                    "runware",
                    "streamlake",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["deepseek/deepseek-v4-flash-vision-exp"] = new()
            {
                Providers = ["deepinfra"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4-pro"] = new()
            {
                Providers = ["alibaba", "azure", "baseten", "deepinfra", "deepseek", "novita"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                AzureDeepSeek = true,
            },
            ["deepseek/deepseek-v4-pro-0813"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "deepinfra",
                    "deepseek",
                    "digitalocean",
                    "novita",
                    "parasail",
                    "streamlake",
                    "tencent",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["deepseek/deepseek-v4.1-flash"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "deepinfra",
                    "deepseek",
                    "digitalocean",
                    "fireworks",
                    "inference-net",
                    "modal",
                    "morph",
                    "novita",
                    "parasail",
                    "pareto",
                    "particle",
                    "relace",
                    "runinfra",
                    "runware",
                    "tencent",
                    "togetherai",
                    "vertex",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                VertexMaas = true,
            },
            ["deepseek/deepseek-v4.1-flash-1017"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "boundless",
                    "deepinfra",
                    "deepseek",
                    "digitalocean",
                    "fireworks",
                    "inference-net",
                    "mistral",
                    "morph",
                    "nebius",
                    "novita",
                    "parasail",
                    "pareto",
                    "particle",
                    "relace",
                    "runinfra",
                    "runware",
                    "sail-research",
                    "streamlake",
                    "subconscious",
                    "telnyx",
                    "togetherai",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["deepseek/deepseek-v4.1-flash-1017-fast"] = new()
            {
                Providers = ["baseten"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4.1-flash-1017-ultrafast"] = new()
            {
                Providers = ["fireworks"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4.1-flash-1214"] = new()
            {
                Providers = ["deepseek", "relace"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4.1-flash-1214-fast"] = new()
            {
                Providers = ["baseten", "modal"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4.1-flash-1214-ultrafast"] = new()
            {
                Providers = ["fireworks"],
                Reasoning = true,
            },
            ["deepseek/deepseek-v4.1-flash-fast"] = new()
            {
                Providers = ["baseten"],
                Reasoning = true,
            },
            ["elorian/glimpse"] = new() { Providers = ["elorian"], Reasoning = true },
            ["fireworks/ember-1"] = new() { Providers = ["fireworks"], Reasoning = true },
            ["google/gemini-2.5-flash"] = new()
            {
                Providers = ["vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-2.5-flash-image"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = false,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Flex,
                },
            },
            ["google/gemini-2.5-flash-lite"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["responseModalities"] = ModelCapability.When(
                            "Only TEXT output is supported."
                        ),
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinkingBudget and includeThoughts, but not thinkingLevel."
                        ),
                        ["imageConfig"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["google/gemini-2.5-flash-lite-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["responseModalities"] = ModelCapability.When(
                            "Only TEXT output is supported."
                        ),
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinkingBudget and includeThoughts, but not thinkingLevel."
                        ),
                        ["imageConfig"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["google/gemini-2.5-pro"] = new()
            {
                Providers = ["vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3-flash"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3-flash-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3-pro-image"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = false,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Flex,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["responseModalities"] = ModelCapability.When(
                            "Supports TEXT, IMAGE, or TEXT and IMAGE together. AUDIO output is not supported."
                        ),
                        ["mediaResolution"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["google/gemini-3.1-flash-image"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["responseModalities"] = ModelCapability.When(
                            "Supports TEXT, IMAGE, or TEXT and IMAGE together. AUDIO output is not supported."
                        ),
                    },
                },
            },
            ["google/gemini-3.1-flash-lite"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.1-flash-lite-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.1-flash-lite-image"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
            },
            ["google/gemini-3.1-pro-preview"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                        ),
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.1-pro-preview-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                        ),
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.5-flash"] = new()
            {
                Providers = ["vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.5-flash-lite"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                        ),
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.5-flash-lite-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinkingConfig"] = ModelCapability.When(
                            "Supports thinking levels and positive budgets. A thinkingBudget of 0 is not supported."
                        ),
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.6-flash"] = new()
            {
                Providers = ["google"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.6-flash-batch"] = new()
            {
                Providers = ["google"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.7-flash"] = new()
            {
                Providers = ["vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-3.8-flash"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-4-argon"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-4-carbon"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-4-hydrogen"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-4-neon"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-4-neon-fast"] = new()
            {
                Providers = ["google", "vertex"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["google"] = ServiceTierSupport.FlexAndPriority,
                    ["vertex"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-helium"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["imageConfig"] = ModelCapability.When(
                            "The Gemini API accepts imageSize, but does not support aspectRatio for this model. Image generation was not verified. 8K imageSize is rejected by Gateway."
                        ),
                    },
                },
            },
            ["google/gemini-nano-banana-2.1"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["responseModalities"] = ModelCapability.When(
                            "Supports IMAGE or TEXT and IMAGE together. TEXT-only output was not confirmed; AUDIO output is not supported."
                        ),
                    },
                },
            },
            ["google/gemini-nano-banana-3"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                GeminiInteractions = true,
            },
            ["google/gemini-omni-1.2-flash"] = new()
            {
                Providers = ["google", "vertex"],
                Reasoning = true,
                GeminiInteractions = true,
            },
            ["google/gemini-omni-flash-preview"] = new()
            {
                Providers = ["vertex"],
                Reasoning = true,
                GeminiInteractions = true,
            },
            ["google/gemma-4-26b-a4b-it"] = new()
            {
                Providers = ["novita", "parasail", "vertex"],
                Reasoning = true,
                VertexMaas = true,
            },
            ["google/gemma-4-31b-it"] = new()
            {
                Providers = ["friendli", "novita", "parasail"],
                Reasoning = true,
            },
            ["humansand/ampersand-v0.1"] = new() { Providers = ["humansand"], Reasoning = true },
            ["inception/mercury-3"] = new() { Providers = ["inception"], Reasoning = true },
            ["inclusionai/ling-3.0-flash"] = new() { Providers = ["novita"], Reasoning = true },
            ["inclusionai/ling-3.0-flash-fin"] = new() { Providers = ["novita"], Reasoning = true },
            ["inclusionai/ling-3.0-flash-sante"] = new()
            {
                Providers = ["novita"],
                Reasoning = true,
            },
            ["inclusionai/ling-3.0-flash-vl"] = new() { Providers = ["novita"], Reasoning = true },
            ["inclusionai/ling-3.1-flash"] = new() { Providers = ["novita"], Reasoning = true },
            ["inclusionai/ling-3.1-flash-1019"] = new()
            {
                Providers = ["novita"],
                Reasoning = true,
            },
            ["inference-net/schematron-v2-small"] = new()
            {
                Providers = ["inference-net"],
                Reasoning = false,
            },
            ["inference-net/schematron-v2-turbo"] = new()
            {
                Providers = ["inference-net"],
                Reasoning = false,
            },
            ["interfaze/interfaze-beta"] = new() { Providers = ["interfaze"], Reasoning = true },
            ["juice/juice-1"] = new() { Providers = ["juice"], Reasoning = true },
            ["liquid/lfm2.5-24b-a2b"] = new() { Providers = ["liquid"], Reasoning = true },
            ["meituan/longcat-2.5"] = new() { Providers = ["meituan"], Reasoning = true },
            ["meta/llama-3.1-70b"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["meta/llama-3.1-8b"] = new() { Providers = ["bedrock", "novita"], Reasoning = false },
            ["meta/llama-3.3-70b"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["meta/llama-4-maverick"] = new() { Providers = ["bedrock"], Reasoning = false },
            ["meta/llama-4-scout"] = new()
            {
                Providers = ["bedrock", "deepinfra"],
                Reasoning = false,
            },
            ["meta/llama-guard-4-12b"] = new() { Providers = ["deepinfra"], Reasoning = false },
            ["meta/muse-ember"] = new() { Providers = ["meta"], Reasoning = true },
            ["meta/muse-ember-1.1"] = new() { Providers = ["meta"], Reasoning = true },
            ["meta/muse-glimmer-1.5"] = new() { Providers = ["deepinfra"], Reasoning = true },
            ["meta/muse-glimmer-30b"] = new() { Providers = ["togetherai"], Reasoning = true },
            ["meta/muse-spark-1.1"] = new() { Providers = ["meta"], Reasoning = true },
            ["meta/muse-spark-1.2"] = new() { Providers = ["meta"], Reasoning = true },
            ["meta/muse-spark-1.3"] = new() { Providers = ["meta"], Reasoning = true },
            ["meta/muse-spark-open"] = new()
            {
                Providers = ["baseten", "fireworks", "modal", "nebius", "togetherai"],
                Reasoning = true,
            },
            ["meta/muse-wonder-1.0"] = new() { Providers = ["meta"], Reasoning = true },
            ["minimax/minimax-m2.1"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["minimax/minimax-m2.5"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["minimax/minimax-m3"] = new()
            {
                Providers = ["fireworks", "minimax", "nebius"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
            },
            ["minimax/minimax-m3.1-flash"] = new()
            {
                Providers =
                [
                    "digitalocean",
                    "fireworks",
                    "inference-net",
                    "minimax",
                    "nebius",
                    "novita",
                    "parasail",
                    "togetherai",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
            },
            ["minimax/minimax-m4"] = new()
            {
                Providers = ["minimax"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Anthropic,
            },
            ["mistral/codestral"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mistral/ministral-14b"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mistral/ministral-3b"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mistral/ministral-8b"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mistral/mistral-5-flash"] = new() { Providers = ["mistral"], Reasoning = true },
            ["mistral/mistral-5-nano"] = new() { Providers = ["mistral"], Reasoning = true },
            ["mistral/mistral-large-3"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mistral/mistral-large-4"] = new() { Providers = ["mistral"], Reasoning = true },
            ["mistral/mistral-medium-3.5"] = new() { Providers = ["mistral"], Reasoning = true },
            ["mistral/mistral-nemo"] = new() { Providers = ["deepinfra"], Reasoning = false },
            ["mistral/mistral-small"] = new() { Providers = ["mistral"], Reasoning = false },
            ["mixedbread/toast-1"] = new() { Providers = ["mixedbread"], Reasoning = false },
            ["moonshotai/kimi-k2.5"] = new()
            {
                Providers = ["bedrock", "novita"],
                Reasoning = true,
            },
            ["moonshotai/kimi-k2.6"] = new()
            {
                Providers = ["digitalocean", "moonshotai", "novita", "parasail"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["moonshotai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["moonshotai/kimi-k3"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "bedrock",
                    "deepinfra",
                    "digitalocean",
                    "fireworks",
                    "inference-net",
                    "modal",
                    "moonshotai",
                    "morph",
                    "nebius",
                    "parasail",
                    "relace",
                    "runware",
                    "togetherai",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["moonshotai"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinking"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["moonshotai/kimi-k3-fast"] = new()
            {
                Providers = ["fireworks", "morph"],
                Reasoning = true,
            },
            ["moonshotai/kimi-k3.1-pro"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "boundless",
                    "deepinfra",
                    "digitalocean",
                    "fireworks",
                    "inference-net",
                    "modal",
                    "moonshotai",
                    "morph",
                    "nebius",
                    "parasail",
                    "pareto",
                    "particle",
                    "relace",
                    "runware",
                    "togetherai",
                    "wafer",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["moonshotai"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinking"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["moonshotai/kimi-k3.1-pro-highspeed"] = new()
            {
                Providers = ["alibaba", "bedrock", "fireworks", "moonshotai"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["moonshotai"] = new Dictionary<string, ModelCapability>
                    {
                        ["thinking"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["morph/morph-v3-fast"] = new() { Providers = ["morph"], Reasoning = false },
            ["morph/morph-v3-large"] = new() { Providers = ["morph"], Reasoning = false },
            ["nvidia/nemotron-3-super-120b-a12b"] = new()
            {
                Providers = ["bedrock"],
                Reasoning = true,
            },
            ["nvidia/nemotron-3-ultra-550b-a55b"] = new()
            {
                Providers = ["baseten", "deepinfra"],
                Reasoning = true,
            },
            ["nvidia/nemotron-3.5-lightning"] = new()
            {
                Providers = ["deepinfra", "runinfra"],
                Reasoning = true,
            },
            ["nvidia/nemotron-3.5-lightning-free"] = new()
            {
                Providers = ["nvidia"],
                Variant = GatewayModelVariant.Free,
                Reasoning = true,
            },
            ["nvidia/nemotron-3.5-super-vl"] = new()
            {
                Providers = ["baseten", "deepinfra", "togetherai"],
                Reasoning = true,
            },
            ["nvidia/nemotron-nano-12b-v2-vl"] = new()
            {
                Providers = ["bedrock"],
                Reasoning = true,
            },
            ["nvidia/nemotron-nano-9b-v2"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["openai/gpt-4.1"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-mini"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-mini-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-mini-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4.1-nano"] = new() { Providers = ["azure"], Reasoning = false },
            ["openai/gpt-4o"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4o-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4o-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4o-mini"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4o-mini-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-4o-mini-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["textVerbosity"] = ModelCapability.When("Only medium verbosity."),
                    },
                },
            },
            ["openai/gpt-5"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs is not supported."
                        ),
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5-codex"] = new() { Providers = ["azure"], Reasoning = true },
            ["openai/gpt-5-mini"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs is not supported."
                        ),
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5-nano"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Flex,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs is not supported."
                        ),
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.1-codex"] = new() { Providers = ["azure"], Reasoning = true },
            ["openai/gpt-5.1-codex-max"] = new() { Providers = ["azure"], Reasoning = true },
            ["openai/gpt-5.1-codex-mini"] = new() { Providers = ["azure"], Reasoning = true },
            ["openai/gpt-5.1-thinking"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.1-thinking-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.2"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.2-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.2-codex"] = new() { Providers = ["azure"], Reasoning = true },
            ["openai/gpt-5.2-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.2-pro"] = new()
            {
                Providers = ["openai"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs is not supported."
                        ),
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["reasoningMode"] = ModelCapability.When("Only pro mode."),
                        ["reasoningContext"] = ModelCapability.When("Only auto and current_turn."),
                    },
                },
            },
            ["openai/gpt-5.3-codex"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
            },
            ["openai/gpt-5.3-codex-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
            },
            ["openai/gpt-5.4"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-mini"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-mini-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-mini-fast"] = new()
            {
                Providers = ["azure", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-nano"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Flex,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-nano-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.4-pro"] = new()
            {
                Providers = ["azure", "openai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Flex,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs is not supported."
                        ),
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["reasoningMode"] = ModelCapability.When("Only pro mode."),
                    },
                },
            },
            ["openai/gpt-5.5"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.5-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.5-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningMode"] = ModelCapability.When("Only standard mode."),
                    },
                },
            },
            ["openai/gpt-5.5-pro"] = new()
            {
                Providers = ["openai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Flex,
                },
            },
            ["openai/gpt-5.5-pro-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
            },
            ["openai/gpt-5.6-luna"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-luna-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-luna-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-sol"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-sol-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-sol-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-terra"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-terra-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-5.6-terra-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["include"] = ModelCapability.When(
                            "message.output_text.logprobs requires reasoning effort none."
                        ),
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.When("Only 24h retention."),
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-astra"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-astra-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-astra-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-luna"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-luna-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-luna-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-sol"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-sol-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6-sol-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.1-sol"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.1-sol-batch"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                AutoCache = AutoCacheKind.OpenAI,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.1-sol-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.1-terra"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.1-terra-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.When("Only when reasoning effort is none."),
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.2-astra"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.2-astra-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.2-sol"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.2-sol-fast"] = new()
            {
                Providers = ["azure", "bedrock", "openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                BedrockMantle = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.3-astra"] = new()
            {
                Providers = ["openai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-6.3-astra-fast"] = new()
            {
                Providers = ["openai"],
                Variant = GatewayModelVariant.Fast,
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["logprobs"] = ModelCapability.Unsupported,
                        ["promptCacheOptions"] = ModelCapability.Supported,
                        ["promptCacheRetention"] = ModelCapability.Unsupported,
                        ["reasoningEffortUpdate"] = ModelCapability.Supported,
                    },
                },
            },
            ["openai/gpt-oss-120b"] = new()
            {
                Providers =
                [
                    "baseten",
                    "bedrock",
                    "cerebras",
                    "groq",
                    "nebius",
                    "parasail",
                    "togetherai",
                ],
                Reasoning = true,
            },
            ["openai/gpt-oss-20b"] = new()
            {
                Providers = ["bedrock", "deepinfra", "groq", "parasail"],
                Reasoning = true,
            },
            ["openai/gpt-oss-safeguard-120b"] = new() { Providers = ["bedrock"], Reasoning = true },
            ["openai/gpt-oss-safeguard-20b"] = new()
            {
                Providers = ["bedrock", "groq"],
                Reasoning = true,
            },
            ["openai/o3-mini"] = new() { Providers = ["azure"], Reasoning = true },
            ["paperinstruments/ultramarine-1-flash"] = new()
            {
                Providers = ["fireworks"],
                Reasoning = true,
            },
            ["particle/particle-1"] = new() { Providers = ["particle"], Reasoning = true },
            ["perplexity/sonar"] = new() { Providers = ["perplexity"], Reasoning = true },
            ["quiverai/arrow-2"] = new() { Providers = ["quiverai"], Reasoning = true },
            ["quiverai/arrow-2-telos"] = new() { Providers = ["quiverai"], Reasoning = true },
            ["quiverai/arrow-2.5"] = new() { Providers = ["quiverai"], Reasoning = true },
            ["quiverai/arrow-2.5-telos"] = new() { Providers = ["quiverai"], Reasoning = true },
            ["recursive/flint-v1.1"] = new() { Providers = ["recursive"], Reasoning = true },
            ["reflection/beam"] = new()
            {
                Providers = ["baseten", "nebius", "reflection", "togetherai"],
                Reasoning = true,
            },
            ["reflection/beam-contributor"] = new()
            {
                Providers = ["reflection"],
                Reasoning = true,
            },
            ["sakana/fugu-max"] = new() { Providers = ["sakana"], Reasoning = true },
            ["sakana/fugu-ultra"] = new() { Providers = ["sakana"], Reasoning = true },
            ["sakana/fugu-ultra-v2"] = new() { Providers = ["sakana"], Reasoning = true },
            ["sakana/namazu"] = new() { Providers = ["sakana"], Reasoning = true },
            ["scaledown/scaledown-extract-1"] = new()
            {
                Providers = ["scaledown"],
                Reasoning = false,
            },
            ["scaledown/scaledown-summarize-1"] = new()
            {
                Providers = ["scaledown"],
                Reasoning = false,
            },
            ["scaledown/toolcall"] = new() { Providers = ["scaledown"], Reasoning = false },
            ["spacexai/grok-4.20-multi-agent"] = new()
            {
                Providers = ["xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
            },
            ["spacexai/grok-4.20-multi-agent-batch"] = new()
            {
                Providers = ["xai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
            },
            ["spacexai/grok-4.20-multi-agent-beta"] = new()
            {
                Providers = ["xai"],
                Reasoning = true,
            },
            ["spacexai/grok-4.20-non-reasoning"] = new()
            {
                Providers = ["vertex", "xai"],
                Reasoning = false,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
                VertexXai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.20-non-reasoning-batch"] = new()
            {
                Providers = ["xai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.20-non-reasoning-beta"] = new()
            {
                Providers = ["xai"],
                Reasoning = false,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.20-reasoning"] = new()
            {
                Providers = ["vertex", "xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
                VertexXai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.20-reasoning-batch"] = new()
            {
                Providers = ["xai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.20-reasoning-beta"] = new()
            {
                Providers = ["xai"],
                Reasoning = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-4.3"] = new()
            {
                Providers = ["vertex", "xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
                VertexXai = true,
            },
            ["spacexai/grok-4.3-batch"] = new()
            {
                Providers = ["xai"],
                Variant = GatewayModelVariant.Batch,
                Reasoning = true,
            },
            ["spacexai/grok-4.5"] = new()
            {
                Providers = ["xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
            },
            ["spacexai/grok-4.6"] = new()
            {
                Providers = ["bedrock", "xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
            },
            ["spacexai/grok-4.7"] = new()
            {
                Providers = ["bedrock", "vertex", "xai"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["xai"] = ServiceTierSupport.Priority,
                },
                VertexXai = true,
            },
            ["stealth/glyph-cluster"] = new() { Providers = ["stealth"], Reasoning = true },
            ["stepfun/step-3.7-flash"] = new() { Providers = ["stepfun"], Reasoning = true },
            ["stepfun/step-5"] = new() { Providers = ["stepfun"], Reasoning = true },
            ["stepfun/step-5-preview"] = new()
            {
                Providers = ["stepfun", "tencent"],
                Reasoning = true,
            },
            ["subquadratic/subq-savant-1.4"] = new()
            {
                Providers = ["subquadratic"],
                Reasoning = true,
            },
            ["subquadratic/subq-savant-1.5"] = new()
            {
                Providers = ["subquadratic"],
                Reasoning = true,
            },
            ["tencent/hy-mt2-lite"] = new() { Providers = ["tencent"], Reasoning = false },
            ["tencent/hy-mt2-plus"] = new() { Providers = ["tencent"], Reasoning = false },
            ["tencent/hy-mt2-pro"] = new() { Providers = ["tencent"], Reasoning = false },
            ["tencent/hy3"] = new() { Providers = ["novita", "tencent"], Reasoning = true },
            ["tencent/hy4"] = new() { Providers = ["tencent"], Reasoning = true },
            ["tencent/hy4-flash"] = new()
            {
                Providers = ["fireworks", "tencent"],
                Reasoning = true,
            },
            ["tencent/hy4-preview"] = new() { Providers = ["tencent"], Reasoning = true },
            ["tencent/hy4.1-flash"] = new() { Providers = ["tencent"], Reasoning = true },
            ["thinkingmachines/inkling-2-mini"] = new()
            {
                Providers = ["boundless", "deepinfra", "fireworks"],
                Reasoning = true,
            },
            ["thinkingmachines/inkling-2-small"] = new()
            {
                Providers = ["deepinfra", "fireworks", "modal", "nebius", "togetherai"],
                Reasoning = true,
            },
            ["thinkingmachines/inkling-small"] = new()
            {
                Providers = ["deepinfra", "thinkingmachines"],
                Reasoning = true,
            },
            ["upstage/solar-mini-4.5"] = new() { Providers = ["upstage"], Reasoning = true },
            ["upstage/solar-pro-4"] = new() { Providers = ["upstage"], Reasoning = true },
            ["vercel/auto"] = new() { Providers = [], Router = true },
            ["xiaomi/mimo-v2.6-flash"] = new()
            {
                Providers = ["boundless", "deepinfra", "novita", "tencent", "xiaomi"],
                Reasoning = true,
            },
            ["xiaomi/mimo-v2.6-pro"] = new()
            {
                Providers = ["deepinfra", "novita", "tencent", "xiaomi"],
                Reasoning = true,
            },
            ["xiaomi/mimo-v2.6-pro-ultraspeed"] = new()
            {
                Providers = ["xiaomi"],
                Reasoning = true,
            },
            ["zai/glm-4.5"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-4.5-air"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-4.5v"] = new() { Providers = ["novita", "zai"], Reasoning = true },
            ["zai/glm-4.6"] = new()
            {
                Providers = ["deepinfra", "novita", "zai"],
                Reasoning = true,
            },
            ["zai/glm-4.7"] = new()
            {
                Providers = ["bedrock", "deepinfra", "novita", "zai"],
                Reasoning = true,
            },
            ["zai/glm-4.7-flash"] = new() { Providers = ["bedrock", "zai"], Reasoning = true },
            ["zai/glm-4.7-flashx"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-5"] = new() { Providers = ["bedrock", "novita", "zai"], Reasoning = true },
            ["zai/glm-5-turbo"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-5.1"] = new() { Providers = ["novita", "zai"], Reasoning = true },
            ["zai/glm-5.2"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "deepinfra",
                    "digitalocean",
                    "friendli",
                    "nebius",
                    "novita",
                    "parasail",
                    "runware",
                    "streamlake",
                    "tencent",
                    "togetherai",
                    "wafer",
                    "zai",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["zai/glm-5.2-fast"] = new()
            {
                Providers = ["alibaba", "baseten"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["zai/glm-5.3"] = new()
            {
                Providers =
                [
                    "alibaba",
                    "baseten",
                    "bedrock",
                    "crusoe",
                    "deepinfra",
                    "digitalocean",
                    "fireworks",
                    "friendli",
                    "inference-net",
                    "mistral",
                    "modal",
                    "morph",
                    "novita",
                    "parasail",
                    "piris",
                    "relace",
                    "runinfra",
                    "runware",
                    "sail-research",
                    "scx-ai",
                    "streamlake",
                    "subconscious",
                    "telnyx",
                    "tencent",
                    "togetherai",
                    "wafer",
                    "zai",
                ],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["zai/glm-5.3-fast"] = new()
            {
                Providers = ["alibaba", "baseten"],
                Reasoning = true,
                AutoCache = AutoCacheKind.Alibaba,
            },
            ["zai/glm-5.3-flash"] = new()
            {
                Providers =
                [
                    "baseten",
                    "boundless",
                    "deepinfra",
                    "digitalocean",
                    "fireworks",
                    "friendli",
                    "inference-net",
                    "mistral",
                    "modal",
                    "morph",
                    "nebius",
                    "novita",
                    "parasail",
                    "pareto",
                    "particle",
                    "piris",
                    "relace",
                    "runinfra",
                    "runware",
                    "sail-research",
                    "streamlake",
                    "telnyx",
                    "tencent",
                    "togetherai",
                    "wafer",
                    "zai",
                ],
                Reasoning = true,
            },
            ["zai/glm-5.3-flashx"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-5.3-flashx-legal"] = new() { Providers = ["zai"], Reasoning = true },
            ["zai/glm-5.4"] = new()
            {
                Providers = ["baseten", "bedrock", "friendli", "mistral", "modal", "scx-ai", "zai"],
                Reasoning = true,
            },
            ["zai/glm-5v-turbo"] = new() { Providers = ["zai"], Reasoning = true },
        },
        [GatewayModelType.Embedding] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["alibaba/qwen3-embedding-0.6b"] = new() { Providers = ["deepinfra"] },
            ["alibaba/qwen3-embedding-4b"] = new() { Providers = ["deepinfra"] },
            ["alibaba/qwen3-embedding-8b"] = new() { Providers = ["deepinfra", "nebius"] },
            ["amazon/titan-embed-text-v2"] = new() { Providers = ["bedrock"] },
            ["cohere/embed-v4.0"] = new() { Providers = ["bedrock", "cohere"] },
            ["cohere/embed-v5.0-fast"] = new() { Providers = ["cohere"] },
            ["cohere/embed-v5.0-pro"] = new() { Providers = ["cohere"] },
            ["google/gemini-embedding-001"] = new()
            {
                Providers = ["google", "vertex"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["google"] = new Dictionary<string, ModelCapability>
                    {
                        ["content"] = ModelCapability.Unsupported,
                    },
                    ["vertex"] = new Dictionary<string, ModelCapability>
                    {
                        ["content"] = ModelCapability.Unsupported,
                    },
                    ["googleVertex"] = new Dictionary<string, ModelCapability>
                    {
                        ["content"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["google/gemini-embedding-2"] = new() { Providers = ["google", "vertex"] },
            ["google/text-embedding-005"] = new() { Providers = ["vertex"] },
            ["google/text-multilingual-embedding-002"] = new() { Providers = ["vertex"] },
            ["mistral/codestral-embed"] = new() { Providers = ["mistral"] },
            ["mistral/mistral-embed"] = new()
            {
                Providers = ["mistral"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["mistral"] = new Dictionary<string, ModelCapability>
                    {
                        ["outputDimension"] = ModelCapability.Unsupported,
                        ["outputDtype"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["openai/text-embedding-3-large"] = new() { Providers = ["azure", "openai"] },
            ["openai/text-embedding-3-small"] = new() { Providers = ["azure", "openai"] },
            ["openai/text-embedding-ada-002"] = new()
            {
                Providers = ["azure", "openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["dimensions"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["perplexity/pplx-embed-v1-0.6b"] = new() { Providers = ["perplexity"] },
            ["perplexity/pplx-embed-v1-4b"] = new() { Providers = ["perplexity"] },
            ["voyage/voyage-3-large"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-3.5"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-3.5-lite"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-4"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-4-large"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-4-lite"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-code-2"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-code-3"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-finance-2"] = new() { Providers = ["voyage"] },
            ["voyage/voyage-law-2"] = new() { Providers = ["voyage"] },
        },
        [GatewayModelType.Decision] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["baseten/bison-1"] = new() { Providers = ["baseten"] },
            ["baseten/elephant-1"] = new() { Providers = ["baseten"] },
            ["baseten/groundhog-1"] = new() { Providers = ["baseten"] },
            ["baseten/joey-1"] = new() { Providers = ["baseten"] },
            ["baseten/mammoth-1"] = new() { Providers = ["baseten"] },
            ["convaiinnovations/laya"] = new() { Providers = ["boundless"] },
            ["google/gemini-decision-1"] = new() { Providers = ["google"] },
            ["google/gemini-decision-2"] = new() { Providers = ["google", "vertex"] },
            ["heygen/heygen-decision-1"] = new() { Providers = ["heygen"] },
            ["heygen/heygen-decision-1-turbo"] = new() { Providers = ["heygen"] },
            ["langchain/raven-1"] = new() { Providers = ["langchain"] },
            ["liquid/d1.2"] = new() { Providers = ["liquid"] },
            ["liquid/d1.2-ultra"] = new() { Providers = ["liquid"] },
            ["liquid/d1.3-ultra"] = new() { Providers = ["liquid"] },
            ["microsoft/decision-1.1"] = new() { Providers = ["azure"], AzureTypesafe = true },
            ["microsoft/microsoft-decision-1"] = new()
            {
                Providers = ["azure"],
                AzureTypesafe = true,
            },
            ["modaic/mo"] = new() { Providers = ["modaic"] },
            ["nace-ai/drex-max-v2"] = new() { Providers = ["nace-ai"] },
            ["openai/gpt-6-luna-decisions"] = new() { Providers = ["openai"] },
            ["parallel/parallel-decisions-fast"] = new() { Providers = ["parallel"] },
            ["perplexity/pplx-decider-flash-v1.2"] = new() { Providers = ["perplexity"] },
            ["perplexity/pplx-decider-flash-v1.3"] = new() { Providers = ["perplexity"] },
            ["perplexity/pplx-decider-v1.2"] = new() { Providers = ["perplexity"] },
            ["perplexity/pplx-decider-v1.3"] = new() { Providers = ["perplexity"] },
            ["scaledown/scaledown-classify-1"] = new() { Providers = ["scaledown"] },
            ["subquadratic/subq-snap-1.3"] = new() { Providers = ["subquadratic"] },
            ["typesafe-ai/jev"] = new() { Providers = ["typesafe-ai"] },
            ["typesafe-ai/jev-1.13.0"] = new() { Providers = ["digitalocean", "typesafe-ai"] },
            ["typesafe-ai/jev-1.14.0"] = new() { Providers = ["typesafe-ai"] },
            ["typesafe-ai/jev-1.16.0"] = new() { Providers = ["typesafe-ai"] },
        },
        [GatewayModelType.Extraction] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["scaledown/extract-1"] = new() { Providers = ["scaledown"] },
        },
        [GatewayModelType.Image] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["bfl/flux-2-flex"] = new() { Providers = ["bfl"] },
            ["bfl/flux-2-klein-4b"] = new() { Providers = ["bfl"] },
            ["bfl/flux-2-klein-9b"] = new() { Providers = ["bfl"] },
            ["bfl/flux-2-max"] = new() { Providers = ["bfl"] },
            ["bfl/flux-2-pro"] = new() { Providers = ["bfl"] },
            ["bfl/flux-3-image"] = new() { Providers = ["bfl"] },
            ["bfl/flux-3-image-klein"] = new() { Providers = ["bfl"] },
            ["bfl/flux-3.1-image"] = new() { Providers = ["bfl"] },
            ["bfl/flux-kontext-max"] = new() { Providers = ["bfl"] },
            ["bfl/flux-kontext-pro"] = new() { Providers = ["bfl", "prodia"] },
            ["bfl/flux-pro-1.0-fill"] = new() { Providers = ["bfl"] },
            ["bfl/flux-pro-1.1"] = new() { Providers = ["bfl"] },
            ["bfl/flux-pro-1.1-ultra"] = new() { Providers = ["bfl"] },
            ["bytedance/seedream-4.0"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedream-4.5"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedream-5.0-lite"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedream-5.0-pro"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedream-5.5"] = new() { Providers = ["bytedance"] },
            ["klingai/kling-image-4.0"] = new() { Providers = ["klingai"] },
            ["meta/muse-image-1.0"] = new() { Providers = ["meta"] },
            ["meta/muse-image-2.0"] = new() { Providers = ["meta"] },
            ["microsoft/mai-image-2.6"] = new()
            {
                Providers = ["azure"],
                AzureMai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["azure"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["microsoft/mai-image-2.6-flash"] = new()
            {
                Providers = ["azure"],
                AzureMai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["azure"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["microsoft/mai-image-2.7"] = new()
            {
                Providers = ["azure"],
                AzureMai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["azure"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.When(
                            "Also copied from providerOptions.openai.background when azure.background is unset."
                        ),
                    },
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.When(
                            "Copied to azure.background on MAI Image 2.7 when azure.background is unset."
                        ),
                    },
                },
            },
            ["microsoft/mai-image-2.7-flash"] = new()
            {
                Providers = ["azure"],
                AzureMai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["azure"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.When(
                            "Also copied from providerOptions.openai.background when azure.background is unset."
                        ),
                    },
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["background"] = ModelCapability.When(
                            "Copied to azure.background on MAI Image 2.7 when azure.background is unset."
                        ),
                    },
                },
            },
            ["minimax/minimax-h3-image"] = new() { Providers = ["minimax"] },
            ["minimax/minimax-h3-image-highspeed"] = new() { Providers = ["minimax"] },
            ["openai/gpt-image-2"] = new() { Providers = ["openai"] },
            ["openai/gpt-image-2.5-flare"] = new() { Providers = ["openai"] },
            ["openai/gpt-image-2.5-sunburst"] = new() { Providers = ["openai"] },
            ["openai/gpt-image-2.6-flare"] = new() { Providers = ["openai"] },
            ["openai/gpt-image-2.6-sunburst"] = new() { Providers = ["openai"] },
            ["recraft/recraft-v2"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v3"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4-pro"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1-flash"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1-flash-v2"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1-pro"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1-utility"] = new() { Providers = ["recraft"] },
            ["recraft/recraft-v4.1-utility-pro"] = new() { Providers = ["recraft"] },
            ["spacexai/grok-imagine-image"] = new()
            {
                Providers = ["xai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["quality"] = ModelCapability.When(
                            "Accepts low, medium, and high; auto is rejected."
                        ),
                    },
                },
            },
            ["spacexai/grok-imagine-image-2.0"] = new()
            {
                Providers = ["xai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["quality"] = ModelCapability.When(
                            "Accepts low, medium, and auto; high is rejected."
                        ),
                    },
                },
            },
            ["topaz/wonder-3.5"] = new() { Providers = ["topaz"] },
        },
        [GatewayModelType.Video] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["alibaba/happywan"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/happywan-prime"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.5-t2v-preview"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.6-i2v"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.6-i2v-flash"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.6-r2v"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.6-r2v-flash"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.6-t2v"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["media"] = ModelCapability.Unsupported,
                        ["ratio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.7-r2v"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                        ["audio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v2.7-t2v"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                        ["audio"] = ModelCapability.Unsupported,
                        ["referenceTaskType"] = ModelCapability.Unsupported,
                        ["returnLastFrame"] = ModelCapability.Unsupported,
                        ["outputFormat"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v3.0-video"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["alibaba/wan-v3.0-video-prime"] = new()
            {
                Providers = ["alibaba"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["alibaba"] = new Dictionary<string, ModelCapability>
                    {
                        ["shotType"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["bfl/flux-3-video"] = new() { Providers = ["bfl"] },
            ["bfl/flux-3.1-video"] = new() { Providers = ["bfl"] },
            ["bytedance/seedance-2.0"] = new() { Providers = ["bytedance", "tencent"] },
            ["bytedance/seedance-2.0-fast"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-2.0-mini"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-2.5"] = new() { Providers = ["bytedance", "tencent"] },
            ["bytedance/seedance-2.5-flash"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-2.6"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-2.6-flash"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-v1.0-pro"] = new() { Providers = ["bytedance"] },
            ["bytedance/seedance-v1.0-pro-fast"] = new() { Providers = ["bytedance"] },
            ["google/veo-3.1-fast-generate-001"] = new() { Providers = ["vertex"] },
            ["google/veo-3.1-generate-001"] = new() { Providers = ["vertex"] },
            ["google/veo-3.1-lite-generate-001"] = new() { Providers = ["vertex"] },
            ["heygen/heygen-video-1"] = new() { Providers = ["heygen"] },
            ["klingai/kling-4.0"] = new() { Providers = ["klingai"] },
            ["klingai/kling-4.0-flash"] = new() { Providers = ["klingai"] },
            ["klingai/kling-4.5-preview"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v2.5-turbo-i2v"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v2.5-turbo-t2v"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v2.6-i2v"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v2.6-motion-control"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v2.6-t2v"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v3.0-i2v"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v3.0-motion-control"] = new() { Providers = ["klingai"] },
            ["klingai/kling-v3.0-t2v"] = new() { Providers = ["klingai"] },
            ["meta/muse-video-2.0"] = new() { Providers = ["meta"] },
            ["minimax/minimax-h3"] = new() { Providers = ["minimax"] },
            ["minimax/minimax-h3-max"] = new()
            {
                Providers = ["minimax"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["minimax"] = new Dictionary<string, ModelCapability>
                    {
                        ["referenceAudioUrls"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-imagine-video"] = new() { Providers = ["xai"] },
            ["spacexai/grok-imagine-video-1.5"] = new() { Providers = ["xai"] },
            ["spacexai/grok-imagine-video-1.5-lite"] = new() { Providers = ["xai"] },
            ["topaz/proteus"] = new()
            {
                Providers = ["topaz"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["topaz"] = new Dictionary<string, ModelCapability>
                    {
                        ["sharpness"] = ModelCapability.Unsupported,
                        ["videoBitDepth"] = ModelCapability.Unsupported,
                        ["videoCodec"] = ModelCapability.Unsupported,
                        ["videoProfile"] = ModelCapability.Unsupported,
                        ["watermark"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["topaz/starlight-precise-2.6"] = new()
            {
                Providers = ["topaz"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["topaz"] = new Dictionary<string, ModelCapability>
                    {
                        ["videoType"] = ModelCapability.Unsupported,
                        ["auto"] = ModelCapability.Unsupported,
                        ["fieldOrder"] = ModelCapability.Unsupported,
                        ["focusFixLevel"] = ModelCapability.Unsupported,
                        ["compression"] = ModelCapability.Unsupported,
                        ["details"] = ModelCapability.Unsupported,
                        ["prenoise"] = ModelCapability.Unsupported,
                        ["noise"] = ModelCapability.Unsupported,
                        ["halo"] = ModelCapability.Unsupported,
                        ["preblur"] = ModelCapability.Unsupported,
                        ["blur"] = ModelCapability.Unsupported,
                        ["grain"] = ModelCapability.Unsupported,
                        ["grainSigma"] = ModelCapability.Unsupported,
                        ["grainSize"] = ModelCapability.Unsupported,
                        ["grainType"] = ModelCapability.Unsupported,
                        ["recoverOriginalDetailValue"] = ModelCapability.Unsupported,
                    },
                },
            },
        },
        [GatewayModelType.Realtime] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["elevenlabs/eleven-realtime-v1-max"] = new() { Providers = ["elevenlabs"] },
            ["elevenlabs/eleven-realtime-v1-mini"] = new() { Providers = ["elevenlabs"] },
            ["google/gemini-3.8-live"] = new() { Providers = ["google"] },
            ["google/gemini-3.8-live-extended-thinking"] = new()
            {
                Providers = ["google"],
                Reasoning = true,
            },
            ["google/gemini-live-1"] = new() { Providers = ["google"] },
            ["google/gemini-live-duplex-1"] = new() { Providers = ["google"] },
            ["meta/muse-realtime-voice-1.0"] = new() { Providers = ["meta"] },
            ["openai/gpt-live-1"] = new() { Providers = ["openai"], OpenaiLive = true },
            ["openai/gpt-live-1.1"] = new() { Providers = ["openai"], OpenaiLive = true },
            ["openai/gpt-live-1.2"] = new() { Providers = ["openai"], OpenaiLive = true },
            ["openai/gpt-realtime-1.5"] = new() { Providers = ["openai"] },
            ["openai/gpt-realtime-2"] = new() { Providers = ["openai"] },
            ["openai/gpt-realtime-2.1"] = new() { Providers = ["openai"] },
            ["openai/gpt-realtime-mini"] = new() { Providers = ["openai"] },
            ["spacexai/grok-voice-3.0"] = new() { Providers = ["xai"] },
        },
        [GatewayModelType.Reranking] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["cohere/rerank-v3.5"] = new()
            {
                Providers = ["bedrock"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["cohere"] = new Dictionary<string, ModelCapability>
                    {
                        ["relevantSpans"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["cohere/rerank-v4-fast"] = new()
            {
                Providers = ["cohere"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["cohere"] = new Dictionary<string, ModelCapability>
                    {
                        ["relevantSpans"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["cohere/rerank-v4-pro"] = new()
            {
                Providers = ["cohere"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["cohere"] = new Dictionary<string, ModelCapability>
                    {
                        ["relevantSpans"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["cohere/rerank-v5-fast"] = new() { Providers = ["cohere"] },
            ["cohere/rerank-v5-pro"] = new() { Providers = ["cohere"] },
            ["voyage/rerank-2.5"] = new() { Providers = ["voyage"] },
            ["voyage/rerank-2.5-lite"] = new() { Providers = ["voyage"] },
            ["voyage/rerank-3"] = new() { Providers = ["voyage"] },
            ["voyage/rerank-3-lite"] = new() { Providers = ["voyage"] },
        },
        [GatewayModelType.Speech] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["assemblyai/tts-1"] = new() { Providers = ["assemblyai"] },
            ["assemblyai/tts-1.1"] = new() { Providers = ["assemblyai"] },
            ["deepgram/aura-2"] = new() { Providers = ["deepgram"] },
            ["deepgram/flux-tts"] = new() { Providers = ["deepgram"] },
            ["elevenlabs/eleven-flash-v2"] = new() { Providers = ["elevenlabs"] },
            ["elevenlabs/eleven-flash-v2.5"] = new() { Providers = ["elevenlabs"] },
            ["elevenlabs/eleven-multilingual-v2"] = new() { Providers = ["elevenlabs"] },
            ["elevenlabs/eleven-v3"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["dialogue"] = ModelCapability.When(
                            "Streaming dialogue only; eleven_v3_conversational accepts one voice."
                        ),
                    },
                },
            },
            ["elevenlabs/eleven-v3-conversational"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["dialogue"] = ModelCapability.When(
                            "Streaming dialogue only; eleven_v3_conversational accepts one voice."
                        ),
                    },
                },
            },
            ["elevenlabs/eleven-v4"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["dialogue"] = ModelCapability.When(
                            "Streaming dialogue only; eleven_v3_conversational accepts one voice."
                        ),
                    },
                },
            },
            ["elevenlabs/eleven-v4-turbo"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["dialogue"] = ModelCapability.When(
                            "Streaming dialogue only; eleven_v3_conversational accepts one voice."
                        ),
                    },
                },
            },
            ["elevenlabs/music-v2"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["languageCode"] = ModelCapability.Unsupported,
                        ["voiceSettings"] = ModelCapability.Unsupported,
                        ["pronunciationDictionaryLocators"] = ModelCapability.Unsupported,
                        ["previousText"] = ModelCapability.Unsupported,
                        ["nextText"] = ModelCapability.Unsupported,
                        ["previousRequestIds"] = ModelCapability.Unsupported,
                        ["nextRequestIds"] = ModelCapability.Unsupported,
                        ["applyTextNormalization"] = ModelCapability.Unsupported,
                        ["applyLanguageTextNormalization"] = ModelCapability.Unsupported,
                        ["streaming"] = ModelCapability.Unsupported,
                        ["inputs"] = ModelCapability.Unsupported,
                        ["musicLengthMs"] = ModelCapability.Supported,
                        ["forceInstrumental"] = ModelCapability.Supported,
                        ["compositionPlan"] = ModelCapability.When(
                            "Music only; cannot be combined with musicLengthMs or forceInstrumental."
                        ),
                    },
                },
            },
            ["elevenlabs/music-v2.5"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["languageCode"] = ModelCapability.Unsupported,
                        ["voiceSettings"] = ModelCapability.Unsupported,
                        ["pronunciationDictionaryLocators"] = ModelCapability.Unsupported,
                        ["previousText"] = ModelCapability.Unsupported,
                        ["nextText"] = ModelCapability.Unsupported,
                        ["previousRequestIds"] = ModelCapability.Unsupported,
                        ["nextRequestIds"] = ModelCapability.Unsupported,
                        ["applyTextNormalization"] = ModelCapability.Unsupported,
                        ["applyLanguageTextNormalization"] = ModelCapability.Unsupported,
                        ["streaming"] = ModelCapability.Unsupported,
                        ["inputs"] = ModelCapability.Unsupported,
                        ["musicLengthMs"] = ModelCapability.Supported,
                        ["forceInstrumental"] = ModelCapability.Supported,
                        ["compositionPlan"] = ModelCapability.When(
                            "Music only; cannot be combined with musicLengthMs or forceInstrumental."
                        ),
                    },
                },
            },
            ["elevenlabs/sound-effects-v2"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["withTimestamps"] = ModelCapability.Unsupported,
                        ["languageCode"] = ModelCapability.Unsupported,
                        ["voiceSettings"] = ModelCapability.Unsupported,
                        ["pronunciationDictionaryLocators"] = ModelCapability.Unsupported,
                        ["seed"] = ModelCapability.Unsupported,
                        ["previousText"] = ModelCapability.Unsupported,
                        ["nextText"] = ModelCapability.Unsupported,
                        ["previousRequestIds"] = ModelCapability.Unsupported,
                        ["nextRequestIds"] = ModelCapability.Unsupported,
                        ["applyTextNormalization"] = ModelCapability.Unsupported,
                        ["applyLanguageTextNormalization"] = ModelCapability.Unsupported,
                        ["streaming"] = ModelCapability.Unsupported,
                        ["inputs"] = ModelCapability.Unsupported,
                        ["durationSeconds"] = ModelCapability.Supported,
                        ["promptInfluence"] = ModelCapability.Supported,
                        ["loop"] = ModelCapability.Supported,
                    },
                },
            },
            ["fish-audio/drama-3"] = new() { Providers = ["fish-audio"] },
            ["fish-audio/s1"] = new()
            {
                Providers = ["fish-audio"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["fishAudio"] = new Dictionary<string, ModelCapability>
                    {
                        ["normalizeLoudness"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["fish-audio/s2-pro"] = new() { Providers = ["fish-audio"] },
            ["fish-audio/s2.1-pro"] = new() { Providers = ["fish-audio"] },
            ["fish-audio/s3-pro"] = new() { Providers = ["fish-audio"] },
            ["fish-audio/s3-pro-free"] = new()
            {
                Providers = ["fish-audio"],
                Variant = GatewayModelVariant.Free,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["fishAudio"] = new Dictionary<string, ModelCapability>
                    {
                        ["normalizeLoudness"] = ModelCapability.Unknown,
                    },
                },
            },
            ["google/gemini-3.8-flash-lite-tts"] = new() { Providers = ["google", "vertex"] },
            ["google/gemini-3.8-flash-tts"] = new() { Providers = ["google", "vertex"] },
            ["inworld/inworld-tts-2"] = new() { Providers = ["inworld"] },
            ["inworld/inworld-tts-2-flash"] = new()
            {
                Providers = ["inworld"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["inworld"] = new Dictionary<string, ModelCapability>
                    {
                        ["deliveryMode"] = ModelCapability.Unsupported,
                        ["temperature"] = ModelCapability.Supported,
                        ["synthesisContext"] = ModelCapability.When(
                            "Flash supports only previousRequests. Use inworld-tts-2 for reasoning and reasoningContext."
                        ),
                        ["enableCustomPronunciation"] = ModelCapability.Unsupported,
                        ["pronunciationDictionarySettings"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["microsoft/mai-voice-2"] = new() { Providers = ["azure"], AzureMai = true },
            ["microsoft/mai-voice-2-flash"] = new() { Providers = ["azure"], AzureMai = true },
            ["microsoft/mai-voice-2.1"] = new() { Providers = ["azure"], AzureMai = true },
            ["microsoft/mai-voice-2.1-flash"] = new() { Providers = ["azure"], AzureMai = true },
            ["mistral/voxtral-mini-tts-3"] = new() { Providers = ["mistral"] },
            ["mistral/voxtral-mini-tts-3.1"] = new() { Providers = ["mistral"] },
            ["openai/tts-1"] = new()
            {
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["instructions"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["openai/tts-1-hd"] = new()
            {
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["instructions"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-tts"] = new() { Providers = ["xai"] },
        },
        [GatewayModelType.Transcription] = new Dictionary<string, GatewayModelRowSpec>
        {
            ["assemblyai/stt-3.7"] = new() { Providers = ["assemblyai"] },
            ["assemblyai/stt-3.7-realtime"] = new() { Providers = ["assemblyai"] },
            ["assemblyai/stt-3.7-realtime-agent"] = new() { Providers = ["assemblyai"] },
            ["assemblyai/universal-2"] = new()
            {
                Providers = ["assemblyai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["assemblyai"] = new Dictionary<string, ModelCapability>
                    {
                        ["boostParam"] = ModelCapability.Supported,
                        ["wordBoost"] = ModelCapability.Supported,
                        ["prompt"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["assemblyai/universal-3.6-pro-realtime"] = new() { Providers = ["assemblyai"] },
            ["deepgram/flux-general-en"] = new() { Providers = ["deepgram"] },
            ["deepgram/flux-general-multi"] = new() { Providers = ["deepgram"] },
            ["deepgram/nova-3"] = new() { Providers = ["deepgram"] },
            ["deepgram/nova-3-medical"] = new() { Providers = ["deepgram"] },
            ["elevenlabs/scribe-v2"] = new() { Providers = ["elevenlabs"] },
            ["elevenlabs/scribe-v2-realtime"] = new()
            {
                Providers = ["elevenlabs"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["elevenlabs"] = new Dictionary<string, ModelCapability>
                    {
                        ["tagAudioEvents"] = ModelCapability.Unsupported,
                        ["numSpeakers"] = ModelCapability.Unsupported,
                        ["timestampsGranularity"] = ModelCapability.Unsupported,
                        ["diarize"] = ModelCapability.Unsupported,
                        ["fileFormat"] = ModelCapability.Unsupported,
                        ["sourceUrl"] = ModelCapability.Unsupported,
                        ["streaming"] = ModelCapability.When(
                            "streaming.keyterms is rejected on Gateway system credentials; streaming.enableLogging is forced to false under zeroDataRetention."
                        ),
                    },
                },
            },
            ["fish-audio/transcribe-1"] = new() { Providers = ["fish-audio"] },
            ["fish-audio/transcribe-2-pro"] = new() { Providers = ["fish-audio"] },
            ["google/gemini-3.5-transcribe"] = new() { Providers = ["google"] },
            ["google/gemini-3.5-transcribe-live"] = new() { Providers = ["google"] },
            ["google/gemini-transcribe-1"] = new() { Providers = ["google"] },
            ["google/gemini-transcribe-live-1"] = new() { Providers = ["google"] },
            ["inworld/inworld-stt-1"] = new() { Providers = ["inworld"] },
            ["inworld/inworld-stt-1.5"] = new() { Providers = ["inworld"] },
            ["microsoft/mai-transcribe-2"] = new() { Providers = ["azure"], AzureMai = true },
            ["microsoft/mai-transcribe-2-streaming"] = new()
            {
                Providers = ["azure"],
                AzureMai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["azure"] = new Dictionary<string, ModelCapability>
                    {
                        ["language"] = ModelCapability.Supported,
                        ["timestamps"] = ModelCapability.Unsupported,
                        ["transcribeStyle"] = ModelCapability.Unsupported,
                        ["locales"] = ModelCapability.Unsupported,
                        ["diarization"] = ModelCapability.Unsupported,
                        ["phraseList"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["microsoft/mai-transcribe-2.5"] = new() { Providers = ["azure"], AzureMai = true },
            ["mistral/voxtral-mini-transcribe-3"] = new() { Providers = ["mistral"] },
            ["mistral/voxtral-mini-transcribe-3.1"] = new() { Providers = ["mistral"] },
            ["mistral/voxtral-mini-transcribe-realtime-3.1"] = new() { Providers = ["mistral"] },
            ["mistral/voxtral-small-transcribe-3"] = new() { Providers = ["mistral"] },
            ["mistral/voxtral-small-transcribe-3.1"] = new() { Providers = ["mistral"] },
            ["openai/gpt-4o-mini-transcribe"] = new() { Providers = ["openai"] },
            ["openai/gpt-4o-transcribe"] = new() { Providers = ["openai"] },
            ["openai/gpt-live-transcribe"] = new()
            {
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["timestampGranularities"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["openai/gpt-realtime-whisper"] = new()
            {
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["timestampGranularities"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["openai/gpt-transcribe"] = new() { Providers = ["openai"] },
            ["openai/whisper-1"] = new()
            {
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["streaming"] = ModelCapability.Unsupported,
                        ["chunkingStrategy"] = ModelCapability.Unsupported,
                        ["languages"] = ModelCapability.Unsupported,
                        ["keywords"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-stt"] = new() { Providers = ["xai"] },
        },
    };

    // END GENERATED GATEWAY MODEL DEFINITIONS

    /// <summary>Maps to <c>gatewayModelCatalog</c>.</summary>
    public static readonly IReadOnlyDictionary<string, GatewayModelCatalogEntry> Entries =
        BuildEntries();

    /// <summary>
    /// Returns the Gateway catalog entry for a known model ID, or null for unlisted model IDs. Maps to
    /// <c>getGatewayModelEntry</c>.
    /// </summary>
    public static GatewayModelCatalogEntry? GetGatewayModelEntry(string modelId) =>
        Entries.TryGetValue(modelId, out var entry) ? entry : null;

    private static Dictionary<string, GatewayModelCatalogEntry> BuildEntries()
    {
        var entries = new Dictionary<string, GatewayModelCatalogEntry>(StringComparer.Ordinal);
        foreach (var definition in Definitions)
        {
            foreach (var model in definition.Value)
            {
                entries[model.Key] = GatewayModelCatalogOptions.BuildGatewayModelEntry(
                    model.Key,
                    definition.Key,
                    model.Value
                );
            }
        }

        return entries;
    }
}

/// <summary>Metadata of one endpoint of a Gateway model. Maps to the value type of <c>gatewayModelCapabilities().endpoints</c>.</summary>
public sealed class GatewayModelEndpointCapabilities
{
    /// <summary>Creates the endpoint metadata.</summary>
    public GatewayModelEndpointCapabilities(
        GatewayModelType operation,
        GatewayPublicModelCapabilities capabilities,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> providerOptions
    )
    {
        Operation = operation;
        Capabilities = capabilities;
        ProviderOptions = providerOptions;
    }

    /// <summary>The operation the endpoint serves.</summary>
    public GatewayModelType Operation { get; }

    /// <summary>Serving providers, variant, reasoning, fast mode and service tiers of the model.</summary>
    public GatewayPublicModelCapabilities Capabilities { get; }

    /// <summary>Supported <c>providerOptions</c> grouped by top-level namespace.</summary>
    public IReadOnlyDictionary<
        string,
        IReadOnlyDictionary<string, ModelCapability>
    > ProviderOptions { get; }
}

/// <summary>Public metadata of a Gateway catalog model. Maps to the result of <c>gatewayModelCapabilities</c>.</summary>
public sealed class GatewayModelCapabilitiesResult
{
    /// <summary>Creates the result.</summary>
    public GatewayModelCapabilitiesResult(
        string modelId,
        IReadOnlyDictionary<string, GatewayModelEndpointCapabilities> endpoints
    )
    {
        ModelId = modelId;
        Endpoints = endpoints;
    }

    /// <summary>Always <c>gateway</c>.</summary>
    public string Provider => "gateway";

    /// <summary>The model id that was looked up.</summary>
    public string ModelId { get; }

    /// <summary>Endpoint metadata keyed by the operation name, such as <c>language</c>.</summary>
    public IReadOnlyDictionary<string, GatewayModelEndpointCapabilities> Endpoints { get; }
}

/// <summary>Public model capability lookup. Maps to <c>gatewayModelCapabilities</c>.</summary>
public static class GatewayModelCapabilitiesLookup
{
    /// <summary>
    /// Returns the declared capabilities and resolved provider options for a Gateway model, or null for an id the
    /// catalog does not list. The result is a copy: changing it does not change the catalog. Router models such as
    /// <c>vercel/auto</c> choose the model per request, so they list no providers and no per-model options;
    /// <c>gateway</c> options still apply.
    /// </summary>
    public static GatewayModelCapabilitiesResult? Get(string modelId)
    {
        var entry = GatewayModelCatalog.GetGatewayModelEntry(modelId);
        if (entry is null)
        {
            return null;
        }

        var operation = entry.Type;
        var capabilities = ProjectPublicCapabilities(
            GatewayModelCatalog.Definitions[operation][modelId]
        );
        var providerOptions = CloneProviderOptions(entry.ProviderOptions);
        var endpoints = new Dictionary<string, GatewayModelEndpointCapabilities>(
            StringComparer.Ordinal
        )
        {
            [operation.ToWireString()] = new(operation, capabilities, providerOptions),
        };

        return new GatewayModelCapabilitiesResult(modelId, endpoints);
    }

    private static GatewayPublicModelCapabilities ProjectPublicCapabilities(
        GatewayModelRowSpec row
    ) =>
        new()
        {
            Providers = new List<string>(row.Providers),
            Variant = row.Variant,
            Reasoning = row.Reasoning,
            Fast = row.Fast,
            Tiers = row.Tiers is null
                ? null
                : row.Tiers.ToDictionary(pair => pair.Key, pair => pair.Value),
        };

    private static Dictionary<
        string,
        IReadOnlyDictionary<string, ModelCapability>
    > CloneProviderOptions(
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>> providerOptions
    )
    {
        var cloned = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>(
            StringComparer.Ordinal
        );
        foreach (var pair in providerOptions)
        {
            cloned[pair.Key] = pair.Value.ToDictionary(
                option => option.Key,
                option => option.Value,
                StringComparer.Ordinal
            );
        }

        return cloned;
    }
}
