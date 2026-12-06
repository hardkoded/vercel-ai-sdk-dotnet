---
title: "Vercel.AI.Alibaba"
description: "Public types in the `Vercel.AI.Alibaba` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Alibaba"
---

[API reference](/api/)

Public types in the `Vercel.AI.Alibaba` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [AlibabaChatLanguageModel](/api/Vercel.AI.Alibaba/AlibabaChatLanguageModel/) | Alibaba language model for Qwen models on the OpenAI-compatible Chat Completions API, with Alibaba reasoning (enablethinking, reasoningcontent), thinking budget and prompt caching. Maps to AlibabaChatLanguageModel in alibaba-chat-language-model.ts. |
| [AlibabaConfig](/api/Vercel.AI.Alibaba/AlibabaConfig/) | Configuration a provider passes to an Alibaba model. Maps to AlibabaConfig. |
| [AlibabaEmbeddingModel](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModel/) | DashScope text-embedding model at {embeddingBaseUrl}/services/embeddings/text-embedding/text-embedding. Maps to AlibabaEmbeddingModel. With outputType: 'dense&sparse' the sparse vectors are returned in providerMetadata.alibaba.sparseEmbeddings. |
| [AlibabaEmbeddingModelOptions](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModelOptions/) | Alibaba embedding provider options, read from providerOptions.alibaba. Maps to AlibabaEmbeddingModelOptions. |
| [AlibabaModelCapabilitiesLookup](/api/Vercel.AI.Alibaba/AlibabaModelCapabilitiesLookup/) | Public model capability lookup. Upstream alibabaModelCapabilities. |
| [AlibabaProvider](/api/Vercel.AI.Alibaba/AlibabaProvider/) | Alibaba provider. OpenAI Chat Completions compatible at https://dashscope-intl.aliyuncs.com/compatible-mode/v1. |
| [AlibabaProviderSettings](/api/Vercel.AI.Alibaba/AlibabaProviderSettings/) | Alibaba provider settings. Adds the native DashScope embedding origin to OpenAICompatibleOptions. Maps to AlibabaProviderSettings. |
| [AlibabaServiceCollectionExtensions](/api/Vercel.AI.Alibaba/AlibabaServiceCollectionExtensions/) | Registers AlibabaProvider. |
| [AlibabaVideoModel](/api/Vercel.AI.Alibaba/AlibabaVideoModel/) | Alibaba (DashScope) Wan video model. CancellationToken) creates a task and CancellationToken) reads it. The operation is a JSON object with the taskId. Maps to AlibabaVideoModel. |
| [AlibabaVideoModelConfig](/api/Vercel.AI.Alibaba/AlibabaVideoModelConfig/) | Configuration of AlibabaVideoModel. Maps to AlibabaVideoModelConfig. |
| [AlibabaVideoModelOptions](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptions/) | Provider options for Alibaba video generation, read from providerOptions.alibaba. Maps to AlibabaVideoModelOptions and alibabaVideoModelOptionsSchema. |
| [AlibabaVideoModelOptionsMedia](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptionsMedia/) | One item of Media. |
