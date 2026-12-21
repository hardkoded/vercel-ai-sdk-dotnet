---
title: "DecisionFallbackCondition"
description: "A condition on the primary model's answers. Set the properties of one shape: ConfidenceBelow, ProbabilityBetween, Any, All or AtLeast. Groups nest at most fi..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DecisionFallbackCondition"
  hidden: true
---

<a id="Vercel_AI_Gateway_DecisionFallbackCondition"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class DecisionFallbackCondition
```


A condition on the primary model's answers. Set the properties of one shape: [ConfidenceBelow](#Vercel_AI_Gateway_DecisionFallbackCondition_ConfidenceBelow),
[ProbabilityBetween](#Vercel_AI_Gateway_DecisionFallbackCondition_ProbabilityBetween), [Any](#Vercel_AI_Gateway_DecisionFallbackCondition_Any), [All](#Vercel_AI_Gateway_DecisionFallbackCondition_All) or [AtLeast](#Vercel_AI_Gateway_DecisionFallbackCondition_AtLeast). Groups nest at most
five levels deep, which the SDK checks at runtime. Maps to `DecisionFallbackCondition`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L289)

## Properties

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_All_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_All"></a>

### All


```csharp
public IList<DecisionFallbackCondition>? All { get; set; }
```


Matches when all of the conditions match.

**Value:** [IList&lt;DecisionFallbackCondition&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L304)

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_Any_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_Any"></a>

### Any


```csharp
public IList<DecisionFallbackCondition>? Any { get; set; }
```


Matches when any of the conditions matches.

**Value:** [IList&lt;DecisionFallbackCondition&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L301)

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_AtLeast_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_AtLeast"></a>

### AtLeast


```csharp
public (int Count, IList<DecisionFallbackCondition> Conditions)? AtLeast { get; set; }
```


Matches when at least `Count` of the conditions match.

**Value:** [(int Count, IList&lt;DecisionFallbackCondition&gt; Conditions)?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L307)

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_ConfidenceBelow_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_ConfidenceBelow"></a>

### ConfidenceBelow


```csharp
public double? ConfidenceBelow { get; set; }
```


Matches when the confidence is below this number (0 to 1).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L295)

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_ProbabilityBetween_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_ProbabilityBetween"></a>

### ProbabilityBetween


```csharp
public (double Minimum, double Maximum)? ProbabilityBetween { get; set; }
```


Matches when the probability is between these two numbers (0 to 1).

**Value:** [(double Minimum, double Maximum)?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L298)

<a id="Vercel_AI_Gateway_DecisionFallbackCondition_Question_"></a>
<a id="Vercel_AI_Gateway_DecisionFallbackCondition_Question"></a>

### Question


```csharp
public string? Question { get; set; }
```


The question ID the condition checks. Without it, the check applies to every matching question.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L292)
