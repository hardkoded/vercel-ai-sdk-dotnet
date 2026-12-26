---
title: "MoonshotAIThinkingOptions"
description: "Thinking configuration of Kimi K2.x models."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotAIThinkingOptions"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotAIThinkingOptions"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public sealed class MoonshotAIThinkingOptions
```


Thinking configuration of Kimi K2.x models.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L184)

## Properties

<a id="Vercel_AI_Moonshot_MoonshotAIThinkingOptions_BudgetTokens_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIThinkingOptions_BudgetTokens"></a>

### BudgetTokens


```csharp
public int? BudgetTokens { get; set; }
```


Deprecated thinking budget, at least 1024. Accepted, then omitted with a warning.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L190)

<a id="Vercel_AI_Moonshot_MoonshotAIThinkingOptions_Type_"></a>
<a id="Vercel_AI_Moonshot_MoonshotAIThinkingOptions_Type"></a>

### Type


```csharp
public MoonshotAIThinkingType? Type { get; set; }
```


Whether thinking is enabled.

**Value:** `MoonshotAIThinkingType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotChatOptions.cs#L187)
