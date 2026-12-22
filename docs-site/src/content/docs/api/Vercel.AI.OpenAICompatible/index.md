---
title: "Vercel.AI.OpenAICompatible"
description: "OpenAI-compatible chat and completion providers."
editUrl: false
sidebar:
  label: "Vercel.AI.OpenAICompatible"
---

[API reference](/api/)

OpenAI-compatible chat and completion providers.

## Classes

| Type | Summary |
| --- | --- |
| [OpenAICompatibleBinaryResponse](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleBinaryResponse/) | Raw bytes returned by a provider. |
| [OpenAICompatibleChat](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleChat/) | Shared OpenAI-compatible chat request and response helpers. |
| [OpenAICompatibleCompletionLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleCompletionLanguageModel/) | Legacy Completions language model. |
| [OpenAICompatibleContentPart](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleContentPart/) | One text or reasoning fragment from a Chat Completions content field. |
| [OpenAICompatibleEmbeddingModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleEmbeddingModel/) | OpenAI-compatible embeddings model. |
| [OpenAICompatibleEmbeddingModelOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleEmbeddingModelOptions/) | OpenAI-compatible embedding options, sent under openaiCompatible. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleEmbeddingModelOptions. |
| [OpenAICompatibleImageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleImageModel/) | OpenAI-compatible image model. |
| [OpenAICompatibleImageModelOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleImageModelOptions/) | OpenAI-compatible image options, sent under the camel-case provider name. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleImageModelOptions. |
| [OpenAICompatibleImages](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleImages/) | Shared image request helpers. |
| [OpenAICompatibleInfo](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleInfo/) | Version token used in the OpenAI-compatible user-agent suffix. |
| [OpenAICompatibleLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModel/) | Chat Completions language model. |
| [OpenAICompatibleLanguageModelChatOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModelChatOptions/) | OpenAI-compatible chat options, sent under openaiCompatible. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleLanguageModelChatOptions. |
| [OpenAICompatibleLanguageModelCompletionOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModelCompletionOptions/) | OpenAI-compatible completion options, sent under the camel-case provider name. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleLanguageModelCompletionOptions. |
| [OpenAICompatibleMetadataExtractor](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleMetadataExtractor/) | Extracts provider-specific metadata from a chat response. Maps to MetadataExtractor. |
| [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) | Settings for an OpenAI Chat Completions compatible provider. |
| [OpenAICompatiblePreparedRequest](/api/Vercel.AI.OpenAICompatible/OpenAICompatiblePreparedRequest/) | The request body and warnings PrepareRequest(LanguageModelCallOptions) builds. |
| [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/) | Provider that speaks the OpenAI Chat Completions, embeddings, and images APIs. |
| [OpenAICompatibleSseResponse](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleSseResponse/) | An open SSE response. The caller disposes it. |
| [OpenAICompatibleStreamMetadataExtractor](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleStreamMetadataExtractor/) | Accumulates provider-specific metadata from stream chunks. |
| [OpenAICompatibleTransforms](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleTransforms/) | Request-body transforms used by thin OpenAI-compatible providers. |
| [OpenAICompatibleUsage](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleUsage/) | Chat usage plus prediction-token counts stored as provider metadata. |

## Enums

| Type | Summary |
| --- | --- |
| [ApiKeyStyle](/api/Vercel.AI.OpenAICompatible/ApiKeyStyle/) | How the API key is sent. |
