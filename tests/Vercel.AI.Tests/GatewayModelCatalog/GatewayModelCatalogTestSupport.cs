// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Helpers shared by the tests of <c>gateway-model-catalog.test.ts</c>.</summary>
internal static class GatewayModelCatalogTestSupport
{
    public const string Prefix = "packages/gateway/src/gateway-model-catalog.test.ts::";

    public const string CatalogCommit = "400bedd59ddae3f428bdd28378d834f485a38e52";

    public const string RouterCommit = "f95e48f42de475328582adc92ea30e20307ced81";

    public const string CapabilitiesCommit = "cf2201036dfc5508573a7af40cd80e7f6d249350";

    /// <summary>Upstream <c>gatewayProviderOptions[type]</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> GatewayProviderOptionsFor(
        GatewayModelType type
    ) =>
        type switch
        {
            GatewayModelType.Language => GatewayCatalogProviderOptions.Language,
            GatewayModelType.Embedding => GatewayCatalogProviderOptions.Embedding,
            GatewayModelType.Decision => GatewayCatalogProviderOptions.Decision,
            GatewayModelType.Extraction => GatewayCatalogProviderOptions.Extraction,
            GatewayModelType.Image => GatewayCatalogProviderOptions.Image,
            GatewayModelType.Video => GatewayCatalogProviderOptions.Video,
            GatewayModelType.Realtime => GatewayCatalogProviderOptions.Realtime,
            GatewayModelType.Reranking => GatewayCatalogProviderOptions.Reranking,
            GatewayModelType.Speech => GatewayCatalogProviderOptions.Speech,
            GatewayModelType.Transcription => GatewayCatalogProviderOptions.Transcription,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

    // The rule tests check the catalog row of each model while it is listed, and fall back to the row pinned
    // here once the model leaves the upstream model list (and therefore the generated catalog), so retiring a
    // model cannot break them. Upstream <c>fixtures</c>.
    private static readonly IReadOnlyDictionary<string, GatewayModelSpec> s_fixtures =
        new Dictionary<string, GatewayModelSpec>(StringComparer.Ordinal)
        {
            ["anthropic/claude-fable-5"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-opus-5"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-opus-5.6"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-sonnet-5.5"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-sonnet-5.6"] = new()
            {
                Type = GatewayModelType.Language,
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
                        ["fallbacks"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-haiku-5.5"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-opus-4.6"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-opus-4.8"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic", "bedrock", "claudeaws", "vertex"],
                Reasoning = true,
                Fast = true,
                AutoCache = AutoCacheKind.Anthropic,
                BedrockAnthropic = true,
                VertexAnthropic = true,
            },
            ["anthropic/claude-haiku-4.5"] = new()
            {
                Type = GatewayModelType.Language,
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
                        ["effort"] = ModelCapability.Unsupported,
                        ["compaction"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["anthropic/claude-opus-4.6-batch"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["anthropic"],
                Reasoning = true,
                Variant = GatewayModelVariant.Batch,
                AutoCache = AutoCacheKind.Anthropic,
            },
            ["openai/gpt-5.4"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
            },
            ["openai/gpt-4.1"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["azure", "openai"],
                Reasoning = false,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Priority,
                },
            },
            ["openai/gpt-5-nano"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["azure", "openai"],
                Reasoning = true,
                Fast = false,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.Flex,
                },
            },
            ["openai/gpt-5.6-sol"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["azure", "bedrock", "openai"],
                Reasoning = true,
                Fast = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["openai"] = ServiceTierSupport.FlexAndPriority,
                },
                AutoCache = AutoCacheKind.OpenAI,
                BedrockMantle = true,
            },
            ["openai/gpt-oss-120b"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["bedrock", "groq"],
                Reasoning = true,
            },
            ["openai/gpt-live-1"] = new()
            {
                Type = GatewayModelType.Realtime,
                Providers = ["openai"],
                OpenaiLive = true,
            },
            ["openai/gpt-live-1.2"] = new()
            {
                Type = GatewayModelType.Realtime,
                Providers = ["openai"],
                OpenaiLive = true,
            },
            ["openai/text-embedding-ada-002"] = new()
            {
                Type = GatewayModelType.Embedding,
                Providers = ["azure", "openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["dimensions"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["openai/text-embedding-3-small"] = new()
            {
                Type = GatewayModelType.Embedding,
                Providers = ["azure", "openai"],
            },
            ["openai/tts-1"] = new()
            {
                Type = GatewayModelType.Speech,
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
                Type = GatewayModelType.Speech,
                Providers = ["openai"],
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["openai"] = new Dictionary<string, ModelCapability>
                    {
                        ["instructions"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["google/gemini-2.5-pro"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["vertex"],
                Reasoning = true,
                Tiers = new Dictionary<string, ServiceTierSupport>
                {
                    ["vertex"] = ServiceTierSupport.FlexAndPriority,
                },
            },
            ["google/gemini-helium"] = new()
            {
                Type = GatewayModelType.Language,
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
            ["google/gemini-omni-flash-preview"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["vertex"],
                Reasoning = true,
                GeminiInteractions = true,
            },
            ["google/veo-3.1-generate-001"] = new()
            {
                Type = GatewayModelType.Video,
                Providers = ["vertex"],
            },
            ["google/gemini-3.8-live"] = new()
            {
                Type = GatewayModelType.Realtime,
                Providers = ["google"],
            },
            ["google/gemini-3.8-live-extended-thinking"] = new()
            {
                Type = GatewayModelType.Realtime,
                Providers = ["google"],
                Reasoning = true,
            },
            ["spacexai/grok-4.6"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["xai"],
                Reasoning = true,
            },
            ["spacexai/grok-4.20-non-reasoning"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["vertex", "xai"],
                Reasoning = false,
                VertexXai = true,
                Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>
                {
                    ["xai"] = new Dictionary<string, ModelCapability>
                    {
                        ["reasoningEffort"] = ModelCapability.Unsupported,
                    },
                },
            },
            ["spacexai/grok-imagine-image"] = new()
            {
                Type = GatewayModelType.Image,
                Providers = ["xai"],
            },
            ["spacexai/grok-imagine-video"] = new()
            {
                Type = GatewayModelType.Video,
                Providers = ["xai"],
            },
            ["spacexai/grok-tts"] = new() { Type = GatewayModelType.Speech, Providers = ["xai"] },
            ["spacexai/grok-stt"] = new()
            {
                Type = GatewayModelType.Transcription,
                Providers = ["xai"],
            },
            ["bfl/flux-2-pro"] = new() { Type = GatewayModelType.Image, Providers = ["bfl"] },
            ["fish-audio/s2-pro"] = new()
            {
                Type = GatewayModelType.Speech,
                Providers = ["fish-audio"],
            },
            ["inworld/inworld-tts-2"] = new()
            {
                Type = GatewayModelType.Speech,
                Providers = ["inworld"],
            },
            ["inworld/inworld-tts-2-flash"] = new()
            {
                Type = GatewayModelType.Speech,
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
            ["inworld/inworld-stt-1"] = new()
            {
                Type = GatewayModelType.Transcription,
                Providers = ["inworld"],
            },
            ["microsoft/mai-image-2.6"] = new()
            {
                Type = GatewayModelType.Image,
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
                Type = GatewayModelType.Image,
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
            ["assemblyai/stt-3.7"] = new()
            {
                Type = GatewayModelType.Transcription,
                Providers = ["assemblyai"],
            },
            ["bytedance/seedance-2.0"] = new()
            {
                Type = GatewayModelType.Video,
                Providers = ["bytedance"],
            },
            ["heygen/heygen-video-1"] = new()
            {
                Type = GatewayModelType.Video,
                Providers = ["heygen"],
            },
            ["fireworks/ember-1"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["fireworks"],
                Reasoning = true,
            },
            ["perplexity/sonar"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["perplexity"],
                Reasoning = true,
            },
            ["stealth/glyph-cluster"] = new()
            {
                Type = GatewayModelType.Language,
                Providers = ["stealth"],
                Reasoning = true,
            },
            ["typesafe-ai/jev"] = new()
            {
                Type = GatewayModelType.Decision,
                Providers = ["typesafe-ai"],
            },
            ["typesafe-ai/jev-1.16.0"] = new()
            {
                Type = GatewayModelType.Decision,
                Providers = ["typesafe-ai"],
            },
            ["microsoft/decision-1.1"] = new()
            {
                Type = GatewayModelType.Decision,
                Providers = ["azure"],
                AzureTypesafe = true,
            },
            ["modaic/mo"] = new() { Type = GatewayModelType.Decision, Providers = ["modaic"] },
            ["nace-ai/drex-max-v1.2"] = new()
            {
                Type = GatewayModelType.Decision,
                Providers = ["nace-ai"],
            },
            ["convaiinnovations/laya"] = new()
            {
                Type = GatewayModelType.Decision,
                Providers = ["boundless"],
            },
        };

    /// <summary>Upstream <c>entry</c>.</summary>
    public static GatewayModelCatalogEntry Entry(string modelId)
    {
        var pinned = s_fixtures[modelId];
        return GatewayModelCatalogOptions.BuildGatewayModelEntry(
            modelId,
            pinned.Type,
            Catalog.Definitions[pinned.Type].TryGetValue(modelId, out var listed) ? listed : pinned
        );
    }

    /// <summary>Upstream <c>entry.providerOptions[ns][key]</c>.</summary>
    public static ModelCapability Option(GatewayModelCatalogEntry entry, string ns, string key) =>
        entry.ProviderOptions[ns][key];

    /// <summary>Upstream <c>toBe(false)</c> on a capability.</summary>
    public static void AssertFalse(ModelCapability capability)
    {
        Assert.False(capability.IsSupported);
        Assert.False(capability.IsUnknown);
        Assert.Null(capability.Condition);
    }

    /// <summary>Upstream <c>toBe(true)</c> on a capability.</summary>
    public static void AssertTrue(ModelCapability capability)
    {
        Assert.True(capability.IsSupported);
        Assert.Null(capability.Condition);
    }

    /// <summary>Upstream <c>toMatchObject({ condition: expect.stringContaining(text) })</c>.</summary>
    public static void AssertCondition(ModelCapability capability, string text)
    {
        Assert.NotNull(capability.Condition);
        Assert.Contains(text, capability.Condition);
    }

    /// <summary>
    /// Upstream <c>toEqual</c> on a namespace: the same keys, and each value is a bool or the text a condition
    /// contains.
    /// </summary>
    public static void AssertOptions(
        IReadOnlyDictionary<string, ModelCapability> actual,
        params (string Key, object Expected)[] expected
    )
    {
        Assert.Equal(
            expected.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal),
            actual.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
        foreach (var (key, value) in expected)
        {
            if (value is bool supported)
            {
                if (supported)
                {
                    AssertTrue(actual[key]);
                }
                else
                {
                    AssertFalse(actual[key]);
                }
            }
            else
            {
                AssertCondition(actual[key], (string)value);
            }
        }
    }
}
