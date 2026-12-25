---
title: "HeyGenDecisionCapabilities"
description: "Decision capabilities of a HeyGen model: the shared ones and the adapter limits. Upstream heyGenDecisionModelLimits spread into capabilities.decision."
editUrl: false
prev: false
next: false
sidebar:
  label: "HeyGenDecisionCapabilities"
  hidden: true
---

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities"></a>

Namespace: [Vercel.AI.HeyGen](/api/Vercel.AI.HeyGen/)


```csharp
public sealed class HeyGenDecisionCapabilities : DecisionCapabilities
```


Decision capabilities of a HeyGen model: the shared ones and the adapter limits. Upstream
`heyGenDecisionModelLimits` spread into `capabilities.decision`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionCapabilities](/api/Vercel.AI/DecisionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L36)

## Properties

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxChoiceOptions_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxChoiceOptions"></a>

### MaxChoiceOptions


```csharp
public int MaxChoiceOptions { get; init; }
```


Upstream `maxChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L45)

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxImages_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxImages"></a>

### MaxImages


```csharp
public int MaxImages { get; init; }
```


Upstream `maxImages`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L51)

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxQuestions_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxQuestions"></a>

### MaxQuestions


```csharp
public int MaxQuestions { get; init; }
```


Upstream `maxQuestions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L42)

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxScoreLevels_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxScoreLevels"></a>

### MaxScoreLevels


```csharp
public int MaxScoreLevels { get; init; }
```


Upstream `maxScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L48)

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxVideos_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_MaxVideos"></a>

### MaxVideos


```csharp
public int MaxVideos { get; init; }
```


Upstream `maxVideos`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L54)

<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_HeyGen_HeyGenDecisionCapabilities_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; init; }
```


Upstream `supportedQuestionTypes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCatalog.cs#L39)
