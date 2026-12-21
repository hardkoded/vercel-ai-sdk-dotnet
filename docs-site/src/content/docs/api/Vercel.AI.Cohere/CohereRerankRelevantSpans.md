---
title: "CohereRerankRelevantSpans"
description: "Upstream CohereRerankingModelOptions.relevantSpans. An empty instance uses Cohere's defaults."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRerankRelevantSpans"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRerankRelevantSpans"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereRerankRelevantSpans
```


Upstream `CohereRerankingModelOptions.relevantSpans`. An empty instance uses Cohere's defaults.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L627)

## Properties

<a id="Vercel_AI_Cohere_CohereRerankRelevantSpans_MaxSpans_"></a>
<a id="Vercel_AI_Cohere_CohereRerankRelevantSpans_MaxSpans"></a>

### MaxSpans


```csharp
public int? MaxSpans { get; set; }
```


The maximum number of spans per document. All relevant spans are returned when it is not set.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L633)

<a id="Vercel_AI_Cohere_CohereRerankRelevantSpans_Threshold_"></a>
<a id="Vercel_AI_Cohere_CohereRerankRelevantSpans_Threshold"></a>

### Threshold


```csharp
public double? Threshold { get; set; }
```


Only spans with a relevance score above the threshold are returned. Cohere's default is 0.1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L630)
