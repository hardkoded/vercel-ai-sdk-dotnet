---
title: "OpenAIPromptCacheRetention"
description: "Retention policy of the prompt cache. Maps to the promptCacheRetention enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIPromptCacheRetention"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheRetention"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public enum OpenAIPromptCacheRetention
```


Retention policy of the prompt cache. Maps to the `promptCacheRetention` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L33)

## Fields

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheRetention_Hours24"></a>

### Hours24


```csharp
Hours24 = 1
```


`24h`: keeps cached prefixes active for up to 24 hours.

**Value:** [OpenAIPromptCacheRetention](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L39)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheRetention_InMemory"></a>

### InMemory


```csharp
InMemory = 0
```


`in_memory`, the default.

**Value:** [OpenAIPromptCacheRetention](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L36)
