---
title: "OpenAIReasoningMode"
description: "How much model work GPT-5.6 performs before it returns a final answer. Maps to the reasoningMode enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIReasoningMode"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIReasoningMode"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public enum OpenAIReasoningMode
```


How much model work GPT-5.6 performs before it returns a final answer. Maps to the `reasoningMode` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L132)

## Fields

<a id="Vercel_AI_OpenAI_OpenAIReasoningMode_Pro"></a>

### Pro


```csharp
Pro = 1
```


`pro`: increases quality, latency, and token usage.

**Value:** [OpenAIReasoningMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L138)

<a id="Vercel_AI_OpenAI_OpenAIReasoningMode_Standard"></a>

### Standard


```csharp
Standard = 0
```


`standard`, the default.

**Value:** [OpenAIReasoningMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L135)
