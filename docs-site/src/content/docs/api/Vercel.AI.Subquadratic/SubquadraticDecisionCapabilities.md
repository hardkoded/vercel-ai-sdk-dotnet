---
title: "SubquadraticDecisionCapabilities"
description: "Decision capabilities of a SubQ model: the shared ones and the adapter limits. Upstream subquadraticDecisionModelLimits spread into capabilities.decision."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticDecisionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public sealed class SubquadraticDecisionCapabilities : DecisionCapabilities
```


Decision capabilities of a SubQ model: the shared ones and the adapter limits. Upstream
`subquadraticDecisionModelLimits` spread into `capabilities.decision`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [DecisionCapabilities](/api/Vercel.AI/DecisionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L27)

## Properties

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxChoiceOptions_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxChoiceOptions"></a>

### MaxChoiceOptions


```csharp
public int MaxChoiceOptions { get; init; }
```


Upstream `maxChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L39)

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxQuestions_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxQuestions"></a>

### MaxQuestions


```csharp
public int MaxQuestions { get; init; }
```


Upstream `maxQuestions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L33)

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxScoreLevels_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MaxScoreLevels"></a>

### MaxScoreLevels


```csharp
public int MaxScoreLevels { get; init; }
```


Upstream `maxScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L45)

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MinChoiceOptions_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MinChoiceOptions"></a>

### MinChoiceOptions


```csharp
public int MinChoiceOptions { get; init; }
```


Upstream `minChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L36)

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MinScoreLevels_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_MinScoreLevels"></a>

### MinScoreLevels


```csharp
public int MinScoreLevels { get; init; }
```


Upstream `minScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L42)

<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticDecisionCapabilities_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; init; }
```


Upstream `supportedQuestionTypes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L30)
