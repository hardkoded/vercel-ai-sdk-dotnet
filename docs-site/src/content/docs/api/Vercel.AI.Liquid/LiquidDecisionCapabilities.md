---
title: "LiquidDecisionCapabilities"
description: "Decision capabilities of a Liquid model: the shared ones and the adapter limits. Upstream liquidDecisionModelLimits spread into capabilities.decision."
editUrl: false
prev: false
next: false
sidebar:
  label: "LiquidDecisionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities"></a>

Namespace: [Vercel.AI.Liquid](/api/Vercel.AI.Liquid/)


```csharp
public sealed class LiquidDecisionCapabilities : DecisionCapabilities
```


Decision capabilities of a Liquid model: the shared ones and the adapter limits. Upstream
`liquidDecisionModelLimits` spread into `capabilities.decision`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionCapabilities](/api/Vercel.AI/DecisionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L13)

## Properties

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxAudioClips_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxAudioClips"></a>

### MaxAudioClips


```csharp
public int MaxAudioClips { get; init; }
```


Upstream `maxAudioClips`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L37)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxChoiceOptions_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxChoiceOptions"></a>

### MaxChoiceOptions


```csharp
public int MaxChoiceOptions { get; init; }
```


Upstream `maxChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L25)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxImages_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxImages"></a>

### MaxImages


```csharp
public int MaxImages { get; init; }
```


Upstream `maxImages`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L34)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxQuestions_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxQuestions"></a>

### MaxQuestions


```csharp
public int MaxQuestions { get; init; }
```


Upstream `maxQuestions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L19)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxScoreLevels_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MaxScoreLevels"></a>

### MaxScoreLevels


```csharp
public int MaxScoreLevels { get; init; }
```


Upstream `maxScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L31)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MinChoiceOptions_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MinChoiceOptions"></a>

### MinChoiceOptions


```csharp
public int MinChoiceOptions { get; init; }
```


Upstream `minChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L22)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MinScoreLevels_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_MinScoreLevels"></a>

### MinScoreLevels


```csharp
public int MinScoreLevels { get; init; }
```


Upstream `minScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L28)

<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_Liquid_LiquidDecisionCapabilities_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; init; }
```


Upstream `supportedQuestionTypes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCatalog.cs#L16)
