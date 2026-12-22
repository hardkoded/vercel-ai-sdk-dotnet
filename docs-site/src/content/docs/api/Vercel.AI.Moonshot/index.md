---
title: "Vercel.AI.Moonshot"
description: "Public types in the `Vercel.AI.Moonshot` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Moonshot"
---

[API reference](/api/)

Public types in the `Vercel.AI.Moonshot` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [MoonshotAIAssistantMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAIAssistantMessageProviderOptions/) | Moonshot AI options of an assistant message. Maps to MoonshotAIAssistantMessageProviderOptions. |
| [MoonshotAILanguageModelOptions](/api/Vercel.AI.Moonshot/MoonshotAILanguageModelOptions/) | Moonshot AI language model options. Assign it to ProviderOptions as it is. Maps to MoonshotAILanguageModelOptions and the moonshotaiLanguageModelOptions schema in moonshotai-chat-options.ts. |
| [MoonshotAIMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAIMessageProviderOptions/) | Moonshot AI options of a user message. Assign it to ProviderOptions as it is. Maps to MoonshotAIMessageProviderOptions in moonshotai-chat-options.ts. |
| [MoonshotAIPredictionOptions](/api/Vercel.AI.Moonshot/MoonshotAIPredictionOptions/) | Static predicted content. Sent as { type: "content", content }. Set Content or ContentParts. |
| [MoonshotAIPromptCacheOptions](/api/Vercel.AI.Moonshot/MoonshotAIPromptCacheOptions/) | Context caching options of Kimi K3 models. |
| [MoonshotAISystemMessageProviderOptions](/api/Vercel.AI.Moonshot/MoonshotAISystemMessageProviderOptions/) | Moonshot AI options of a system message. Maps to MoonshotAISystemMessageProviderOptions. |
| [MoonshotAIThinkingOptions](/api/Vercel.AI.Moonshot/MoonshotAIThinkingOptions/) | Thinking configuration of Kimi K2.x models. |
| [MoonshotLanguageCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageCapabilities/) | Language capabilities of a Moonshot AI model. Maps to the catalog's LanguageCapabilities. |
| [MoonshotLanguageInputCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageInputCapabilities/) | Input capabilities of a Moonshot AI language model. Maps to the catalog's LanguageCapabilities['inputs']. |
| [MoonshotLanguageToolCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageToolCapabilities/) | Tool capabilities of a Moonshot AI language model. Maps to the catalog's LanguageCapabilities['tools']. |
| [MoonshotModelCapabilitiesLookup](/api/Vercel.AI.Moonshot/MoonshotModelCapabilitiesLookup/) | Public model capability lookup. Upstream moonshotaiModelCapabilities. |
| [MoonshotProvider](/api/Vercel.AI.Moonshot/MoonshotProvider/) | Moonshot provider. OpenAI Chat Completions compatible at https://api.moonshot.ai/v1. |
| [MoonshotProviderOptions](/api/Vercel.AI.Moonshot/MoonshotProviderOptions/) | Known options accepted under providerOptions.moonshotai. Upstream moonshotAIProviderOptions. |
| [MoonshotServiceCollectionExtensions](/api/Vercel.AI.Moonshot/MoonshotServiceCollectionExtensions/) | Registers MoonshotProvider. |

## Enums

| Type | Summary |
| --- | --- |
| [MoonshotAIPromptCacheMode](/api/Vercel.AI.Moonshot/MoonshotAIPromptCacheMode/) | Context cache mode. |
| [MoonshotAIPromptCacheTtl](/api/Vercel.AI.Moonshot/MoonshotAIPromptCacheTtl/) | Cache write tier of Moonshot context caching. |
| [MoonshotAIReasoningEffort](/api/Vercel.AI.Moonshot/MoonshotAIReasoningEffort/) | Reasoning effort of Kimi K3. |
| [MoonshotAIReasoningHistory](/api/Vercel.AI.Moonshot/MoonshotAIReasoningHistory/) | Preserved reasoning behavior in multi-turn conversations. |
| [MoonshotAIThinkingType](/api/Vercel.AI.Moonshot/MoonshotAIThinkingType/) | Whether thinking is enabled. |
