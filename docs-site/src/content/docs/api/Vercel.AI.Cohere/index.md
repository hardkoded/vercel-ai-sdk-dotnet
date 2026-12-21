---
title: "Vercel.AI.Cohere"
description: "Public types in the `Vercel.AI.Cohere` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Cohere"
---

[API reference](/api/)

Public types in the `Vercel.AI.Cohere` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [CohereEmbeddingCapabilities](/api/Vercel.AI.Cohere/CohereEmbeddingCapabilities/) | Embedding capabilities of a Cohere model. Upstream EmbeddingCapabilities of cohere-model-catalog.ts. |
| [CohereEmbeddingModel](/api/Vercel.AI.Cohere/CohereEmbeddingModel/) | Cohere embedding model. |
| [CohereLanguageModel](/api/Vercel.AI.Cohere/CohereLanguageModel/) | Cohere v2 chat model. |
| [CohereModelCapabilitiesLookup](/api/Vercel.AI.Cohere/CohereModelCapabilitiesLookup/) | Public model capability lookup. Upstream cohereModelCapabilities. |
| [CohereOptions](/api/Vercel.AI.Cohere/CohereOptions/) | Cohere settings. The default origin is https://api.cohere.com/v2. |
| [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/) | Cohere provider for chat, embeddings, and rerank. |
| [CohereProviderOptions](/api/Vercel.AI.Cohere/CohereProviderOptions/) | Known options accepted under providerOptions.cohere. Upstream cohereProviderOptions. |
| [CohereReasoningCapabilities](/api/Vercel.AI.Cohere/CohereReasoningCapabilities/) | The reasoning capabilities of a Cohere model: the shared LanguageReasoningCapabilities plus the token budget. |
| [CohereRerankingCapabilities](/api/Vercel.AI.Cohere/CohereRerankingCapabilities/) | Reranking capabilities of a Cohere model. Upstream RerankingCapabilities of cohere-model-catalog.ts. |
| [CohereRerankingModel](/api/Vercel.AI.Cohere/CohereRerankingModel/) | Cohere rerank model. |
| [CohereRerankRelevantSpans](/api/Vercel.AI.Cohere/CohereRerankRelevantSpans/) | Upstream CohereRerankingModelOptions.relevantSpans. An empty instance uses Cohere's defaults. |
| [CohereRerankRequest](/api/Vercel.AI.Cohere/CohereRerankRequest/) | Cohere rerank request. |
| [CohereRerankResponse](/api/Vercel.AI.Cohere/CohereRerankResponse/) | Cohere rerank HTTP response. |
| [CohereRerankResult](/api/Vercel.AI.Cohere/CohereRerankResult/) | Cohere rerank result. ProviderMetadata is set only when the relevantSpans option is set: { "cohere": { "relevantSpans": [{ "index", "spans": [{ "start", "end", "score" }] }] } }, one entry per ranked document in ranking order, with positions counted in Unicode code points (upstream CohereRerankingProviderMetadata). |
| [CohereRerankWarning](/api/Vercel.AI.Cohere/CohereRerankWarning/) | A compatibility warning from a Cohere rerank call. |
| [CohereServiceCollectionExtensions](/api/Vercel.AI.Cohere/CohereServiceCollectionExtensions/) | Registers Cohere. |
