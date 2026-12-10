---
title: "CohereRelevantSpan"
description: "A relevant span. Positions count Unicode code points."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRelevantSpan"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRelevantSpan"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed record CohereRelevantSpan : IEquatable<CohereRelevantSpan>
```


A relevant span. Positions count Unicode code points.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;CohereRelevantSpan&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1085)

## Constructors

<a id="Vercel_AI_Cohere_CohereRelevantSpan__ctor_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpan__ctor_System_Int32_System_Int32_System_Double_"></a>

### CohereRelevantSpan(int, int, double)


```csharp
public CohereRelevantSpan(int Start, int End, double Score)
```


A relevant span. Positions count Unicode code points.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Start` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `End` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `Score` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1085)

## Properties

<a id="Vercel_AI_Cohere_CohereRelevantSpan_End_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpan_End"></a>

### End


```csharp
public int End { get; init; }
```


**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1085)

<a id="Vercel_AI_Cohere_CohereRelevantSpan_Score_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpan_Score"></a>

### Score


```csharp
public double Score { get; init; }
```


**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1085)

<a id="Vercel_AI_Cohere_CohereRelevantSpan_Start_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpan_Start"></a>

### Start


```csharp
public int Start { get; init; }
```


**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1085)
