---
title: "FireworksThinkingOptions"
description: "Thinking settings of a Fireworks language model."
editUrl: false
prev: false
next: false
sidebar:
  label: "FireworksThinkingOptions"
  hidden: true
---

<a id="Vercel_AI_Fireworks_FireworksThinkingOptions"></a>

Namespace: [Vercel.AI.Fireworks](/api/Vercel.AI.Fireworks/)


```csharp
public sealed class FireworksThinkingOptions
```


Thinking settings of a Fireworks language model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L42)

## Properties

<a id="Vercel_AI_Fireworks_FireworksThinkingOptions_BudgetTokens_"></a>
<a id="Vercel_AI_Fireworks_FireworksThinkingOptions_BudgetTokens"></a>

### BudgetTokens


```csharp
public int? BudgetTokens { get; set; }
```


Token budget of the thinking, at least 1024.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L48)

<a id="Vercel_AI_Fireworks_FireworksThinkingOptions_Type_"></a>
<a id="Vercel_AI_Fireworks_FireworksThinkingOptions_Type"></a>

### Type


```csharp
public FireworksThinkingType? Type { get; set; }
```


Whether the model thinks.

**Value:** `FireworksThinkingType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L45)
