---
title: "CohereRelevantSpansOptions"
description: "Which passages of each document are returned. Maps to relevantSpans."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRelevantSpansOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRelevantSpansOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereRelevantSpansOptions
```


Which passages of each document are returned. Maps to `relevantSpans`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L13)

## Properties

<a id="Vercel_AI_Cohere_CohereRelevantSpansOptions_MaxSpans_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpansOptions_MaxSpans"></a>

### MaxSpans


```csharp
public int? MaxSpans { get; set; }
```


The maximum number of spans per document.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L19)

<a id="Vercel_AI_Cohere_CohereRelevantSpansOptions_Threshold_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpansOptions_Threshold"></a>

### Threshold


```csharp
public double? Threshold { get; set; }
```


The minimum relevance of a span.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L16)
