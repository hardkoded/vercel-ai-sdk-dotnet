---
title: "Vercel.AI.TogetherAI"
description: "Public types in the `Vercel.AI.TogetherAI` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.TogetherAI"
---

[API reference](/api/)

Public types in the `Vercel.AI.TogetherAI` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [TogetherAIEmbeddingCapabilities](/api/Vercel.AI.TogetherAI/TogetherAIEmbeddingCapabilities/) | Embedding capabilities of a Together AI model. Upstream spreads maxTokens into capabilities.embedding. |
| [TogetherAIImageCapabilities](/api/Vercel.AI.TogetherAI/TogetherAIImageCapabilities/) | Image capabilities of a Together AI model. Maps to the catalog's ImageCapabilities. |
| [TogetherAIImageModel](/api/Vercel.AI.TogetherAI/TogetherAIImageModel/) | Together image generation. Posts /images/generations with width, height, and base64 output. |
| [TogetherAIImageModelOptions](/api/Vercel.AI.TogetherAI/TogetherAIImageModelOptions/) | Together AI image options. Assign it to ProviderOptions as it is. Maps to TogetherAIImageModelOptions of togetherai-image-model-options.ts. |
| [TogetherAILanguageCapabilities](/api/Vercel.AI.TogetherAI/TogetherAILanguageCapabilities/) | Language capabilities of a Together AI model. Maps to the catalog's LanguageCapabilities. |
| [TogetherAIModelCapabilitiesLookup](/api/Vercel.AI.TogetherAI/TogetherAIModelCapabilitiesLookup/) | Public model capability lookup. Upstream togetheraiModelCapabilities. |
| [TogetherAIProvider](/api/Vercel.AI.TogetherAI/TogetherAIProvider/) | TogetherAI provider. OpenAI Chat Completions compatible at https://api.together.xyz/v1. |
| [TogetherAIProviderOptions](/api/Vercel.AI.TogetherAI/TogetherAIProviderOptions/) | Known options accepted under providerOptions.togetherai. Upstream togetherAIProviderOptions. |
| [TogetherAIRerankingModel](/api/Vercel.AI.TogetherAI/TogetherAIRerankingModel/) | Together reranking model. Posts /rerank and reads relevance_score. |
| [TogetherAIRerankingModelOptions](/api/Vercel.AI.TogetherAI/TogetherAIRerankingModelOptions/) | Together AI reranking options. Assign it to ProviderOptions as it is. Maps to TogetherAIRerankingModelOptions of togetherai-reranking-model-options.ts. |
| [TogetherAIServiceCollectionExtensions](/api/Vercel.AI.TogetherAI/TogetherAIServiceCollectionExtensions/) | Registers TogetherAIProvider. |
| [TogetherAIStructuredOutputCapabilities](/api/Vercel.AI.TogetherAI/TogetherAIStructuredOutputCapabilities/) | Structured output capabilities of a Together AI language model. Maps to the catalog's structuredOutput. |
