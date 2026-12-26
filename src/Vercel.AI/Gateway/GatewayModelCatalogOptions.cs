// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.RegularExpressions;

namespace Vercel.AI.Gateway;

/// <summary>
/// Builds <see cref="GatewayModelCatalogEntry"/> values from compact per-model specs, combining Gateway-level options
/// with every serving or reconciled upstream provider namespace. Maps to <c>gateway-model-catalog-options.ts</c>.
/// </summary>
public static class GatewayModelCatalogOptions
{
    private static readonly CatalogOption Yes = true;
    private static readonly CatalogOption No = false;
    private static readonly CatalogOption Unk = ModelCapability.Unknown;

    private static CatalogOption Cond(string condition) => ModelCapability.When(condition);

    private static CatalogOption TierCapability(ServiceTierSupport? tier) =>
        tier switch
        {
            ServiceTierSupport.FlexAndPriority => GatewayConditions.ServiceTierFlexAndPriority,
            ServiceTierSupport.Priority => GatewayConditions.ServiceTierPriorityOnly,
            ServiceTierSupport.Flex => GatewayConditions.ServiceTierFlexOnly,
            _ => GatewayConditions.ServiceTierUnpricedOnSystem,
        };

    private static ServiceTierSupport? TierFor(GatewayModelSpec spec, string provider) =>
        spec.Tiers is not null && spec.Tiers.TryGetValue(provider, out var tier) ? tier : null;

    private static OptionMap MergeOptions(
        OptionMap baseOptions,
        IEnumerable<KeyValuePair<string, CatalogOption>>? extra = null
    )
    {
        if (extra is null)
        {
            return baseOptions;
        }

        var result = new OptionMap(baseOptions);
        foreach (var pair in extra)
        {
            result[pair.Key] = pair.Value;
        }

        return result;
    }

    private static IEnumerable<KeyValuePair<string, CatalogOption>>? OverridesFor(
        GatewayModelSpec spec,
        string ns
    ) =>
        spec.Overrides is not null && spec.Overrides.TryGetValue(ns, out var patch)
            ? patch.Select(pair => new KeyValuePair<string, CatalogOption>(pair.Key, pair.Value))
            : null;

    private static string ToCamelCase(string slug) =>
        Regex.Replace(
            slug,
            "-([a-z0-9])",
            match => match.Groups[1].Value.ToUpper(CultureInfo.InvariantCulture),
            RegexOptions.None,
            TimeSpan.FromSeconds(1)
        );

    private static OptionMap BuildGatewayNamespaceOptions(GatewayModelSpec spec)
    {
        var isBatch = spec.Variant == GatewayModelVariant.Batch;
        var isFast = spec.Fast == true || spec.Variant == GatewayModelVariant.Fast;

        if (spec.Type == GatewayModelType.Realtime)
        {
            var isLive = spec.OpenaiLive;
            return new OptionMap
            {
                ["byok"] = isLive
                    ? GatewayConditions.GatewayLiveByok
                    : GatewayConditions.GatewayRealtimeByok,
                ["disallowPromptTraining"] = Yes,
                ["headquarters"] = GatewayConditions.GatewayRealtimeCompliance,
                ["inferenceRegion"] = isLive,
                ["quotaEntityId"] = Yes,
                ["tags"] = Yes,
                ["user"] = Yes,
                ["zeroDataRetention"] = GatewayConditions.GatewayRealtimeCompliance,
            };
        }

        var baseHttp = new OptionMap
        {
            ["only"] = Yes,
            ["order"] = Yes,
            ["models"] =
                spec.Type == GatewayModelType.Decision
                    ? GatewayConditions.GatewayDecisionModels
                    : Yes,
            ["sort"] = Yes,
            ["has"] = Yes,
            ["byok"] = Yes,
            ["providerTimeouts"] = Yes,
            ["inferenceRegion"] =
                spec.Type == GatewayModelType.Video
                    ? GatewayConditions.GatewayVideoAsyncRegion
                    : Yes,
            ["headquarters"] = Yes,
            ["zeroDataRetention"] = !isBatch,
            ["disallowPromptTraining"] = Yes,
            ["user"] = Yes,
            ["tags"] = Yes,
            ["quotaEntityId"] = Yes,
        };

        switch (spec.Type)
        {
            case GatewayModelType.Language:
            {
                var allTiers = new HashSet<ServiceTierSupport>();
                if (!isBatch && spec.Tiers is not null)
                {
                    foreach (var tier in spec.Tiers.Values)
                    {
                        if (tier == ServiceTierSupport.FlexAndPriority)
                        {
                            allTiers.Add(ServiceTierSupport.Flex);
                            allTiers.Add(ServiceTierSupport.Priority);
                        }
                        else if (tier != ServiceTierSupport.None)
                        {
                            allTiers.Add(tier);
                        }
                    }
                }

                var hasFlex = allTiers.Contains(ServiceTierSupport.Flex);
                var hasPriority = allTiers.Contains(ServiceTierSupport.Priority);
                CatalogOption gatewayServiceTier =
                    isBatch ? No
                    : hasFlex && hasPriority ? Yes
                    : hasPriority ? GatewayConditions.ServiceTierPriorityOnly
                    : hasFlex ? GatewayConditions.ServiceTierFlexOnly
                    : No;

                CatalogOption autoCacheCap = spec.AutoCache switch
                {
                    AutoCacheKind.Anthropic => GatewayConditions.GatewayAutoCacheAnthropic,
                    AutoCacheKind.Alibaba => GatewayConditions.GatewayAutoCacheAlibaba,
                    AutoCacheKind.OpenAI => GatewayConditions.GatewayAutoCacheOpenAI,
                    _ => No,
                };

                baseHttp["safetyIdentifier"] = Yes;
                baseHttp["caching"] = autoCacheCap;
                baseHttp["serviceTier"] = gatewayServiceTier;
                baseHttp["speed"] = !isBatch && isFast;
                baseHttp["allowFallbackFromFast"] = !isBatch && isFast;
                baseHttp["sessionAffinity"] = !isBatch;
                baseHttp["sessionId"] = !isBatch;
                baseHttp["idempotencyKey"] = isBatch
                    ? GatewayConditions.GatewayBatchIdempotency
                    : No;
                return baseHttp;
            }

            case GatewayModelType.Decision:
            case GatewayModelType.Extraction:
                baseHttp["safetyIdentifier"] = Yes;
                return baseHttp;

            case GatewayModelType.Image:
            {
                var supportsSafetyId = spec.Providers.Contains("meta") || spec.AzureMai;
                baseHttp["experimental_streamingImageDecoding"] = Yes;
                baseHttp["safetyIdentifier"] = supportsSafetyId;
                return baseHttp;
            }

            case GatewayModelType.Speech:
            case GatewayModelType.Transcription:
                baseHttp["safetyIdentifier"] = spec.AzureMai;
                return baseHttp;

            default:
                return baseHttp;
        }
    }

    // Anthropic options that only work on first-party Anthropic (never Bedrock, Vertex, or Claude on AWS).
    // Anthropic options that only work on first-party Anthropic (never Bedrock, Vertex, or Claude on AWS).
    private static readonly HashSet<string> s_anthropicFirstPartyOnlyKeys = new(
        StringComparer.Ordinal
    )
    {
        "speed",
        "inferenceGeo",
        "fallbacks",
    };

    // Anthropic options that work on Anthropic-operated surfaces (Anthropic & Claude on AWS)
    // but are NOT supported on third-party clouds (Bedrock and Vertex).
    private static readonly HashSet<string> s_anthropicUnsupportedOnThirdPartyClouds = new(
        s_anthropicFirstPartyOnlyKeys,
        StringComparer.Ordinal
    )
    {
        "container",
        "mcpServers",
        "serviceTier",
    };

    private static OptionMap BuildAnthropicLanguageOptions(
        GatewayModelSpec spec,
        bool multiProvider,
        bool isClaude5Or55
    )
    {
        var isBatch = spec.Variant == GatewayModelVariant.Batch;
        return new OptionMap
        {
            // Rejected by Gateway across all Anthropic-family providers.
            ["thread"] = No,
            ["sendReasoning"] = Yes,
            ["includePings"] = Yes,
            ["midConversationSystemMessages"] = Yes,
            ["structuredOutputMode"] = Yes,
            ["thinking"] = Yes,
            ["disableParallelToolUse"] = Yes,
            ["cacheControl"] = multiProvider
                ? GatewayConditions.AnthropicCacheControlRelocated
                : true,
            ["metadata"] = GatewayConditions.AnthropicUserIdOverridden,
            // Batch jobs reject provider-executed tools including mcpServers.
            ["mcpServers"] = isBatch ? false : GatewayConditions.AnthropicMcpServersGateway,
            ["container"] = GatewayConditions.AnthropicContainerGateway,
            ["toolStreaming"] = Yes,
            ["effort"] = Yes,
            ["taskBudget"] = Yes,
            ["speed"] =
                isBatch ? false
                : spec.Fast == true
                    ? multiProvider ? GatewayConditions.AnthropicFastDirectOnly
                        : true
                : false,
            ["serviceTier"] = multiProvider
                ? GatewayConditions.AnthropicServiceTierDirectOnly
                : true,
            ["inferenceGeo"] = GatewayConditions.AnthropicInferenceGeo,
            // Always stripped by Gateway on Claude 5 / 5.5 / Fable 5 models.
            ["fallbacks"] =
                isClaude5Or55 ? false
                : multiProvider ? GatewayConditions.AnthropicFallbacksDirectOnly
                : true,
            ["anthropicBeta"] = multiProvider ? GatewayConditions.AnthropicBetaSanitized : true,
            ["safeguards"] = GatewayConditions.AnthropicSafeguardsBeta,
            ["compaction"] = Yes,
            ["contextManagement"] = Yes,
        };
    }

    private static OptionMap BuildBedrockAnthropicNamespaceOptions(OptionMap anthropicOpts)
    {
        var merged = new OptionMap();
        foreach (var pair in anthropicOpts)
        {
            if (pair.Key == "thread" || s_anthropicUnsupportedOnThirdPartyClouds.Contains(pair.Key))
            {
                merged[pair.Key] = No;
            }
            else if (pair.Value.Value.IsSupported)
            {
                merged[pair.Key] = GatewayConditions.BedrockAnthropicMerged;
            }
            else
            {
                merged[pair.Key] = pair.Value;
            }
        }

        merged["reasoningConfig"] = GatewayConditions.BedrockReasoningTranslated;

        return merged;
    }

    private static OptionMap BuildVertexAnthropicNamespaceOptions(OptionMap anthropicOpts)
    {
        var merged = new OptionMap();
        foreach (var pair in anthropicOpts)
        {
            if (pair.Key == "thread" || s_anthropicUnsupportedOnThirdPartyClouds.Contains(pair.Key))
            {
                merged[pair.Key] = No;
            }
            else if (pair.Value.Value.IsSupported)
            {
                merged[pair.Key] = GatewayConditions.VertexAnthropicMerged;
            }
            else
            {
                merged[pair.Key] = pair.Value;
            }
        }

        merged["labels"] = GatewayConditions.GoogleVertexLabels;

        return merged;
    }

    private static OptionMap BuildClaudeAwsNamespaceOptions(OptionMap anthropicOpts)
    {
        var merged = new OptionMap();
        foreach (var pair in anthropicOpts)
        {
            if (pair.Key == "thread" || s_anthropicFirstPartyOnlyKeys.Contains(pair.Key))
            {
                merged[pair.Key] = No;
            }
            else if (pair.Value.Value.IsSupported)
            {
                merged[pair.Key] = GatewayConditions.ClaudeAwsMerged;
            }
            else
            {
                merged[pair.Key] = pair.Value;
            }
        }

        return merged;
    }

    private static OptionMap BuildOpenAILanguageOptions(GatewayModelSpec spec, string mode)
    {
        var isBatch = spec.Variant == GatewayModelVariant.Batch;
        var reasons = spec.Reasoning != false;
        CatalogOption serviceTier =
            isBatch ? No
            : mode == "openai" ? TierCapability(TierFor(spec, "openai"))
            : GatewayConditions.ServiceTierUnpricedOnSystem;

        var baseOptions = new OptionMap
        {
            ["conversation"] = GatewayConditions.ByokOnlyResource,
            ["include"] = Yes,
            ["includeWebSearchSources"] = Yes,
            ["instructions"] = Yes,
            ["logprobs"] = Yes,
            ["maxToolCalls"] = Yes,
            ["metadata"] = Yes,
            ["parallelToolCalls"] = Yes,
            ["previousResponseId"] = GatewayConditions.ByokOnlyResource,
            ["promptCacheKey"] = GatewayConditions.PromptCacheKeyCapped,
            ["promptCacheOptions"] = No,
            ["promptCacheRetention"] = Yes,
            ["reasoningEffort"] = reasons
                ? mode == "meta"
                    ? GatewayConditions.MetaResponsesReasoning
                    : true
                : false,
            ["reasoningEffortUpdate"] = No,
            ["reasoningMode"] = reasons ? true : false,
            ["reasoningContext"] = reasons ? true : false,
            ["reasoningSummary"] = reasons ? true : false,
            ["safetyIdentifier"] = GatewayConditions.SafetyIdOverridden,
            ["serviceTier"] = serviceTier,
            ["store"] = GatewayConditions.StoreForcedFalse,
            ["passThroughUnsupportedFiles"] = Yes,
            ["strictJsonSchema"] = Yes,
            ["textVerbosity"] = Yes,
            ["textFormat"] = Yes,
            ["truncation"] = Yes,
            ["user"] = GatewayConditions.SafetyIdOverridden,
            ["systemMessageMode"] = Yes,
            ["forceReasoning"] =
                mode == "mantle" || spec.BedrockMantle ? GatewayConditions.BedrockMantleOpenAI
                : mode == "meta" ? GatewayConditions.MetaResponsesReasoning
                : mode == "humansand" ? GatewayConditions.HumansandResponsesPrep
                : true,
            ["contextManagement"] = Yes,
            ["compactionTrigger"] = Yes,
            ["allowedTools"] = Yes,
        };

        if (mode == "azure")
        {
            foreach (var key in baseOptions.Keys.ToList())
            {
                if (baseOptions[key].Value.IsSupported)
                {
                    baseOptions[key] = GatewayConditions.AzureResponsesPrecedence;
                }
            }
        }

        return baseOptions;
    }

    private static OptionMap BuildGoogleGenerateContentOptions(GatewayModelSpec spec, string ns)
    {
        var isBatch = spec.Variant == GatewayModelVariant.Batch;
        var isVertex = ns == "vertex";
        CatalogOption googleTier = isBatch ? No : TierCapability(TierFor(spec, "google"));
        CatalogOption vertexTier = isBatch ? No : TierCapability(TierFor(spec, "vertex"));

        return new OptionMap
        {
            ["responseModalities"] = Yes,
            ["thinkingConfig"] = spec.Reasoning != false,
            ["cachedContent"] = GatewayConditions.ByokOnlyResource,
            ["structuredOutputs"] = Yes,
            ["safetySettings"] = Yes,
            ["threshold"] = Yes,
            // Vertex-only options are false under `google` and supported under `vertex`/`googleVertex`.
            ["audioTimestamp"] = isVertex ? true : false,
            ["labels"] = isVertex ? GatewayConditions.GoogleVertexLabels : false,
            ["mediaResolution"] = Yes,
            ["imageConfig"] = GatewayConditions.GoogleImageConfigGateway,
            ["retrievalConfig"] = Yes,
            ["streamFunctionCallArguments"] = isVertex ? true : false,
            // First-party Google uses `serviceTier` (Gateway translates it to `vertex.sharedRequestType`
            // when routing to Vertex); Vertex itself drops `vertex.serviceTier`.
            ["serviceTier"] = isVertex ? false : googleTier,
            ["continuationToken"] = Yes,
            ["sharedRequestType"] = isVertex ? vertexTier : false,
            ["requestType"] = isVertex ? GatewayConditions.VertexFlexRequestType : false,
        };
    }

    private static OptionMap BuildGoogleInteractionsOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["labels"] = spec.Providers.Contains("vertex")
                ? GatewayConditions.GoogleVertexLabels
                : false,
            ["previousInteractionId"] = GatewayConditions.ByokOnlyResource,
            ["store"] = GatewayConditions.StoreForcedFalse,
            ["agent"] = Yes,
            ["agentConfig"] = Yes,
            ["thinkingLevel"] = spec.Reasoning != false,
            ["thinkingSummaries"] = spec.Reasoning != false,
            ["responseFormat"] = GatewayConditions.GoogleImageConfigGateway,
            ["imageConfig"] = GatewayConditions.GoogleImageConfigGateway,
            ["mediaResolution"] = Yes,
            ["imageTask"] = GatewayConditions.GoogleInteractionsImageTask,
            ["responseModalities"] = GatewayConditions.GoogleInteractionsModalities,
            ["serviceTier"] =
                spec.Variant == GatewayModelVariant.Batch
                    ? false
                    : TierCapability(TierFor(spec, "google")),
            ["systemInstruction"] = Yes,
            ["signature"] = Yes,
            ["interactionId"] = GatewayConditions.ByokOnlyResource,
            ["pollingTimeoutMs"] = Yes,
            ["background"] = Yes,
            ["environment"] = Yes,
        };
    }

    private static OptionMap BuildBedrockConverseOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["structuredOutputMode"] = Yes,
            ["additionalModelRequestFields"] = Yes,
            ["reasoningConfig"] = spec.Reasoning == true,
            ["anthropicBeta"] = No,
            ["serviceTier"] = Yes,
            ["requestMetadata"] = Yes,
        };
    }

    private static OptionMap BuildXaiLanguageOptions(GatewayModelSpec spec)
    {
        var isBatch = spec.Variant == GatewayModelVariant.Batch;
        return new OptionMap
        {
            ["reasoningEffort"] = spec.Reasoning == true,
            ["reasoningSummary"] = No,
            ["logprobs"] = Unk,
            ["topLogprobs"] = Unk,
            ["minP"] = Yes,
            ["maxTurns"] = Yes,
            ["parallelToolCalls"] = Yes,
            ["promptCacheKey"] = Yes,
            ["safetyIdentifier"] = GatewayConditions.SafetyIdOverridden,
            ["serviceTier"] = isBatch ? false : TierCapability(TierFor(spec, "xai")),
            ["store"] = GatewayConditions.StoreForcedFalse,
            ["previousResponseId"] = GatewayConditions.ByokOnlyResource,
            ["user"] = Yes,
            ["include"] =
                spec.Reasoning == true
                    ? Cond(
                        "Encrypted reasoning requires reasoning to be enabled; tool output data requires the corresponding tool."
                    )
                    : Cond(
                        "Tool output data requires the corresponding tool; encrypted reasoning is unavailable."
                    ),
        };
    }

    private static OptionMap BuildAlibabaLanguageOptions(GatewayModelSpec spec)
    {
        var reasons = spec.Reasoning == true;
        return new OptionMap
        {
            ["enableThinking"] = reasons ? GatewayConditions.AlibabaThinkingForcedTool : false,
            ["thinkingBudget"] = reasons ? true : false,
            ["reasoningEffort"] = reasons ? true : false,
            ["parallelToolCalls"] = Yes,
            ["preserveThinking"] = reasons ? Unk : No,
            ["promptCacheOptions"] = Yes,
        };
    }

    private static OptionMap BuildDeepSeekLanguageOptions(
        GatewayModelSpec spec,
        bool isAzureDeepSeek
    )
    {
        var reasons = spec.Reasoning == true;
        return new OptionMap
        {
            ["logprobs"] = Yes,
            ["topLogprobs"] = Yes,
            ["userId"] = isAzureDeepSeek ? true : GatewayConditions.SafetyIdOverridden,
            ["thinking"] = reasons ? true : false,
            ["reasoningEffort"] = reasons ? true : false,
            ["strictJsonSchema"] = Cond(
                "Requires a serving endpoint with JSON schema response formatting."
            ),
        };
    }

    private static OptionMap BuildMistralLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["safePrompt"] = Yes,
            ["documentImageLimit"] = Yes,
            ["documentPageLimit"] = Yes,
            ["structuredOutputs"] = Yes,
            ["strictJsonSchema"] = Yes,
            ["parallelToolCalls"] = Yes,
            ["promptCacheKey"] = Yes,
            ["reasoningEffort"] = spec.Reasoning == true,
        };
    }

    private static OptionMap BuildCohereLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["thinking"] = spec.Reasoning == true,
            ["safetyMode"] = Cond("'OFF' is not supported."),
            ["citationOptions"] = Yes,
            ["strictTools"] = Yes,
            ["logprobs"] = No,
            ["priority"] = Yes,
        };
    }

    private static OptionMap BuildPerplexityLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["instructions"] = Yes,
            ["language_preference"] = Yes,
            ["max_steps"] = Yes,
            ["max_tool_calls"] = Yes,
            ["models"] = No,
            ["previous_response_id"] = GatewayConditions.ByokOnlyResource,
            ["reasoning"] =
                spec.Reasoning == true
                    ? Cond("Nested `{ effort }` object; availability depends on the routed model.")
                    : false,
            ["skills"] = Yes,
            ["store"] = GatewayConditions.StoreForcedFalse,
            ["tools"] = Yes,
            ["background"] = No,
            // Rejected by Gateway; Gateway sets the preset automatically unless search is disabled.
            ["preset"] = No,
            ["profile"] = No,
        };
    }

    private static OptionMap BuildGroqLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["reasoningEffort"] = spec.Reasoning == true,
            ["reasoningFormat"] = spec.Reasoning == true,
            ["parallelToolCalls"] = Yes,
            ["user"] = Yes,
            ["structuredOutputs"] = Yes,
            ["serviceTier"] = Yes,
            ["strictJsonSchema"] = Yes,
        };
    }

    private static OptionMap BuildFireworksLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["reasoningEffort"] = spec.Reasoning == true,
            ["thinking"] = spec.Reasoning == true,
            ["reasoningHistory"] = spec.Reasoning == true,
            ["promptCacheKey"] = Yes,
            ["serviceTier"] = GatewayConditions.FireworksServiceTierForced,
            ["strictJsonSchema"] = Yes,
            ["textVerbosity"] = Yes,
            ["user"] = Yes,
            ["logitBias"] = Yes,
            ["parallelToolCalls"] = No,
            ["inference_geo"] = Cond(
                "Stripped when a regional inference endpoint encodes the region in its model ID."
            ),
        };
    }

    private static OptionMap BuildDeepInfraLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["reasoningEffort"] = spec.Reasoning == true,
            ["strictJsonSchema"] = Yes,
            ["textVerbosity"] = Yes,
            ["user"] = Yes,
            ["logitBias"] = Yes,
            ["models"] = GatewayConditions.StrippedOnSystem,
            ["serviceTier"] = GatewayConditions.DeepInfraServiceTierStripped,
        };
    }

    private static OptionMap BuildCerebrasLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["logitBias"] = Yes,
            ["logprobs"] = Yes,
            ["topLogprobs"] = Yes,
            ["parallelToolCalls"] = Yes,
            ["prediction"] = Yes,
            ["promptCacheKey"] = Yes,
            ["queueThreshold"] = Yes,
            ["reasoningEffort"] = spec.Reasoning == true,
            ["reasoningFormat"] = spec.Reasoning == true,
            ["serviceTier"] = Yes,
            ["strictJsonSchema"] = Yes,
            ["user"] = Yes,
        };
    }

    private static OptionMap BuildMoonshotAiLanguageOptions(GatewayModelSpec spec)
    {
        var reasons = spec.Reasoning == true;
        return new OptionMap
        {
            ["thinking"] = reasons ? GatewayConditions.MoonshotSamplingPinned : false,
            ["reasoningEffort"] = reasons ? GatewayConditions.MoonshotSamplingPinned : false,
            ["reasoningHistory"] = reasons
                ? Cond("Preserved reasoning is supported by Kimi K2.6, K2.7, and K3.")
                : false,
            ["promptCacheKey"] = Yes,
            ["promptCacheOptions"] = Cond(
                "Supported on AI SDK v3/v4 (rejected on v2); Kimi K3 context caching."
            ),
            ["safetyIdentifier"] = Yes,
            ["logprobs"] = Yes,
            ["topLogprobs"] = Yes,
            ["prediction"] = Yes,
            ["strictJsonSchema"] = Yes,
        };
    }

    private static OptionMap BuildMiniMaxLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["thinking"] = spec.Reasoning == true,
            ["effort"] = spec.Reasoning == true,
            ["serviceTier"] = GatewayConditions.MinimaxPriorityStripped,
        };
    }

    private static OptionMap BuildZaiLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["doSample"] = Unk,
            ["thinking"] = spec.Reasoning == true ? true : false,
            ["reasoningEffort"] = spec.Reasoning == true ? true : false,
            ["toolStream"] = GatewayConditions.ZaiToolStreamRenamed,
            ["requestId"] = Unk,
            ["userId"] = Unk,
            ["strictJsonSchema"] = Yes,
            ["user"] = Yes,
        };
    }

    private static OptionMap BuildFriendliLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["chat_template_kwargs"] = spec.Reasoning == true,
            ["reasoningEffort"] = spec.Reasoning == true,
            ["strictJsonSchema"] = Yes,
            ["textVerbosity"] = Yes,
            ["user"] = Yes,
        };
    }

    private static OptionMap BuildOpenAICompatibleLanguageOptions(
        GatewayModelSpec spec,
        OptionMap? extra = null
    )
    {
        return MergeOptions(
            new OptionMap
            {
                ["logitBias"] = Yes,
                ["reasoningEffort"] = spec.Reasoning == true,
                ["strictJsonSchema"] = Yes,
                ["textVerbosity"] = Yes,
                ["user"] = Yes,
            },
            extra
        );
    }

    private static OptionMap BuildOpenResponsesLanguageOptions(GatewayModelSpec spec)
    {
        return new OptionMap
        {
            ["reasoningEffort"] = spec.Reasoning == true,
            ["reasoningSummary"] = spec.Reasoning == true,
        };
    }

    // ---------------------------------------------------------------------------
    // Non-language modality option profiles
    // ---------------------------------------------------------------------------

    private static NamespaceMap BuildEmbeddingOptionsForProvider(
        string provider,
        GatewayModelSpec spec
    )
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "openai":
                result["openai"] = new OptionMap { ["dimensions"] = Yes, ["user"] = Yes };
                break;
            case "azure":
                result["azure"] = new OptionMap { ["dimensions"] = Yes, ["user"] = Yes };
                result["openai"] = new OptionMap { ["dimensions"] = Yes, ["user"] = Yes };
                break;
            case "google":
                result["google"] = new OptionMap
                {
                    ["outputDimensionality"] = Yes,
                    ["taskType"] = Yes,
                    ["content"] = Yes,
                };
                break;
            case "vertex":
            {
                var vertexEmbed = new OptionMap
                {
                    ["outputDimensionality"] = Yes,
                    ["taskType"] = Yes,
                    ["title"] = Cond("Requires taskType RETRIEVAL_DOCUMENT."),
                    ["autoTruncate"] = Yes,
                    ["content"] = Cond("Multimodal embedContent models only."),
                };
                result["googleVertex"] = vertexEmbed;
                result["vertex"] = vertexEmbed;
                result["google"] = new OptionMap
                {
                    ["outputDimensionality"] = Yes,
                    ["taskType"] = Yes,
                    ["content"] = Yes,
                };
                break;
            }
            case "cohere":
            {
                var reconciled = spec.Providers.Contains("bedrock");
                var cohereEmbed = new OptionMap
                {
                    ["inputType"] = reconciled
                        ? GatewayConditions.CohereBedrockEmbedReconciled
                        : true,
                    ["truncate"] = reconciled
                        ? GatewayConditions.CohereBedrockEmbedReconciled
                        : true,
                    ["outputDimension"] = reconciled
                        ? GatewayConditions.CohereBedrockEmbedReconciled
                        : true,
                    ["embeddingType"] = Yes,
                    ["content"] = Yes,
                };
                result["cohere"] = cohereEmbed;
                break;
            }
            case "bedrock":
            {
                var isCohere = spec.Providers.Contains("cohere");
                var bedrockEmbed = isCohere
                    ? new OptionMap
                    {
                        ["dimensions"] = No,
                        ["normalize"] = No,
                        ["embeddingDimension"] = No,
                        ["embeddingPurpose"] = No,
                        ["inputType"] = GatewayConditions.CohereBedrockEmbedReconciled,
                        ["truncate"] = GatewayConditions.CohereBedrockEmbedReconciled,
                        ["outputDimension"] = GatewayConditions.CohereBedrockEmbedReconciled,
                    }
                    : new OptionMap
                    {
                        ["dimensions"] = Yes,
                        ["normalize"] = Yes,
                        ["embeddingDimension"] = No,
                        ["embeddingPurpose"] = No,
                        ["inputType"] = No,
                        ["truncate"] = No,
                        ["outputDimension"] = No,
                    };
                result["amazonBedrock"] = bedrockEmbed;
                result["bedrock"] = bedrockEmbed;
                break;
            }
            case "mistral":
                result["mistral"] = new OptionMap
                {
                    ["metadata"] = Yes,
                    ["outputDimension"] = Yes,
                    ["outputDtype"] = Yes,
                };
                break;
            case "perplexity":
                result["perplexity"] = new OptionMap
                {
                    ["dimensions"] = Yes,
                    ["encodingFormat"] = Yes,
                };
                break;
            case "voyage":
                result["voyage"] = new OptionMap
                {
                    ["inputType"] = Unk,
                    ["outputDimension"] = Unk,
                    ["outputDtype"] = Unk,
                    ["truncation"] = Unk,
                };
                break;
            default:
            {
                var compat = new OptionMap { ["dimensions"] = Yes, ["user"] = Yes };
                result[provider] = compat;
                var camel = ToCamelCase(provider);
                if (camel != provider)
                    result[camel] = compat;
                result["openaiCompatible"] = compat;
                break;
            }
        }
        return result;
    }

    private static NamespaceMap BuildDecisionOptionsForProvider(
        string provider,
        GatewayModelSpec spec
    )
    {
        var result = new NamespaceMap();
        if (
            provider == "typesafe-ai"
            || provider == "modaic"
            || provider == "nace-ai"
            || provider == "boundless"
            || provider == "digitalocean"
            || spec.AzureTypesafe
        )
        {
            result["typesafe"] = new OptionMap
            {
                ["reference"] = Yes,
                ["insertReference"] = Yes,
                ["longContext"] = Yes,
            };
            return result;
        }
        switch (provider)
        {
            case "openai":
                result["openai"] = new OptionMap
                {
                    ["safetyIdentifier"] = GatewayConditions.SafetyIdOverridden,
                    ["promptCacheKey"] = GatewayConditions.PromptCacheKeyCapped,
                };
                break;
            case "google":
                result["google"] = BuildGoogleGenerateContentOptions(spec, "google");
                break;
            case "perplexity":
                result["perplexity"] = new OptionMap { ["mode"] = Yes, ["maxStaleness"] = Yes };
                break;
            case "parallel":
                result["parallel"] = new OptionMap { ["includeExcerpts"] = Yes };
                break;
            case "baseten":
            case "heygen":
            case "liquid":
            case "scaledown":
            case "subquadratic":
                // Decision adapters for these providers accept no provider-specific options.
                break;
        }
        return result;
    }

    private static NamespaceMap BuildExtractionOptionsForProvider(string provider)
    {
        if (provider == "scaledown")
        {
            return new NamespaceMap { ["scaledown"] = new OptionMap { ["threshold"] = Yes } };
        }
        return new NamespaceMap();
    }

    private static NamespaceMap BuildImageOptionsForProvider(string provider)
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "openai":
                result["openai"] = new OptionMap
                {
                    ["quality"] = Yes,
                    ["background"] = Yes,
                    ["outputFormat"] = Yes,
                    ["complexity"] = Yes,
                    ["outputCompression"] = Yes,
                    ["user"] = GatewayConditions.SafetyIdOverridden,
                    ["safetyIdentifier"] = GatewayConditions.SafetyIdOverridden,
                    ["style"] = Yes,
                    ["frameCount"] = Yes,
                    ["frameDurationMs"] = Yes,
                    ["moderation"] = Yes,
                    ["inputFidelity"] = Cond("Image edit requests only."),
                    ["markup"] = Cond("Image edit requests only."),
                };
                break;
            case "meta":
                result["openai"] = new OptionMap
                {
                    ["quality"] = Yes,
                    ["background"] = Yes,
                    ["outputFormat"] = Yes,
                    ["outputCompression"] = Yes,
                    ["user"] = GatewayConditions.SafetyIdOverridden,
                };
                result["meta"] = new OptionMap
                {
                    ["model"] = No,
                    ["user"] = No,
                    ["promptUpsampling"] = GatewayConditions.MetaImagePassthrough,
                };
                break;
            case "azure":
                result["azure"] = new OptionMap
                {
                    ["api"] = Yes,
                    ["autoAspectRatio"] = Yes,
                    ["webGrounding"] = No,
                    ["background"] = Yes,
                };
                break;
            case "bfl":
                result["blackForestLabs"] = new OptionMap
                {
                    ["resolution"] = Unk,
                    ["grounding"] = Unk,
                    ["version"] = Unk,
                    ["mode"] = Unk,
                    ["imagePrompt"] = Unk,
                    ["imagePromptStrength"] = Unk,
                    ["inputImage"] = Unk,
                    ["inputImage2"] = Unk,
                    ["inputImage3"] = Unk,
                    ["inputImage4"] = Unk,
                    ["inputImage5"] = Unk,
                    ["inputImage6"] = Unk,
                    ["inputImage7"] = Unk,
                    ["inputImage8"] = Unk,
                    ["inputImage9"] = Unk,
                    ["inputImage10"] = Unk,
                    ["outputFormat"] = Unk,
                    ["promptUpsampling"] = Unk,
                    ["raw"] = Unk,
                    ["safetyTolerance"] = Unk,
                    ["steps"] = Unk,
                    ["guidance"] = Unk,
                    ["width"] = Unk,
                    ["height"] = Unk,
                    ["pollIntervalMillis"] = Unk,
                    ["pollTimeoutMillis"] = Unk,
                    ["webhookUrl"] = Unk,
                    ["webhookSecret"] = Unk,
                };
                break;
            case "prodia":
                result["prodia"] = new OptionMap
                {
                    ["width"] = Yes,
                    ["height"] = Yes,
                    ["steps"] = Yes,
                    ["loras"] = Yes,
                    ["progressive"] = Yes,
                    ["stylePreset"] = Yes,
                };
                break;
            case "bytedance":
                result["bytedance"] = new OptionMap
                {
                    ["watermark"] = Unk,
                    ["outputFormat"] = Unk,
                    ["size"] = Unk,
                    ["sequentialImageGeneration"] = Unk,
                    ["maxImages"] = Unk,
                    ["optimizePromptMode"] = Unk,
                };
                break;
            case "minimax":
                result["minimax"] = new OptionMap
                {
                    ["area"] = Yes,
                    ["disablePromptEnhanced"] = Cond("Text-to-image requests only."),
                    ["outputCompression"] = Cond("JPEG or WebP output only."),
                    ["outputFormat"] = Yes,
                };
                break;
            case "recraft":
                result["recraft"] = new OptionMap
                {
                    ["background"] = Yes,
                    ["output_compression"] = Yes,
                    ["output_format"] = Yes,
                    ["quality"] = Yes,
                    ["response_format"] = GatewayConditions.RecraftResponseFormatDefault,
                    ["size"] = Yes,
                };
                break;
            case "xai":
            {
                var xaiImg = new OptionMap
                {
                    ["aspect_ratio"] = Yes,
                    ["output_format"] = Cond(
                        "jpeg output is verified at default resolution; requesting png there still returns JPEG."
                    ),
                    ["sync_mode"] = Yes,
                    ["resolution"] = Yes,
                    ["quality"] = Yes,
                    ["user"] = Yes,
                    ["responseFormat"] = Yes,
                    ["storageOptions"] = GatewayConditions.StrippedOnSystem,
                };
                result["xai"] = xaiImg;
                result["spacexai"] = xaiImg;
                break;
            }
            case "topaz":
                result["topaz"] = new OptionMap
                {
                    ["cropToFill"] = Yes,
                    ["enhancementStrength"] = Yes,
                    ["grain"] = Yes,
                    ["grainDensity"] = Yes,
                    ["grainModel"] = Yes,
                    ["grainSize"] = Yes,
                    ["grainStrength"] = Yes,
                    ["inputHeight"] = Yes,
                    ["inputWidth"] = Yes,
                    ["outputFormat"] = Yes,
                    ["outputHeight"] = Yes,
                    ["outputWidth"] = Yes,
                    ["pollIntervalMillis"] = Yes,
                    ["pollTimeoutMillis"] = Yes,
                    ["webhookUrl"] = Yes,
                };
                break;
            default:
                result[provider] = new OptionMap
                {
                    ["background"] = Yes,
                    ["output_compression"] = Yes,
                    ["output_format"] = Yes,
                    ["quality"] = Yes,
                    ["size"] = Yes,
                };
                break;
        }
        return result;
    }

    private static NamespaceMap BuildVideoOptionsForProvider(string provider, GatewayModelSpec spec)
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "alibaba":
                result["alibaba"] = new OptionMap
                {
                    ["audio"] = Yes,
                    ["audioUrl"] = Yes,
                    ["media"] = Yes,
                    ["negativePrompt"] = Yes,
                    ["outputFormat"] = Yes,
                    ["pollIntervalMs"] = Yes,
                    ["pollTimeoutMs"] = Yes,
                    ["promptExtend"] = Yes,
                    ["ratio"] = Yes,
                    ["referenceTaskType"] = Yes,
                    ["referenceUrls"] = Cond(
                        "Reference-to-video generation using the legacy media protocol."
                    ),
                    ["returnLastFrame"] = Yes,
                    ["shotType"] = Yes,
                    ["watermark"] = Yes,
                };
                break;
            case "bfl":
                result["blackForestLabs"] = new OptionMap
                {
                    ["resolution"] = Unk,
                    ["aspectRatio"] = Unk,
                    ["keyframes"] = Unk,
                    ["safetyTolerance"] = Unk,
                    ["draft"] = Unk,
                    ["draftCache"] = Unk,
                    ["version"] = Unk,
                    ["mode"] = Unk,
                };
                break;
            case "bytedance":
                result["bytedance"] = new OptionMap
                {
                    ["watermark"] = Unk,
                    ["generateAudio"] = Unk,
                    ["cameraFixed"] = Unk,
                    ["returnLastFrame"] = Unk,
                    ["serviceTier"] = GatewayConditions.ByteDanceVideoNoFlex,
                    ["draft"] = Unk,
                    ["lastFrameImage"] = Unk,
                    ["referenceImages"] = Unk,
                    ["referenceVideos"] = Unk,
                    ["referenceAudio"] = Unk,
                    ["pollIntervalMs"] = Unk,
                    ["pollTimeoutMs"] = Unk,
                };
                break;
            case "tencent":
            {
                var tencentVideo = new OptionMap
                {
                    ["assets"] = Yes,
                    ["audio"] = Yes,
                    ["characterOrientation"] = Yes,
                    ["elements"] = Yes,
                    ["enhancePrompt"] = Yes,
                    ["enhanceSwitch"] = Yes,
                    ["extInfo"] = Yes,
                    ["externalTaskId"] = Yes,
                    ["inputComplianceCheck"] = Yes,
                    ["inputRegion"] = Yes,
                    ["multiShot"] = Yes,
                    ["negativePrompt"] = Yes,
                    ["offPeak"] = Yes,
                    ["outputComplianceCheck"] = Yes,
                    ["personGeneration"] = Yes,
                    ["referenceVideoType"] = Yes,
                    ["resolution"] = Yes,
                    ["sceneType"] = Yes,
                    ["sessionContext"] = Yes,
                    ["sessionId"] = Yes,
                    ["tasksPriority"] = Yes,
                    ["voices"] = Yes,
                    ["watermark"] = Yes,
                };
                result["tencent"] = tencentVideo;
                break;
            }
            case "vertex":
            {
                var veoOptionMap = new OptionMap
                {
                    ["pollIntervalMs"] = Yes,
                    ["pollTimeoutMs"] = Yes,
                    ["personGeneration"] = Yes,
                    ["negativePrompt"] = Yes,
                    ["generateAudio"] = Yes,
                    ["gcsOutputDirectory"] = GatewayConditions.ByokOnlyResource,
                    ["referenceImages"] = Yes,
                };
                result["googleVertex"] = veoOptionMap;
                result["vertex"] = veoOptionMap;
                break;
            }
            case "heygen":
                result["heygen"] = new OptionMap
                {
                    ["mode"] = Unk,
                    ["resolution"] = Unk,
                    ["promptEnhancement"] = Unk,
                    ["image"] = Unk,
                    ["referenceImages"] = Unk,
                    ["referenceVideos"] = GatewayConditions.HeyGenRefVideos,
                    ["referenceAudio"] = Unk,
                    ["pollIntervalMillis"] = No,
                    ["pollTimeoutMillis"] = No,
                };
                break;
            case "klingai":
                result["klingai"] = new OptionMap
                {
                    ["aspectRatio"] = Unk,
                    ["audio"] = Unk,
                    ["callbackUrl"] = Unk,
                    ["cameraControl"] = Unk,
                    ["cfgScale"] = Unk,
                    ["characterOrientation"] = Unk,
                    ["contents"] = Unk,
                    ["dynamicMasks"] = Unk,
                    ["elementList"] = Unk,
                    ["elements"] = Unk,
                    ["endpoint"] = Unk,
                    ["externalTaskId"] = Unk,
                    ["imageTail"] = Unk,
                    ["keepOriginalSound"] = Unk,
                    ["mode"] = Unk,
                    ["multiPrompt"] = Unk,
                    ["multiShot"] = Unk,
                    ["negativePrompt"] = Unk,
                    ["pollIntervalMs"] = Unk,
                    ["pollTimeoutMs"] = Unk,
                    ["referenceVideoType"] = Unk,
                    ["resolution"] = Unk,
                    ["shotType"] = Unk,
                    ["sound"] = Unk,
                    ["staticMask"] = Unk,
                    ["videoUrl"] = Unk,
                    ["voiceList"] = Unk,
                    ["watermarkEnabled"] = Unk,
                };
                break;
            case "minimax":
                result["minimax"] = new OptionMap
                {
                    ["aigcWatermark"] = Yes,
                    ["pollIntervalMs"] = Yes,
                    ["pollTimeoutMs"] = Yes,
                    ["ratio"] = Yes,
                    ["referenceAudioUrls"] = Yes,
                    ["resolution"] = Yes,
                };
                break;
            case "xai":
            {
                var xaiVideo = new OptionMap
                {
                    ["mode"] = Yes,
                    ["videoUrl"] = Yes,
                    ["referenceImageUrls"] = Yes,
                    ["referenceVoiceIds"] = Yes,
                    ["keyframes"] = Yes,
                    ["storageOptions"] = GatewayConditions.StrippedOnSystem,
                    ["user"] = Yes,
                    ["output"] = GatewayConditions.XaiVideoOutputNoUpload,
                    ["pollIntervalMs"] = Yes,
                    ["pollTimeoutMs"] = Yes,
                    ["resolution"] = Yes,
                };
                result["xai"] = xaiVideo;
                result["spacexai"] = xaiVideo;
                break;
            }
            case "topaz":
                result["topaz"] = new OptionMap
                {
                    ["additionalFilters"] = Yes,
                    ["auto"] = Yes,
                    ["blur"] = Yes,
                    ["compression"] = Yes,
                    ["details"] = Yes,
                    ["fieldOrder"] = Yes,
                    ["filter"] = Cond(
                        "Overrides typed filter settings, including model selection; support depends on the resulting model."
                    ),
                    ["focusFixLevel"] = Yes,
                    ["grain"] = Yes,
                    ["grainSigma"] = Yes,
                    ["grainSize"] = Yes,
                    ["grainType"] = Yes,
                    ["halo"] = Yes,
                    ["noise"] = Yes,
                    ["output"] = Yes,
                    ["preblur"] = Yes,
                    ["prenoise"] = Yes,
                    ["recoverOriginalDetailValue"] = Yes,
                    ["sharpness"] = Yes,
                    ["source"] = Yes,
                    ["videoBitDepth"] = Yes,
                    ["videoCodec"] = Yes,
                    ["videoProfile"] = Yes,
                    ["videoType"] = Yes,
                    ["watermark"] = Yes,
                };
                break;
        }
        if (spec.Providers.Contains("tencent") && spec.Providers.Contains("bytedance"))
        {
            result["bytedance"] = MergeOptions(
                result.TryGetValue("bytedance", out var existingBytedance)
                    ? existingBytedance
                    : new OptionMap(),
                new OptionMap
                {
                    ["watermark"] = GatewayConditions.TencentVideoMapped,
                    ["generateAudio"] = GatewayConditions.TencentVideoMapped,
                }
            );
        }
        return result;
    }

    private static NamespaceMap BuildRealtimeOptionsForProvider(
        string provider,
        GatewayModelSpec spec
    )
    {
        if (provider == "openai" && spec.OpenaiLive)
        {
            return new NamespaceMap
            {
                ["openai"] = new OptionMap
                {
                    // WebRTC data-channel permissions; Gateway Live is WebSocket-only.
                    ["client"] = No,
                    ["delegation"] = Yes,
                    ["input"] = Yes,
                    ["speechEagerness"] = Yes,
                    ["store"] = GatewayConditions.StoreForcedFalse,
                    ["voice"] = Yes,
                },
            };
        }
        if (provider == "google")
        {
            return new NamespaceMap
            {
                ["google"] = new OptionMap
                {
                    ["translationConfig"] = No,
                    ["thinkingConfig"] = spec.Reasoning == true,
                    ["defaultToolBehavior"] =
                        spec.Reasoning == true
                            ? Cond("Background-reasoning Live models accept only NON_BLOCKING.")
                            : true,
                },
            };
        }
        // Standard OpenAI Realtime, ElevenLabs Realtime, and xAI Realtime accept no upstream providerOptions schema keys.
        return new NamespaceMap();
    }

    private static NamespaceMap BuildRerankingOptionsForProvider(string provider)
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "cohere":
                result["cohere"] = new OptionMap
                {
                    ["maxTokensPerDoc"] = Yes,
                    ["priority"] = Yes,
                    ["relevantSpans"] = Yes,
                };
                break;
            case "bedrock":
            {
                var bedrockRerank = new OptionMap
                {
                    ["nextToken"] = Yes,
                    ["additionalModelRequestFields"] = Yes,
                };
                result["amazonBedrock"] = bedrockRerank;
                result["bedrock"] = bedrockRerank;
                break;
            }
            case "voyage":
                result["voyage"] = new OptionMap
                {
                    ["returnDocuments"] = Unk,
                    ["truncation"] = Unk,
                };
                break;
        }
        return result;
    }

    private static NamespaceMap BuildSpeechOptionsForProvider(string provider)
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "assemblyai":
                result["assemblyai"] = new OptionMap
                {
                    ["bitRate"] = Cond("MP3 output only."),
                    ["container"] = Cond("Requires a pcm_* encoding."),
                    ["encoding"] = Yes,
                    ["sampleRate"] = Yes,
                };
                break;
            case "elevenlabs":
                result["elevenlabs"] = new OptionMap
                {
                    ["applyLanguageTextNormalization"] = Yes,
                    ["applyTextNormalization"] = Yes,
                    ["compositionPlan"] = No,
                    ["dialogue"] = No,
                    ["durationSeconds"] = No,
                    ["enableLogging"] = Yes,
                    ["forceInstrumental"] = No,
                    ["inputs"] = Cond("Non-streaming text-to-dialogue only."),
                    ["languageCode"] = Yes,
                    ["loop"] = No,
                    ["musicLengthMs"] = No,
                    ["nextRequestIds"] = Yes,
                    ["nextText"] = Yes,
                    ["previousRequestIds"] = Yes,
                    ["previousText"] = Yes,
                    ["promptInfluence"] = No,
                    ["pronunciationDictionaryLocators"] = Yes,
                    ["seed"] = Yes,
                    ["streaming"] = Cond("Streaming speech only."),
                    ["voiceSettings"] = Yes,
                    ["withTimestamps"] = Yes,
                };
                break;
            case "fish-audio":
                result["fishAudio"] = new OptionMap
                {
                    ["chunkLength"] = Yes,
                    ["conditionOnPreviousChunks"] = Yes,
                    ["earlyStopThreshold"] = Yes,
                    ["features"] = Yes,
                    ["latency"] = Yes,
                    ["maxNewTokens"] = Yes,
                    ["minChunkLength"] = Yes,
                    ["mp3Bitrate"] = Cond("MP3 output only."),
                    ["normalize"] = Yes,
                    ["normalizeLoudness"] = Yes,
                    ["opusBitrate"] = Cond("Opus output only."),
                    ["referenceId"] = Cond(
                        "A string selects one voice; arrays require a multi-speaker S2 Pro model and speaker tokens in the prompt."
                    ),
                    ["repetitionPenalty"] = Yes,
                    ["sampleRate"] = Yes,
                    ["temperature"] = Yes,
                    ["topP"] = Yes,
                    ["volume"] = Yes,
                };
                break;
            case "google":
                result["google"] = new OptionMap
                {
                    ["speechMetadata"] = Yes,
                    ["turns"] = Yes,
                    ["multiSpeakerVoiceConfig"] = Yes,
                };
                break;
            case "vertex":
            {
                var speechOptionMap = new OptionMap
                {
                    ["speechMetadata"] = Yes,
                    ["turns"] = Yes,
                    ["multiSpeakerVoiceConfig"] = Yes,
                };
                result["googleVertex"] = speechOptionMap;
                result["vertex"] = speechOptionMap;
                result["google"] = speechOptionMap;
                break;
            }
            case "azure":
                result["azure"] = new OptionMap
                {
                    ["api"] = Yes,
                    ["style"] = Cond("Supported styles depend on the selected voice and model."),
                    ["styleDegree"] = Cond("Requires a supported speaking style."),
                };
                break;
            case "inworld":
                result["inworld"] = new OptionMap
                {
                    ["sampleRate"] = Yes,
                    ["bitRate"] = Cond("Applies to compressed formats (MP3 and OGG_OPUS) only."),
                    ["deliveryMode"] = Yes,
                    ["temperature"] = No,
                    ["timestampType"] = Yes,
                    ["applyTextNormalization"] = Yes,
                    ["enhanceGeneration"] = Yes,
                    ["synthesisContext"] = Yes,
                    ["enableCustomPronunciation"] = Yes,
                    ["pronunciationDictionarySettings"] = Yes,
                    ["lipsyncConfig"] = Yes,
                };
                break;
            case "mistral":
                result["mistral"] = new OptionMap
                {
                    ["expressiveness"] = Yes,
                    ["phonemeHints"] = Yes,
                    ["refAudio"] = Cond("Reference audio must be at most 30 seconds long."),
                };
                break;
            case "openai":
                result["openai"] = new OptionMap { ["instructions"] = Yes, ["speed"] = Yes };
                break;
            case "xai":
                // Note: Gateway does NOT fold `spacexai` -> `xai` on speech endpoints.
                result["xai"] = new OptionMap
                {
                    ["sampleRate"] = Yes,
                    ["bitRate"] = Cond("Only supported for MP3 output."),
                    ["optimizeStreamingLatency"] = Yes,
                    ["textNormalization"] = Yes,
                    ["withTimestamps"] = Yes,
                    ["replace"] = Yes,
                };
                break;
        }
        return result;
    }

    private static NamespaceMap BuildTranscriptionOptionsForProvider(string provider)
    {
        var result = new NamespaceMap();
        switch (provider)
        {
            case "assemblyai":
                result["assemblyai"] = new OptionMap
                {
                    ["audioEndAt"] = Yes,
                    ["audioStartFrom"] = Yes,
                    ["autoChapters"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["autoHighlights"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["boostParam"] = No,
                    ["contentSafety"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["contentSafetyConfidence"] = Yes,
                    ["customSpelling"] = Yes,
                    ["disfluencies"] = Yes,
                    ["domain"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["entityDetection"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["filterProfanity"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["formatText"] = Yes,
                    ["iabCategories"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["keytermsPrompt"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["languageCode"] = Yes,
                    ["languageConfidenceThreshold"] = Yes,
                    ["languageDetection"] = Yes,
                    ["languageDetectionOptions"] = Yes,
                    ["multichannel"] = Yes,
                    ["prompt"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["punctuate"] = Yes,
                    ["redactPii"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["redactPiiAudio"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["redactPiiAudioOptions"] = Cond("Requires redactPiiAudio (BYOK)."),
                    ["redactPiiAudioQuality"] = Yes,
                    ["redactPiiPolicies"] = Yes,
                    ["redactPiiReturnUnredacted"] = Cond("Requires redactPii (BYOK)."),
                    ["redactPiiSub"] = Yes,
                    ["redactStaticEntities"] = Cond("Requires redactPii (BYOK)."),
                    ["removeAudioTags"] = Yes,
                    ["sentimentAnalysis"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["speakerLabels"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["speakerOptions"] = Yes,
                    ["speakersExpected"] = Yes,
                    ["speechThreshold"] = Yes,
                    ["streaming"] = No,
                    ["summarization"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["summaryModel"] = Yes,
                    ["summaryType"] = Yes,
                    ["temperature"] = Yes,
                    ["webhookAuthHeaderName"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["webhookAuthHeaderValue"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["webhookUrl"] = GatewayConditions.AssemblyAiBilledAddon,
                    ["wordBoost"] = No,
                };
                break;
            case "elevenlabs":
                result["elevenlabs"] = new OptionMap
                {
                    ["diarize"] = Yes,
                    ["fileFormat"] = Yes,
                    ["languageCode"] = Yes,
                    ["numSpeakers"] = Yes,
                    ["sourceUrl"] = Yes,
                    ["streaming"] = No,
                    ["tagAudioEvents"] = Yes,
                    ["timestampsGranularity"] = Yes,
                };
                break;
            case "fish-audio":
                result["fishAudio"] = new OptionMap
                {
                    ["ignoreTimestamps"] = Yes,
                    ["language"] = Cond("A hint only; automatic detection remains authoritative."),
                };
                break;
            case "google":
                result["google"] = new OptionMap
                {
                    ["languageCodes"] = Yes,
                    ["customVocabulary"] = Yes,
                    ["wordTimestamp"] = Yes,
                    ["diarization"] = Yes,
                    ["mode"] = Yes,
                    ["streaming"] = Yes,
                };
                break;
            case "azure":
                result["azure"] = new OptionMap
                {
                    ["api"] = Yes,
                    ["language"] = Cond("Requires the MAI streaming API override."),
                    ["timestamps"] = Yes,
                    ["transcribeStyle"] = Yes,
                    ["locales"] = Yes,
                    ["diarization"] = Yes,
                    ["phraseList"] = Yes,
                };
                break;
            case "inworld":
                result["inworld"] = new OptionMap
                {
                    ["audioEncoding"] = Yes,
                    ["language"] = Cond(
                        "A hint only. The model detects the spoken language without returning a language code."
                    ),
                    ["sampleRate"] = Yes,
                    ["numberOfChannels"] = Yes,
                    ["prompts"] = Yes,
                    ["includeWordTimestamps"] = Yes,
                    ["voiceProfile"] = Yes,
                };
                break;
            case "mistral":
                result["mistral"] = new OptionMap
                {
                    ["contextBias"] = Yes,
                    ["diarize"] = Yes,
                    ["language"] = Yes,
                    ["returnLanguage"] = Cond("Only supported when language is not pinned."),
                    ["speakerReferences"] = No,
                    ["targetStreamingDelayMs"] = No,
                    ["temperature"] = Yes,
                    ["timestampGranularities"] = Cond("Supported granularities: segment."),
                    ["turnDetection"] = No,
                };
                break;
            case "openai":
                result["openai"] = new OptionMap
                {
                    ["include"] = Yes,
                    ["language"] = Yes,
                    ["languages"] = Yes,
                    ["keywords"] = Yes,
                    ["prompt"] = Yes,
                    ["temperature"] = Yes,
                    ["timestampGranularities"] = Yes,
                    ["responseFormat"] = Yes,
                    ["chunkingStrategy"] = Yes,
                    ["streaming"] = Yes,
                };
                break;
            case "xai":
                // Note: Gateway does NOT fold `spacexai` -> `xai` on transcription endpoints.
                result["xai"] = new OptionMap
                {
                    ["audioFormat"] = Cond(
                        "Opus encoding is supported for streaming requests only."
                    ),
                    ["channels"] = Yes,
                    ["diarize"] = Yes,
                    ["fillerWords"] = Yes,
                    ["format"] = Cond(
                        "Requires language and a request/response transcription request."
                    ),
                    ["keyterm"] = Yes,
                    ["language"] = Yes,
                    ["multichannel"] = Yes,
                    ["sampleRate"] = Yes,
                    ["streaming"] = Cond("Only supported for streaming transcription."),
                    ["vadThreshold"] = Yes,
                };
                break;
        }
        return result;
    }

    // ---------------------------------------------------------------------------
    // Unified entry builder
    // ---------------------------------------------------------------------------

    /**
     * Builds a `GatewayModelCatalogEntry` from a compact per-model spec, combining
     * Gateway-level options with every serving/reconciled upstream provider
     * namespace and applying per-model overrides.
     */
    /// <summary>
    /// Builds a <see cref="GatewayModelCatalogEntry"/> from a compact per-model spec, combining Gateway-level options
    /// with every serving or reconciled upstream provider namespace and applying per-model overrides. Maps to
    /// <c>buildGatewayModelEntry</c>.
    /// </summary>
    /// <param name="modelId">Gateway model id.</param>
    /// <param name="type">Model type.</param>
    /// <param name="rowSpec">Compact spec of the model.</param>
    public static GatewayModelCatalogEntry BuildGatewayModelEntry(
        string modelId,
        GatewayModelType type,
        GatewayModelRowSpec rowSpec
    )
    {
        // The member model, and with it the accepted options, is chosen per request.
        if (rowSpec.Router)
        {
            return new GatewayModelCatalogEntry(
                type,
                [],
                new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>()
            );
        }

        var spec = new GatewayModelSpec
        {
            Type = type,
            Providers = rowSpec.Providers,
            Variant = rowSpec.Variant,
            Reasoning = rowSpec.Reasoning,
            Fast = rowSpec.Fast,
            Tiers = rowSpec.Tiers,
            AutoCache = rowSpec.AutoCache,
            GeminiInteractions = rowSpec.GeminiInteractions,
            BedrockMantle = rowSpec.BedrockMantle,
            BedrockAnthropic = rowSpec.BedrockAnthropic,
            VertexAnthropic = rowSpec.VertexAnthropic,
            VertexMaas = rowSpec.VertexMaas,
            VertexXai = rowSpec.VertexXai,
            AzureDeepSeek = rowSpec.AzureDeepSeek,
            AzureMai = rowSpec.AzureMai,
            AzureTypesafe = rowSpec.AzureTypesafe,
            OpenaiLive = rowSpec.OpenaiLive,
            Overrides = rowSpec.Overrides,
        };
        var namespaces = new NamespaceMap { ["gateway"] = BuildGatewayNamespaceOptions(spec) };

        if (spec.Type == GatewayModelType.Language)
        {
            var isAnthropicFamily =
                spec.Providers.Contains("anthropic")
                || spec.BedrockAnthropic
                || spec.VertexAnthropic
                || spec.Providers.Contains("claudeaws");
            var isClaude5Or55 =
                modelId.StartsWith("anthropic/claude-fable-5", StringComparison.Ordinal)
                || modelId.StartsWith("anthropic/claude-opus-5", StringComparison.Ordinal)
                || modelId.StartsWith("anthropic/claude-sonnet-5.5", StringComparison.Ordinal)
                || modelId.StartsWith("anthropic/claude-haiku-5.5", StringComparison.Ordinal);
            var anthropicMultiProvider = spec.Providers.Count > 1;

            if (isAnthropicFamily)
            {
                var anthropicOpts = MergeOptions(
                    BuildAnthropicLanguageOptions(spec, anthropicMultiProvider, isClaude5Or55),
                    OverridesFor(spec, "anthropic")
                );
                namespaces["anthropic"] = anthropicOpts;
                if (spec.BedrockAnthropic)
                {
                    namespaces["bedrock"] = BuildBedrockAnthropicNamespaceOptions(anthropicOpts);
                }

                if (spec.VertexAnthropic)
                {
                    var vertexAnthropicOpts = BuildVertexAnthropicNamespaceOptions(anthropicOpts);
                    namespaces["googleVertex"] = vertexAnthropicOpts;
                    namespaces["vertex"] = vertexAnthropicOpts;
                }

                if (spec.Providers.Contains("claudeaws"))
                {
                    var claudeAwsOpts = BuildClaudeAwsNamespaceOptions(anthropicOpts);
                    namespaces["claudeaws"] = claudeAwsOpts;
                    namespaces["anthropic-aws"] = claudeAwsOpts;
                }
            }

            foreach (var provider in spec.Providers)
            {
                if (
                    provider == "anthropic"
                    || provider == "claudeaws"
                    || (provider == "bedrock" && spec.BedrockAnthropic)
                    || (provider == "vertex" && spec.VertexAnthropic)
                )
                {
                    continue;
                }

                switch (provider)
                {
                    case "openai":
                        namespaces["openai"] = BuildOpenAILanguageOptions(spec, "openai");
                        break;
                    case "azure":
                        if (spec.AzureDeepSeek)
                        {
                            namespaces["azure"] = BuildDeepSeekLanguageOptions(spec, true);
                            namespaces["openai"] = new OptionMap
                            {
                                ["reasoningEffort"] =
                                    spec.Reasoning == true
                                        ? GatewayConditions.AzureDeepSeekOpenAICopy
                                        : No,
                                ["reasoningSummary"] = GatewayConditions.AzureDeepSeekOpenAICopy,
                                ["strictJsonSchema"] = GatewayConditions.AzureDeepSeekOpenAICopy,
                                ["user"] = GatewayConditions.AzureDeepSeekOpenAICopy,
                            };
                        }
                        else
                        {
                            namespaces["azure"] = BuildOpenAILanguageOptions(spec, "azure");
                            if (!namespaces.ContainsKey("openai"))
                            {
                                namespaces["openai"] = BuildOpenAILanguageOptions(spec, "openai");
                            }
                        }

                        break;
                    case "bedrock":
                        if (spec.BedrockMantle)
                        {
                            if (!namespaces.ContainsKey("openai"))
                            {
                                namespaces["openai"] = BuildOpenAILanguageOptions(spec, "mantle");
                            }
                        }
                        else
                        {
                            var converse = BuildBedrockConverseOptions(spec);
                            namespaces["amazonBedrock"] = converse;
                            namespaces["bedrock"] = converse;
                        }

                        break;
                    case "google":
                        namespaces["google"] = spec.GeminiInteractions
                            ? BuildGoogleInteractionsOptions(spec)
                            : BuildGoogleGenerateContentOptions(spec, "google");
                        break;
                    case "vertex":
                        if (spec.GeminiInteractions)
                        {
                            // Interactions adapter reads `google` only, even when served by Vertex.
                            namespaces["google"] = BuildGoogleInteractionsOptions(spec);
                        }
                        else if (spec.VertexMaas)
                        {
                            var maasOpts = BuildOpenAICompatibleLanguageOptions(
                                spec,
                                new OptionMap { ["chat_template_kwargs"] = spec.Reasoning == true }
                            );
                            namespaces["vertex"] = maasOpts;
                            namespaces["openaiCompatible"] = maasOpts;
                        }
                        else if (spec.VertexXai)
                        {
                            var vxaiOpts = BuildOpenAICompatibleLanguageOptions(spec);
                            namespaces["googleVertex"] = vxaiOpts;
                            namespaces["openaiCompatible"] = vxaiOpts;
                        }
                        else
                        {
                            var vertexGemini = BuildGoogleGenerateContentOptions(spec, "vertex");
                            namespaces["googleVertex"] = vertexGemini;
                            namespaces["vertex"] = vertexGemini;
                            if (!namespaces.ContainsKey("google"))
                            {
                                namespaces["google"] = BuildGoogleGenerateContentOptions(
                                    spec,
                                    "google"
                                );
                            }
                        }

                        break;
                    case "xai":
                    {
                        var xaiOpts = BuildXaiLanguageOptions(spec);
                        namespaces["xai"] = xaiOpts;
                        namespaces["spacexai"] = xaiOpts;
                        break;
                    }

                    case "alibaba":
                        namespaces["alibaba"] = BuildAlibabaLanguageOptions(spec);
                        break;
                    case "deepseek":
                        namespaces["deepseek"] = BuildDeepSeekLanguageOptions(spec, false);
                        break;
                    case "mistral":
                        namespaces["mistral"] = BuildMistralLanguageOptions(spec);
                        break;
                    case "cohere":
                        namespaces["cohere"] = BuildCohereLanguageOptions(spec);
                        break;
                    case "perplexity":
                        namespaces["perplexity"] = BuildPerplexityLanguageOptions(spec);
                        break;
                    case "groq":
                        namespaces["groq"] = BuildGroqLanguageOptions(spec);
                        break;
                    case "fireworks":
                        namespaces["fireworks"] = BuildFireworksLanguageOptions(spec);
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    case "deepinfra":
                        namespaces["deepinfra"] = BuildDeepInfraLanguageOptions(spec);
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    case "cerebras":
                        namespaces["cerebras"] = BuildCerebrasLanguageOptions(spec);
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    case "moonshotai":
                        namespaces["moonshotai"] = BuildMoonshotAiLanguageOptions(spec);
                        break;
                    case "minimax":
                    {
                        var mmOpts = BuildMiniMaxLanguageOptions(spec);
                        namespaces["minimax"] = mmOpts;
                        if (!namespaces.ContainsKey("anthropic"))
                        {
                            namespaces["anthropic"] = mmOpts;
                        }

                        break;
                    }

                    case "zai":
                        namespaces["zai"] = BuildZaiLanguageOptions(spec);
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    case "friendli":
                    {
                        var friendliOpts = BuildFriendliLanguageOptions(spec);
                        namespaces["friendli"] = friendliOpts;
                        namespaces["friendliai"] = friendliOpts;
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    }

                    case "meta":
                        namespaces["openai"] = BuildOpenAILanguageOptions(spec, "meta");
                        break;
                    case "humansand":
                        namespaces["openai"] = BuildOpenAILanguageOptions(spec, "humansand");
                        break;
                    case "sakana":
                        namespaces["openai"] = BuildOpenAILanguageOptions(spec, "sakana");
                        break;
                    case "quiverai":
                        namespaces["quiverai"] = BuildOpenResponsesLanguageOptions(spec);
                        break;
                    case "stealth":
                        namespaces["stealth"] = new OptionMap
                        {
                            ["safetyIdentifier"] = GatewayConditions.StealthPolicyAllowlisted,
                            ["user"] = GatewayConditions.StealthPolicyAllowlisted,
                        };
                        break;
                    case "reflection":
                    {
                        var reflOpts = BuildOpenAICompatibleLanguageOptions(
                            spec,
                            new OptionMap
                            {
                                ["safety_identifier"] = GatewayConditions.SafetyIdOverridden,
                            }
                        );
                        namespaces["reflection"] = reflOpts;
                        namespaces["openaiCompatible"] = BuildOpenAICompatibleLanguageOptions(spec);
                        break;
                    }

                    default:
                    {
                        var compatOpts = BuildOpenAICompatibleLanguageOptions(spec);
                        namespaces[provider] = compatOpts;
                        var camel = ToCamelCase(provider);
                        if (camel != provider)
                        {
                            namespaces[camel] = compatOpts;
                        }

                        namespaces["openaiCompatible"] = compatOpts;
                        break;
                    }
                }
            }
        }
        else
        {
            foreach (var provider in spec.Providers)
            {
                var built = spec.Type switch
                {
                    GatewayModelType.Embedding => BuildEmbeddingOptionsForProvider(provider, spec),
                    GatewayModelType.Decision => BuildDecisionOptionsForProvider(provider, spec),
                    GatewayModelType.Extraction => BuildExtractionOptionsForProvider(provider),
                    GatewayModelType.Image => BuildImageOptionsForProvider(provider),
                    GatewayModelType.Video => BuildVideoOptionsForProvider(provider, spec),
                    GatewayModelType.Realtime => BuildRealtimeOptionsForProvider(provider, spec),
                    GatewayModelType.Reranking => BuildRerankingOptionsForProvider(provider),
                    GatewayModelType.Speech => BuildSpeechOptionsForProvider(provider),
                    GatewayModelType.Transcription => BuildTranscriptionOptionsForProvider(
                        provider
                    ),
                    _ => new NamespaceMap(),
                };
                foreach (var pair in built)
                {
                    namespaces[pair.Key] = namespaces.TryGetValue(pair.Key, out var existing)
                        ? MergeOptions(existing, pair.Value)
                        : pair.Value;
                }
            }
        }

        // Apply per-model overrides cleanly on top of base profiles.
        if (spec.Overrides is { } overrides)
        {
            foreach (var pair in overrides)
            {
                namespaces[pair.Key] = MergeOptions(
                    namespaces.TryGetValue(pair.Key, out var existing) ? existing : new OptionMap(),
                    OverridesFor(spec, pair.Key)
                );
            }

            // Mirror xai overrides onto spacexai alias when present.
            if (
                overrides.ContainsKey("xai")
                && namespaces.TryGetValue("spacexai", out var spacexai)
                && !overrides.ContainsKey("spacexai")
            )
            {
                namespaces["spacexai"] = MergeOptions(spacexai, OverridesFor(spec, "xai"));
            }

            // Mirror google overrides onto vertex/googleVertex for generateContent models.
            if (
                overrides.ContainsKey("google")
                && !spec.GeminiInteractions
                && namespaces.TryGetValue("vertex", out var vertexNs)
                && !overrides.ContainsKey("vertex")
            )
            {
                var vertexSafe = OverridesFor(spec, "google")!
                    .Where(pair =>
                        pair.Key != "serviceTier"
                        && pair.Key != "sharedRequestType"
                        && pair.Key != "labels"
                        && pair.Key != "audioTimestamp"
                        && pair.Key != "streamFunctionCallArguments"
                    )
                    .ToList();
                namespaces["vertex"] = MergeOptions(vertexNs, vertexSafe);
                if (
                    namespaces.TryGetValue("googleVertex", out var googleVertexNs)
                    && !overrides.ContainsKey("googleVertex")
                )
                {
                    namespaces["googleVertex"] = MergeOptions(googleVertexNs, vertexSafe);
                }
            }

            // Mirror openai overrides onto azure for Azure OpenAI models (preserving azure precedence).
            if (
                overrides.ContainsKey("openai")
                && namespaces.TryGetValue("azure", out var azureNs)
                && !spec.AzureDeepSeek
                && !spec.AzureMai
                && !overrides.ContainsKey("azure")
            )
            {
                var azureSafe = OverridesFor(spec, "openai")!
                    .Where(pair => pair.Key != "serviceTier")
                    .ToList();
                namespaces["azure"] = MergeOptions(azureNs, azureSafe);
            }
        }

        var providerOptions = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>>(
            StringComparer.Ordinal
        );
        foreach (var pair in namespaces)
        {
            providerOptions[pair.Key] = pair.Value.ToDictionary(
                option => option.Key,
                option => option.Value.Value,
                StringComparer.Ordinal
            );
        }

        return new GatewayModelCatalogEntry(spec.Type, spec.Providers, providerOptions);
    }
}
