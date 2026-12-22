---
title: "Vercel.AI.DeepInfra"
description: "Public types in the `Vercel.AI.DeepInfra` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.DeepInfra"
---

[API reference](/api/)

Public types in the `Vercel.AI.DeepInfra` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [DeepInfraEmbeddingCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraEmbeddingCapabilities/) | Embedding capabilities of a DeepInfra model. Upstream spreads maxTokens into capabilities.embedding. |
| [DeepInfraImageModel](/api/Vercel.AI.DeepInfra/DeepInfraImageModel/) | DeepInfra image model. Generation posts to /inference/{model}. Edits post multipart to the OpenAI-compatible /openai/images/edits route. |
| [DeepInfraImageModelOptions](/api/Vercel.AI.DeepInfra/DeepInfraImageModelOptions/) | DeepInfra image options. Assign it to ProviderOptions as it is. Maps to DeepInfraImageModelOptions. |
| [DeepInfraLanguageCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraLanguageCapabilities/) | The language capabilities of a DeepInfra model: the shared LanguageCapabilities plus StructuredOutput. |
| [DeepInfraModelCapabilitiesLookup](/api/Vercel.AI.DeepInfra/DeepInfraModelCapabilitiesLookup/) | Public model capability lookup. Upstream deepInfraModelCapabilities. |
| [DeepInfraProvider](/api/Vercel.AI.DeepInfra/DeepInfraProvider/) | DeepInfra provider. OpenAI Chat Completions compatible at https://api.deepinfra.com/v1/openai. |
| [DeepInfraProviderOptions](/api/Vercel.AI.DeepInfra/DeepInfraProviderOptions/) | Known options accepted under providerOptions.deepinfra. Upstream deepInfraProviderOptions. |
| [DeepInfraServiceCollectionExtensions](/api/Vercel.AI.DeepInfra/DeepInfraServiceCollectionExtensions/) | Registers DeepInfraProvider. |
| [DeepInfraStructuredOutputCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraStructuredOutputCapabilities/) | Structured output support of a DeepInfra language model. Upstream structuredOutput. |

## Enums

| Type | Summary |
| --- | --- |
| [DeepInfraImageResponseFormat](/api/Vercel.AI.DeepInfra/DeepInfraImageResponseFormat/) | Response format of an image. |
