---
title: "AnthropicThread"
description: "A short-lived server-side message thread. Maps to the thread option."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicThread"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicThread"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicThread
```


A short-lived server-side message thread. Maps to the `thread` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L144)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicThread_PreviousMessageId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicThread_PreviousMessageId"></a>

### PreviousMessageId


```csharp
public string? PreviousMessageId { get; set; }
```


The id of the message to continue from. Required for [Continue](/api/Vercel.AI.Anthropic/AnthropicThreadType/#Vercel_AI_Anthropic_AnthropicThreadType_Continue).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L150)

<a id="Vercel_AI_Anthropic_AnthropicThread_Type_"></a>
<a id="Vercel_AI_Anthropic_AnthropicThread_Type"></a>

### Type


```csharp
public AnthropicThreadType Type { get; set; }
```


Whether to create or continue a thread. On continuation, the messages hold only the new messages.

**Value:** [AnthropicThreadType](/api/Vercel.AI.Anthropic/AnthropicThreadType/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L147)
