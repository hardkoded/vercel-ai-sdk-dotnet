---
title: "DecisionCapabilities"
description: "Upstream ModelCapabilities.decision. Not sealed: a provider derives its own type to expose the extra fields its catalog declares."
editUrl: false
prev: false
next: false
sidebar:
  label: "DecisionCapabilities"
  hidden: true
---

<a id="Vercel_AI_DecisionCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class DecisionCapabilities
```


Upstream `ModelCapabilities.decision`. Not sealed: a provider derives its own type to expose the extra fields its catalog declares.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [BasetenDecisionCapabilities](/api/Vercel.AI.Baseten/BasetenDecisionCapabilities/), [HeyGenDecisionCapabilities](/api/Vercel.AI.HeyGen/HeyGenDecisionCapabilities/), [LiquidDecisionCapabilities](/api/Vercel.AI.Liquid/LiquidDecisionCapabilities/), [PerplexityDecisionCapabilities](/api/Vercel.AI.Perplexity/PerplexityDecisionCapabilities/), [SubquadraticDecisionCapabilities](/api/Vercel.AI.Subquadratic/SubquadraticDecisionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L292)

## Properties

<a id="Vercel_AI_DecisionCapabilities_Description_"></a>
<a id="Vercel_AI_DecisionCapabilities_Description"></a>

### Description


```csharp
public string? Description { get; init; }
```


A human-readable model description. Not in the upstream type; upstream TypeSafe AI entries spread it into `capabilities.decision`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L295)

<a id="Vercel_AI_DecisionCapabilities_Inputs_"></a>
<a id="Vercel_AI_DecisionCapabilities_Inputs"></a>

### Inputs


```csharp
public DecisionInputCapabilities Inputs { get; init; }
```


Upstream `inputs`.

**Value:** [DecisionInputCapabilities](/api/Vercel.AI/DecisionInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L301)

<a id="Vercel_AI_DecisionCapabilities_MaxOutputTokens_"></a>
<a id="Vercel_AI_DecisionCapabilities_MaxOutputTokens"></a>

### MaxOutputTokens


```csharp
public ModelCapability MaxOutputTokens { get; init; }
```


Upstream `maxOutputTokens`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L307)

<a id="Vercel_AI_DecisionCapabilities_QuestionTypes_"></a>
<a id="Vercel_AI_DecisionCapabilities_QuestionTypes"></a>

### QuestionTypes


```csharp
public DecisionQuestionTypeCapabilities QuestionTypes { get; init; }
```


Upstream `questionTypes`.

**Value:** [DecisionQuestionTypeCapabilities](/api/Vercel.AI/DecisionQuestionTypeCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L298)

<a id="Vercel_AI_DecisionCapabilities_Reasoning_"></a>
<a id="Vercel_AI_DecisionCapabilities_Reasoning"></a>

### Reasoning


```csharp
public ModelCapability Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L304)
