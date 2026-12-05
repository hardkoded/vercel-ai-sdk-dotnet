---
title: "Vercel.AI.Cerebras"
description: "Public types in the `Vercel.AI.Cerebras` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Cerebras"
---

[API reference](/api/)

Public types in the `Vercel.AI.Cerebras` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [CerebrasLanguageCapabilities](/api/Vercel.AI.Cerebras/CerebrasLanguageCapabilities/) | The language capabilities of a Cerebras model: the shared LanguageCapabilities plus StructuredOutput. Upstream LanguageCapabilities of cerebras-model-catalog.ts. |
| [CerebrasLanguageModelChatOptions](/api/Vercel.AI.Cerebras/CerebrasLanguageModelChatOptions/) | The cerebras provider options of a chat call. Maps to CerebrasLanguageModelChatOptions. |
| [CerebrasLanguageModelEntry](/api/Vercel.AI.Cerebras/CerebrasLanguageModelEntry/) | A catalog entry of a Cerebras language model. Upstream CerebrasLanguageModelEntry. |
| [CerebrasMetadataExtractor](/api/Vercel.AI.Cerebras/CerebrasMetadataExtractor/) | Exposes the service tier Cerebras applied as providerMetadata.cerebras.serviceTier. |
| [CerebrasModelCapabilitiesLookup](/api/Vercel.AI.Cerebras/CerebrasModelCapabilitiesLookup/) | Public model capability lookup. Upstream cerebrasModelCapabilities. |
| [CerebrasModelCatalog](/api/Vercel.AI.Cerebras/CerebrasModelCatalog/) | Cerebras model catalog. Upstream cerebras-model-catalog.ts. |
| [CerebrasPrediction](/api/Vercel.AI.Cerebras/CerebrasPrediction/) | Predicted output content. Maps to the prediction option of CerebrasLanguageModelChatOptions. |
| [CerebrasProvider](/api/Vercel.AI.Cerebras/CerebrasProvider/) | Cerebras provider. OpenAI Chat Completions compatible at https://api.cerebras.ai/v1. |
| [CerebrasProviderOptions](/api/Vercel.AI.Cerebras/CerebrasProviderOptions/) | Known options accepted under providerOptions.cerebras. Upstream cerebrasProviderOptions. |
| [CerebrasServiceCollectionExtensions](/api/Vercel.AI.Cerebras/CerebrasServiceCollectionExtensions/) | Registers CerebrasProvider. |
| [CerebrasStructuredOutputCapabilities](/api/Vercel.AI.Cerebras/CerebrasStructuredOutputCapabilities/) | Structured output support of a Cerebras language model. Upstream LanguageCapabilities.structuredOutput. |

## Enums

| Type | Summary |
| --- | --- |
| [CerebrasReasoningEffort](/api/Vercel.AI.Cerebras/CerebrasReasoningEffort/) | Reasoning effort. Maps to the reasoningEffort enum of CerebrasLanguageModelChatOptions. |
| [CerebrasReasoningFormat](/api/Vercel.AI.Cerebras/CerebrasReasoningFormat/) | Reasoning format. Maps to the reasoningFormat enum of CerebrasLanguageModelChatOptions. |
| [CerebrasServiceTier](/api/Vercel.AI.Cerebras/CerebrasServiceTier/) | Request processing tier. Maps to the serviceTier enum of CerebrasLanguageModelChatOptions. |
