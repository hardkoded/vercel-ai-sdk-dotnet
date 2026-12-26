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
| [AlibabaCacheControl](/api/Vercel.AI.Alibaba/AlibabaCacheControl/) | A cache breakpoint. Maps to AlibabaCacheControl of alibaba-chat-prompt.ts. |
| [AlibabaCacheControlOptions](/api/Vercel.AI.Alibaba/AlibabaCacheControlOptions/) | Alibaba provider options of a message or a content part: a cache breakpoint. Assign it to the ProviderOptions of the message or part as it is. A .NET-only type that types the cacheControl entry that upstream reads from providerOptions.alibaba of a message (get-cache-control.ts). |
| [AlibabaChatLanguageModel](/api/Vercel.AI.Alibaba/AlibabaChatLanguageModel/) | Alibaba language model for Qwen models on the OpenAI-compatible Chat Completions API, with Alibaba reasoning (enable_thinking, reasoning_content), thinking budget and prompt caching. Maps to AlibabaChatLanguageModel in alibaba-chat-language-model.ts. |
| [AlibabaConfig](/api/Vercel.AI.Alibaba/AlibabaConfig/) | Configuration a provider passes to an Alibaba model. Maps to AlibabaConfig. |
| [AlibabaEmbeddingCapabilities](/api/Vercel.AI.Alibaba/AlibabaEmbeddingCapabilities/) | Embedding capabilities of an Alibaba model. Upstream capabilities.embedding. |
| [AlibabaEmbeddingModel](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModel/) | DashScope text-embedding model at {embeddingBaseUrl}/services/embeddings/text-embedding/text-embedding. Maps to AlibabaEmbeddingModel. With outputType: 'dense&amp;sparse' the sparse vectors are returned in providerMetadata.alibaba.sparseEmbeddings. |
| [AlibabaEmbeddingModelOptions](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModelOptions/) | Alibaba embedding provider options, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaEmbeddingModelOptions. |
| [AlibabaLanguageCapabilities](/api/Vercel.AI.Alibaba/AlibabaLanguageCapabilities/) | Language capabilities of an Alibaba model. Upstream capabilities.language. |
| [AlibabaLanguageModelChatOptions](/api/Vercel.AI.Alibaba/AlibabaLanguageModelChatOptions/) | Alibaba chat options, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaLanguageModelChatOptions of alibaba-chat-language-model-options.ts. |
| [AlibabaModelCapabilitiesLookup](/api/Vercel.AI.Alibaba/AlibabaModelCapabilitiesLookup/) | Public model capability lookup. Upstream alibabaModelCapabilities. |
| [AlibabaPromptCacheOptions](/api/Vercel.AI.Alibaba/AlibabaPromptCacheOptions/) | Request-level prompt cache settings. Maps to the promptCacheOptions object of AlibabaLanguageModelChatOptions. |
| [AlibabaProvider](/api/Vercel.AI.Alibaba/AlibabaProvider/) | Alibaba provider. OpenAI Chat Completions compatible at https://dashscope-intl.aliyuncs.com/compatible-mode/v1. |
| [AlibabaProviderSettings](/api/Vercel.AI.Alibaba/AlibabaProviderSettings/) | Alibaba provider settings. Adds the native DashScope embedding origin to OpenAICompatibleOptions. Maps to AlibabaProviderSettings. |
| [AlibabaReasoningCapabilities](/api/Vercel.AI.Alibaba/AlibabaReasoningCapabilities/) | Reasoning capabilities of an Alibaba model. Upstream capabilities.language.reasoning. |
| [AlibabaServiceCollectionExtensions](/api/Vercel.AI.Alibaba/AlibabaServiceCollectionExtensions/) | Registers AlibabaProvider. |
| [AlibabaStructuredOutputCapabilities](/api/Vercel.AI.Alibaba/AlibabaStructuredOutputCapabilities/) | Structured output support of an Alibaba model. Upstream capabilities.language.structuredOutput. |
| [AlibabaVideoCapabilities](/api/Vercel.AI.Alibaba/AlibabaVideoCapabilities/) | Video capabilities of an Alibaba model. Upstream capabilities.video. |
| [AlibabaVideoModel](/api/Vercel.AI.Alibaba/AlibabaVideoModel/) | Alibaba (DashScope) Wan video model. DoStartAsync(VideoModelCall, CancellationToken) creates a task and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The operation is a JSON object with the taskId. Maps to AlibabaVideoModel. |
| [AlibabaVideoModelConfig](/api/Vercel.AI.Alibaba/AlibabaVideoModelConfig/) | Configuration of AlibabaVideoModel. Maps to AlibabaVideoModelConfig. |
| [AlibabaVideoModelOptions](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptions/) | Provider options for Alibaba video generation, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaVideoModelOptions and alibabaVideoModelOptionsSchema. |
| [AlibabaVideoModelOptionsMedia](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptionsMedia/) | One item of Media. |

## Enums

| Type | Summary |
| --- | --- |
| [AlibabaEmbeddingOutputType](/api/Vercel.AI.Alibaba/AlibabaEmbeddingOutputType/) | Embedding output vector type. Maps to the outputType enum of AlibabaEmbeddingModelOptions. |
| [AlibabaEmbeddingTextType](/api/Vercel.AI.Alibaba/AlibabaEmbeddingTextType/) | Embedding text type. Maps to the textType enum of AlibabaEmbeddingModelOptions. |
| [AlibabaPromptCacheMode](/api/Vercel.AI.Alibaba/AlibabaPromptCacheMode/) | Prompt cache mode. Maps to the promptCacheOptions.mode enum of AlibabaLanguageModelChatOptions. |
| [AlibabaPromptCacheTtl](/api/Vercel.AI.Alibaba/AlibabaPromptCacheTtl/) | Prompt cache lifetime. Maps to the promptCacheOptions.ttl enum of AlibabaLanguageModelChatOptions. |
| [AlibabaReasoningEffort](/api/Vercel.AI.Alibaba/AlibabaReasoningEffort/) | Reasoning effort level. Maps to the reasoningEffort enum of AlibabaLanguageModelChatOptions. |
| [AlibabaVideoMediaType](/api/Vercel.AI.Alibaba/AlibabaVideoMediaType/) | Type of an explicit media item. Maps to the media[].type enum of AlibabaVideoModelOptions. |
| [AlibabaVideoOutputFormat](/api/Vercel.AI.Alibaba/AlibabaVideoOutputFormat/) | Output container of a wan3 video. Maps to the outputFormat enum of AlibabaVideoModelOptions. |
| [AlibabaVideoRatio](/api/Vercel.AI.Alibaba/AlibabaVideoRatio/) | Aspect ratio of a video. Maps to the ratio enum of AlibabaVideoModelOptions. |
| [AlibabaVideoReferenceTaskType](/api/Vercel.AI.Alibaba/AlibabaVideoReferenceTaskType/) | Task type of a wan3 video. Maps to the referenceTaskType enum of AlibabaVideoModelOptions. |
| [AlibabaVideoShotType](/api/Vercel.AI.Alibaba/AlibabaVideoShotType/) | Shot type of a video. Maps to the shotType enum of AlibabaVideoModelOptions. |
