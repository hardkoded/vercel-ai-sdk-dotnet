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
| [PerplexityDecisionCapabilities](/api/Vercel.AI.Perplexity/PerplexityDecisionCapabilities/) | Decision capabilities of a Perplexity model. Upstream DecisionCapabilities of perplexity-model-catalog.ts. |
| [PerplexityDecisionModel](/api/Vercel.AI.Perplexity/PerplexityDecisionModel/) | Answers questions through the Perplexity Decisions API (POST {base}/v1/decisions). Boolean questions are sent as native noul questions. Probabilities and scores keep full precision. Provider options mode (webgrounding) and maxStaleness enable web-grounded decisions. |
| [PerplexityDecisionModelOptions](/api/Vercel.AI.Perplexity/PerplexityDecisionModelOptions/) | Call-level options of Perplexity decision models. Assign it to ProviderOptions as it is. Maps to PerplexityDecisionModelOptions of perplexity-decision-model-options.ts. |
| [PerplexityEmbeddingCapabilities](/api/Vercel.AI.Perplexity/PerplexityEmbeddingCapabilities/) | Embedding capabilities of a Perplexity model. Upstream EmbeddingCapabilities of perplexity-model-catalog.ts. |
| [PerplexityEmbeddingModel](/api/Vercel.AI.Perplexity/PerplexityEmbeddingModel/) | Perplexity embeddings at {base}/v1/embeddings. Perplexity returns quantized vectors as base64, so the model decodes base64int8 (the default) or base64binary into numbers. |
| [PerplexityLanguageModel](/api/Vercel.AI.Perplexity/PerplexityLanguageModel/) | Perplexity Agent API language model. Generate and stream requests post to /v1/agent. Sonar PDF input, video input, and image or video results have no Agent API equivalent and are not mapped. |
| [PerplexityLanguageSamplingCapabilities](/api/Vercel.AI.Perplexity/PerplexityLanguageSamplingCapabilities/) | Sampling capabilities of a Perplexity language model. Upstream LanguageCapabilities.sampling, which also declares the options the Agent API does not take. |
| [PerplexityModelCapabilitiesLookup](/api/Vercel.AI.Perplexity/PerplexityModelCapabilitiesLookup/) | Public model capability lookup. Upstream perplexityModelCapabilities. |
| [PerplexityProvider](/api/Vercel.AI.Perplexity/PerplexityProvider/) | Perplexity provider. Language generation uses the Agent API at {base}/v1/agent. Embeddings use {base}/v1/embeddings. Preset ids are fast, low, medium, high, and xhigh; any other id is sent as a model id. Legacy Sonar model ids are not aliased and Sonar provider options are not translated. Sonar PDF input, video input, and image or video results have no Agent API equivalent. |
| [PerplexityProviderOptions](/api/Vercel.AI.Perplexity/PerplexityProviderOptions/) | Known options accepted under providerOptions.perplexity. Upstream perplexityProviderOptions. |
| [PerplexityServiceCollectionExtensions](/api/Vercel.AI.Perplexity/PerplexityServiceCollectionExtensions/) | Registers PerplexityProvider. |

## Enums

| Type | Summary |
| --- | --- |
| [PerplexityDecisionMode](/api/Vercel.AI.Perplexity/PerplexityDecisionMode/) | How a Perplexity decision model gathers evidence. Maps to the mode enum. |
