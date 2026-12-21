---
title: "OpenAIReasoningContext"
description: "Which available reasoning items GPT-5.6 can use. Maps to the reasoningContext enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIReasoningContext"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIReasoningContext"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public enum OpenAIReasoningContext
```


Which available reasoning items GPT-5.6 can use. Maps to the `reasoningContext` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L142)

## Fields

<a id="Vercel_AI_OpenAI_OpenAIReasoningContext_AllTurns"></a>

### AllTurns


```csharp
AllTurns = 2
```


`all_turns`: makes compatible earlier reasoning available.

**Value:** [OpenAIReasoningContext](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L151)

<a id="Vercel_AI_OpenAI_OpenAIReasoningContext_Auto"></a>

### Auto


```csharp
Auto = 0
```


`auto`: the model default.

**Value:** [OpenAIReasoningContext](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L145)

<a id="Vercel_AI_OpenAI_OpenAIReasoningContext_CurrentTurn"></a>

### CurrentTurn


```csharp
CurrentTurn = 1
```


`current_turn`: excludes reasoning from earlier turns.

**Value:** [OpenAIReasoningContext](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L148)
