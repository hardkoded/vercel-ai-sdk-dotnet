---
title: "Vercel.AI.Fireworks"
description: "Public types in the `Vercel.AI.Fireworks` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Fireworks"
---

[API reference](/api/)

Public types in the `Vercel.AI.Fireworks` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [FireworksEmbeddingCapabilities](/api/Vercel.AI.Fireworks/FireworksEmbeddingCapabilities/) | Embedding capabilities of a Fireworks model. Maps to the catalog's EmbeddingCapabilities. |
| [FireworksEmbeddingModelOptions](/api/Vercel.AI.Fireworks/FireworksEmbeddingModelOptions/) | The fireworks provider options of an embedding call. Upstream's schema is empty, so it has no properties. Maps to FireworksEmbeddingModelOptions. |
| [FireworksImageCapabilities](/api/Vercel.AI.Fireworks/FireworksImageCapabilities/) | Image capabilities of a Fireworks model. Maps to the catalog's image entry type. |
| [FireworksImageModel](/api/Vercel.AI.Fireworks/FireworksImageModel/) | Fireworks image model. Sync models return bytes. Kontext models poll get_result. |
| [FireworksImageModelOptions](/api/Vercel.AI.Fireworks/FireworksImageModelOptions/) | Fireworks image options. Assign it to ProviderOptions as it is. Maps to FireworksImageModelOptions. |
| [FireworksLanguageCapabilities](/api/Vercel.AI.Fireworks/FireworksLanguageCapabilities/) | Language capabilities of a Fireworks model. Maps to the catalog's language entry type. |
| [FireworksLanguageModelOptions](/api/Vercel.AI.Fireworks/FireworksLanguageModelOptions/) | Fireworks language model options. Assign it to ProviderOptions as it is. Maps to FireworksLanguageModelOptions. |
| [FireworksModelCapabilitiesLookup](/api/Vercel.AI.Fireworks/FireworksModelCapabilitiesLookup/) | Public model capability lookup. Upstream fireworksModelCapabilities. |
| [FireworksProvider](/api/Vercel.AI.Fireworks/FireworksProvider/) | Fireworks provider. OpenAI Chat Completions compatible at https://api.fireworks.ai/inference/v1. |
| [FireworksProviderOptions](/api/Vercel.AI.Fireworks/FireworksProviderOptions/) | Known options accepted under providerOptions.fireworks. Upstream fireworksProviderOptions. |
| [FireworksServiceCollectionExtensions](/api/Vercel.AI.Fireworks/FireworksServiceCollectionExtensions/) | Registers FireworksProvider. |
| [FireworksStructuredOutputCapabilities](/api/Vercel.AI.Fireworks/FireworksStructuredOutputCapabilities/) | Structured output capabilities of a Fireworks language model. Maps to the catalog's structuredOutput. |
| [FireworksThinkingOptions](/api/Vercel.AI.Fireworks/FireworksThinkingOptions/) | Thinking settings of a Fireworks language model. |

## Enums

| Type | Summary |
| --- | --- |
| [FireworksImageOutputFormat](/api/Vercel.AI.Fireworks/FireworksImageOutputFormat/) | Output image format. |
| [FireworksReasoningHistory](/api/Vercel.AI.Fireworks/FireworksReasoningHistory/) | How earlier reasoning is kept. |
| [FireworksServiceTier](/api/Vercel.AI.Fireworks/FireworksServiceTier/) | Serving path. |
| [FireworksThinkingType](/api/Vercel.AI.Fireworks/FireworksThinkingType/) | Whether the model thinks. |
