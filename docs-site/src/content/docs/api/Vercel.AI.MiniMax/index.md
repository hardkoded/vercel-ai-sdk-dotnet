---
title: "Vercel.AI.MiniMax"
description: "Public types in the `Vercel.AI.MiniMax` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.MiniMax"
---

[API reference](/api/)

Public types in the `Vercel.AI.MiniMax` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [MiniMaxCacheControlOptions](/api/Vercel.AI.MiniMax/MiniMaxCacheControlOptions/) | Cache options for M3.1 and later models system messages and text parts. Maps to MiniMaxCacheControlOptions. |
| [MiniMaxChatLanguageModel](/api/Vercel.AI.MiniMax/MiniMaxChatLanguageModel/) | MiniMax chat language model. Reuses the Anthropic Messages adapter and adds the M3.1 and later capabilities. |
| [MiniMaxImageModel](/api/Vercel.AI.MiniMax/MiniMaxImageModel/) | MiniMax image model. It posts to {baseURL}/images/generations, or /images/edits when input images are given, asks for URL output, and downloads each image. |
| [MiniMaxImageModelConfig](/api/Vercel.AI.MiniMax/MiniMaxImageModelConfig/) | Configuration of a MiniMaxImageModel. |
| [MiniMaxImageModelOptions](/api/Vercel.AI.MiniMax/MiniMaxImageModelOptions/) | Provider options for MiniMax image generation and editing. Pass them under minimax (upstream MiniMaxImageModelOptions). |
| [MiniMaxImagePartOptions](/api/Vercel.AI.MiniMax/MiniMaxImagePartOptions/) | Provider options of an image file part for M3.1 and later models. Maps to MiniMaxImagePartOptions. |
| [MiniMaxLanguageModelOptions](/api/Vercel.AI.MiniMax/MiniMaxLanguageModelOptions/) | The minimax provider options of a chat call. Maps to MiniMaxLanguageModelOptions (minimaxLanguageModelOptions). |
| [MiniMaxModelCapabilitiesLookup](/api/Vercel.AI.MiniMax/MiniMaxModelCapabilitiesLookup/) | Public model capability lookup. Upstream minimaxModelCapabilities. |
| [MiniMaxOptions](/api/Vercel.AI.MiniMax/MiniMaxOptions/) | MiniMax provider settings. |
| [MiniMaxProvider](/api/Vercel.AI.MiniMax/MiniMaxProvider/) | MiniMax provider. Speaks the Anthropic Messages protocol at https://api.minimax.io/anthropic/v1. |
| [MiniMaxProviderOptions](/api/Vercel.AI.MiniMax/MiniMaxProviderOptions/) | Known options accepted under providerOptions.minimax. Upstream miniMaxProviderOptions. |
| [MiniMaxServiceCollectionExtensions](/api/Vercel.AI.MiniMax/MiniMaxServiceCollectionExtensions/) | Registers MiniMaxProvider. |
| [MiniMaxThinkingOptions](/api/Vercel.AI.MiniMax/MiniMaxThinkingOptions/) | Thinking mode of Thinking. Maps to the thinking object of MiniMaxLanguageModelOptions. |
| [MiniMaxVideoModel](/api/Vercel.AI.MiniMax/MiniMaxVideoModel/) | MiniMax video model. DoStartAsync posts to /v2/video_generation and DoStatusAsync reads the task. The operation is a JSON object with the taskId and the resolvedInputs that were sent. |
| [MiniMaxVideoModelConfig](/api/Vercel.AI.MiniMax/MiniMaxVideoModelConfig/) | Configuration of a MiniMaxVideoModel. |
| [MiniMaxVideoModelOptions](/api/Vercel.AI.MiniMax/MiniMaxVideoModelOptions/) | Provider options for MiniMax video generation. Pass them under minimax. |
| [MiniMaxVideoPartOptions](/api/Vercel.AI.MiniMax/MiniMaxVideoPartOptions/) | Provider options of a video file part for M3.1 and later models. Maps to MiniMaxVideoPartOptions. |

## Enums

| Type | Summary |
| --- | --- |
| [MiniMaxEffort](/api/Vercel.AI.MiniMax/MiniMaxEffort/) | Reasoning effort of Effort. |
| [MiniMaxImageDetail](/api/Vercel.AI.MiniMax/MiniMaxImageDetail/) | Image processing detail of Detail. |
| [MiniMaxServiceTier](/api/Vercel.AI.MiniMax/MiniMaxServiceTier/) | Request admission tier of ServiceTier. |
| [MiniMaxThinkingType](/api/Vercel.AI.MiniMax/MiniMaxThinkingType/) | Thinking type of MiniMaxThinkingOptions. |
