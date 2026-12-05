---
title: "ModelCallPerformance"
description: "Performance of one model call. Maps to performance of the model-call-end part."
editUrl: false
prev: false
next: false
sidebar:
  label: "ModelCallPerformance"
  hidden: true
---

<a id="Vercel_AI_GenerateText_ModelCallPerformance"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public sealed class ModelCallPerformance
```


Performance of one model call. Maps to `performance` of the `model-call-end` part.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L51)

## Properties

<a id="Vercel_AI_GenerateText_ModelCallPerformance_EffectiveOutputTokensPerSecond_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_EffectiveOutputTokensPerSecond"></a>

### EffectiveOutputTokensPerSecond


```csharp
public double EffectiveOutputTokensPerSecond { get; init; }
```


Effective output tokens per second over the full model response.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L57)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_EffectiveTotalTokensPerSecond_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_EffectiveTotalTokensPerSecond"></a>

### EffectiveTotalTokensPerSecond


```csharp
public double EffectiveTotalTokensPerSecond { get; init; }
```


Effective input and output tokens per second over the full model response.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L66)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_InputTokensPerSecond_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_InputTokensPerSecond"></a>

### InputTokensPerSecond


```csharp
public double? InputTokensPerSecond { get; init; }
```


Input tokens per second before the first output chunk.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L63)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_OutputTokensPerSecond_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_OutputTokensPerSecond"></a>

### OutputTokensPerSecond


```csharp
public double? OutputTokensPerSecond { get; init; }
```


Output tokens per second after the first output chunk.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L60)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_ResponseTimeMs_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_ResponseTimeMs"></a>

### ResponseTimeMs


```csharp
public double ResponseTimeMs { get; init; }
```


Time the model call took, in milliseconds.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L54)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_TimeBetweenOutputChunksMs_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_TimeBetweenOutputChunksMs"></a>

### TimeBetweenOutputChunksMs


```csharp
public OutputChunkTimingStats? TimeBetweenOutputChunksMs { get; init; }
```


Gaps between output chunks. Only set with at least two output chunks.

**Value:** [OutputChunkTimingStats](/api/Vercel.AI/OutputChunkTimingStats/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L72)

<a id="Vercel_AI_GenerateText_ModelCallPerformance_TimeToFirstOutputMs_"></a>
<a id="Vercel_AI_GenerateText_ModelCallPerformance_TimeToFirstOutputMs"></a>

### TimeToFirstOutputMs


```csharp
public double? TimeToFirstOutputMs { get; init; }
```


Time until the first generated output chunk, in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StreamLanguageModelCall.cs#L69)
