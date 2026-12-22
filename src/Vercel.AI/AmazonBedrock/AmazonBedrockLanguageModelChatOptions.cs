// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.AmazonBedrock;

/// <summary>How structured outputs are generated for Anthropic models. Maps to the <c>structuredOutputMode</c> enum.</summary>
public enum AmazonBedrockStructuredOutputMode
{
    /// <summary><c>outputFormat</c>.</summary>
    OutputFormat,

    /// <summary><c>jsonTool</c>.</summary>
    JsonTool,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Reasoning mode. Maps to the <c>reasoningConfig.type</c> enum.</summary>
public enum AmazonBedrockReasoningType
{
    /// <summary><c>enabled</c>.</summary>
    Enabled,

    /// <summary><c>disabled</c>.</summary>
    Disabled,

    /// <summary><c>adaptive</c>.</summary>
    Adaptive,
}

/// <summary>Reasoning effort. Maps to the <c>reasoningConfig.maxReasoningEffort</c> enum.</summary>
public enum AmazonBedrockReasoningEffort
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    XHigh,

    /// <summary><c>max</c>.</summary>
    Max,
}

/// <summary>Whether reasoning is shown. Maps to the <c>reasoningConfig.display</c> enum.</summary>
public enum AmazonBedrockReasoningDisplay
{
    /// <summary><c>omitted</c>.</summary>
    Omitted,

    /// <summary><c>summarized</c>.</summary>
    Summarized,
}

/// <summary>Service tier of a request. Maps to the <c>serviceTier</c> enum.</summary>
public enum AmazonBedrockServiceTier
{
    /// <summary><c>reserved</c>: provisioned throughput capacity.</summary>
    Reserved,

    /// <summary><c>priority</c>: low latency when capacity is available.</summary>
    Priority,

    /// <summary><c>default</c>: standard on-demand tier.</summary>
    Default,

    /// <summary><c>flex</c>: lower cost for flexible latency workloads.</summary>
    Flex,
}

/// <summary>Reasoning settings. Maps to <c>reasoningConfig</c>.</summary>
public sealed class AmazonBedrockReasoningConfig
{
    /// <summary>Reasoning mode.</summary>
    public AmazonBedrockReasoningType? Type { get; set; }

    /// <summary>Token budget of the reasoning.</summary>
    public int? BudgetTokens { get; set; }

    /// <summary>Highest reasoning effort.</summary>
    public AmazonBedrockReasoningEffort? MaxReasoningEffort { get; set; }

    /// <summary>Whether reasoning is shown.</summary>
    public AmazonBedrockReasoningDisplay? Display { get; set; }
}

/// <summary>
/// Amazon Bedrock language model options. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>AmazonBedrockLanguageModelChatOptions</c>.
/// </summary>
public sealed class AmazonBedrockLanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (StructuredOutputMode is { } mode)
            {
                json["structuredOutputMode"] = ProviderOptionsJson.Camel(mode);
            }

            if (AdditionalModelRequestFields is { } fields)
            {
                json["additionalModelRequestFields"] = AmazonBedrockOptionsJson.Object(fields);
            }

            if (ReasoningConfig is { } reasoning)
            {
                var config = new JsonObject();
                if (reasoning.Type is { } type)
                {
                    config["type"] = ProviderOptionsJson.Lower(type);
                }

                if (reasoning.BudgetTokens is { } budgetTokens)
                {
                    config["budgetTokens"] = budgetTokens;
                }

                if (reasoning.MaxReasoningEffort is { } effort)
                {
                    config["maxReasoningEffort"] = effort.ToString().ToLowerInvariant();
                }

                if (reasoning.Display is { } display)
                {
                    config["display"] = ProviderOptionsJson.Lower(display);
                }

                json["reasoningConfig"] = config;
            }

            if (AnthropicBeta is { } betas)
            {
                json["anthropicBeta"] = ProviderOptionsJson.Strings(betas);
            }

            if (ServiceTier is { } tier)
            {
                json["serviceTier"] = ProviderOptionsJson.Lower(tier);
            }

            if (RequestMetadata is { } metadata)
            {
                json["requestMetadata"] = ProviderOptionsJson.StringMap(metadata);
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>How structured outputs are generated for Anthropic models.</summary>
    public AmazonBedrockStructuredOutputMode? StructuredOutputMode { get; set; }

    /// <summary>Inference parameters of the model beyond those Converse supports in <c>inferenceConfig</c>.</summary>
    public IReadOnlyDictionary<string, JsonNode?>? AdditionalModelRequestFields { get; set; }

    /// <summary>Reasoning settings.</summary>
    public AmazonBedrockReasoningConfig? ReasoningConfig { get; set; }

    /// <summary>Anthropic beta features to enable.</summary>
    public IReadOnlyList<string>? AnthropicBeta { get; set; }

    /// <summary>Service tier of the request.</summary>
    public AmazonBedrockServiceTier? ServiceTier { get; set; }

    /// <summary>Key-value pairs for invocation log filtering and cost attribution.</summary>
    public IReadOnlyDictionary<string, string>? RequestMetadata { get; set; }
}

/// <summary>Helpers of the typed <c>amazonBedrock</c> options.</summary>
internal static class AmazonBedrockOptionsJson
{
    internal static JsonObject Object(IReadOnlyDictionary<string, JsonNode?> values)
    {
        var json = new JsonObject();
        foreach (var pair in values)
        {
            json[pair.Key] = pair.Value?.DeepClone();
        }

        return json;
    }
}
