---
title: "BasetenDecisionCapabilities"
description: "Decision capabilities of a Baseten model: the shared ones and the adapter limits. Upstream basetenDecisionModelLimits spread into capabilities.decision."
editUrl: false
prev: false
next: false
sidebar:
  label: "BasetenDecisionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities"></a>

Namespace: [Vercel.AI.Baseten](/api/Vercel.AI.Baseten/)


```csharp
public sealed class BasetenDecisionCapabilities : DecisionCapabilities
```


Decision capabilities of a Baseten model: the shared ones and the adapter limits. Upstream
`basetenDecisionModelLimits` spread into `capabilities.decision`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionCapabilities](/api/Vercel.AI/DecisionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L50)

## Properties

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxChoiceOptions_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxChoiceOptions"></a>

### MaxChoiceOptions


```csharp
public int MaxChoiceOptions { get; init; }
```


Upstream `maxChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L59)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxImages_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxImages"></a>

### MaxImages


```csharp
public int MaxImages { get; init; }
```


Upstream `maxImages`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L71)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxOptions_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxOptions"></a>

### MaxOptions


```csharp
public int MaxOptions { get; init; }
```


Upstream `maxOptions`. Each boolean question counts as two options.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L68)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxScoreLevels_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MaxScoreLevels"></a>

### MaxScoreLevels


```csharp
public int MaxScoreLevels { get; init; }
```


Upstream `maxScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L65)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MinChoiceOptions_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MinChoiceOptions"></a>

### MinChoiceOptions


```csharp
public int MinChoiceOptions { get; init; }
```


Upstream `minChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L56)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MinScoreLevels_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_MinScoreLevels"></a>

### MinScoreLevels


```csharp
public int MinScoreLevels { get; init; }
```


Upstream `minScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L62)

<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_Baseten_BasetenDecisionCapabilities_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; init; }
```


Upstream `supportedQuestionTypes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L53)
