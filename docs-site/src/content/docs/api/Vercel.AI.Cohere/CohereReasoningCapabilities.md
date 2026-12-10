---
title: "CohereReasoningCapabilities"
description: "The reasoning capabilities of a Cohere model: the shared LanguageReasoningCapabilities plus the token budget."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereReasoningCapabilities"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereReasoningCapabilities : LanguageReasoningCapabilities
```


The reasoning capabilities of a Cohere model: the shared [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/) plus the token budget.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L60)

## Properties

<a id="Vercel_AI_Cohere_CohereReasoningCapabilities_MaxBudget_"></a>
<a id="Vercel_AI_Cohere_CohereReasoningCapabilities_MaxBudget"></a>

### MaxBudget


```csharp
public int MaxBudget { get; init; }
```


Upstream `reasoning.maxBudget`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L63)
