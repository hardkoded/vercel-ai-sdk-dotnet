---
title: "Vercel.AI.Perplexity"
description: "Public types in the `Vercel.AI.Perplexity` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Perplexity"
---

[API reference](/api/)

Public types in the `Vercel.AI.Perplexity` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [PerplexityBuiltinSkill](/api/Vercel.AI.Perplexity/PerplexityBuiltinSkill/) | A built-in skill. |
| [PerplexityConnectorTool](/api/Vercel.AI.Perplexity/PerplexityConnectorTool/) | The connector native tool. |
| [PerplexityDecisionCapabilities](/api/Vercel.AI.Perplexity/PerplexityDecisionCapabilities/) | Decision capabilities of a Perplexity model. Upstream DecisionCapabilities of perplexity-model-catalog.ts. |
| [PerplexityDecisionModel](/api/Vercel.AI.Perplexity/PerplexityDecisionModel/) | Answers questions through the Perplexity Decisions API (POST {base}/v1/decisions). Boolean questions are sent as native noul questions. Probabilities and scores keep full precision. Provider options mode (web_grounding) and maxStaleness enable web-grounded decisions. |
| [PerplexityDecisionModelOptions](/api/Vercel.AI.Perplexity/PerplexityDecisionModelOptions/) | Call-level options of Perplexity decision models. Assign it to ProviderOptions as it is. Maps to PerplexityDecisionModelOptions of perplexity-decision-model-options.ts. |
| [PerplexityEmbeddingCapabilities](/api/Vercel.AI.Perplexity/PerplexityEmbeddingCapabilities/) | Embedding capabilities of a Perplexity model. Upstream EmbeddingCapabilities of perplexity-model-catalog.ts. |
| [PerplexityEmbeddingModel](/api/Vercel.AI.Perplexity/PerplexityEmbeddingModel/) | Perplexity embeddings at {base}/v1/embeddings. Perplexity returns quantized vectors as base64, so the model decodes base64_int8 (the default) or base64_binary into numbers. |
| [PerplexityEmbeddingModelOptions](/api/Vercel.AI.Perplexity/PerplexityEmbeddingModelOptions/) | Perplexity embedding options. Assign it to ProviderOptions as it is. Maps to PerplexityEmbeddingModelOptions of perplexity-embedding-model-options.ts. |
| [PerplexityFetchUrlTool](/api/Vercel.AI.Perplexity/PerplexityFetchUrlTool/) | The fetch_url native tool. |
| [PerplexityFinanceSearchTool](/api/Vercel.AI.Perplexity/PerplexityFinanceSearchTool/) | The finance_search native tool. |
| [PerplexityInlineSkill](/api/Vercel.AI.Perplexity/PerplexityInlineSkill/) | A skill defined in the request. |
| [PerplexityLanguageModel](/api/Vercel.AI.Perplexity/PerplexityLanguageModel/) | Perplexity Agent API language model. Generate and stream requests post to /v1/agent. Sonar PDF input, video input, and image or video results have no Agent API equivalent and are not mapped. |
| [PerplexityLanguageModelOptions](/api/Vercel.AI.Perplexity/PerplexityLanguageModelOptions/) | Perplexity Agent API options. Assign it to ProviderOptions as it is. Maps to PerplexityLanguageModelOptions of perplexity-language-model-options.ts. |
| [PerplexityLanguageSamplingCapabilities](/api/Vercel.AI.Perplexity/PerplexityLanguageSamplingCapabilities/) | Sampling capabilities of a Perplexity language model. Upstream LanguageCapabilities.sampling, which also declares the options the Agent API does not take. |
| [PerplexityMcpTool](/api/Vercel.AI.Perplexity/PerplexityMcpTool/) | The mcp native tool. |
| [PerplexityModelCapabilitiesLookup](/api/Vercel.AI.Perplexity/PerplexityModelCapabilitiesLookup/) | Public model capability lookup. Upstream perplexityModelCapabilities. |
| [PerplexityNativeTool](/api/Vercel.AI.Perplexity/PerplexityNativeTool/) | A native Agent API tool. Maps to nativeToolSchema. |
| [PerplexityPeopleSearchTool](/api/Vercel.AI.Perplexity/PerplexityPeopleSearchTool/) | The people_search native tool. |
| [PerplexityProvider](/api/Vercel.AI.Perplexity/PerplexityProvider/) | Perplexity provider. Language generation uses the Agent API at {base}/v1/agent. Embeddings use {base}/v1/embeddings. Preset ids are fast, low, medium, high, and xhigh; any other id is sent as a model id. Legacy Sonar model ids are not aliased and Sonar provider options are not translated. Sonar PDF input, video input, and image or video results have no Agent API equivalent. |
| [PerplexityProviderOptions](/api/Vercel.AI.Perplexity/PerplexityProviderOptions/) | Known options accepted under providerOptions.perplexity. Upstream perplexityProviderOptions. |
| [PerplexityReasoningOptions](/api/Vercel.AI.Perplexity/PerplexityReasoningOptions/) | Agent API reasoning configuration. |
| [PerplexitySandboxTool](/api/Vercel.AI.Perplexity/PerplexitySandboxTool/) | The sandbox native tool. |
| [PerplexityServiceCollectionExtensions](/api/Vercel.AI.Perplexity/PerplexityServiceCollectionExtensions/) | Registers PerplexityProvider. |
| [PerplexitySkill](/api/Vercel.AI.Perplexity/PerplexitySkill/) | An Agent API skill. |
| [PerplexityUserLocation](/api/Vercel.AI.Perplexity/PerplexityUserLocation/) | Approximate location of the user of the Perplexity web search tool. |
| [PerplexityWebSearchFilters](/api/Vercel.AI.Perplexity/PerplexityWebSearchFilters/) | Filters of the Perplexity web search tool. |
| [PerplexityWebSearchTool](/api/Vercel.AI.Perplexity/PerplexityWebSearchTool/) | The web_search native tool. |

## Enums

| Type | Summary |
| --- | --- |
| [PerplexityBuiltinSkillName](/api/Vercel.AI.Perplexity/PerplexityBuiltinSkillName/) | Name of a built-in Perplexity skill. |
| [PerplexityDecisionMode](/api/Vercel.AI.Perplexity/PerplexityDecisionMode/) | How a Perplexity decision model gathers evidence. Maps to the mode enum. |
| [PerplexityEncodingFormat](/api/Vercel.AI.Perplexity/PerplexityEncodingFormat/) | Encoding format of Perplexity embeddings. |
| [PerplexityReasoningEffort](/api/Vercel.AI.Perplexity/PerplexityReasoningEffort/) | Agent API reasoning effort. |
| [PerplexitySearchContextSize](/api/Vercel.AI.Perplexity/PerplexitySearchContextSize/) | Amount of search context. |
| [PerplexitySearchRecency](/api/Vercel.AI.Perplexity/PerplexitySearchRecency/) | Search recency filter of the Perplexity web search tool. |
