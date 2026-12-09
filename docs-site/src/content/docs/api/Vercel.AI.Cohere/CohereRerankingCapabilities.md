---
title: "CohereRerankingCapabilities"
description: "Reranking capabilities of a Cohere model. Upstream RerankingCapabilities of cohere-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRerankingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRerankingCapabilities"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereRerankingCapabilities : RerankingCapabilities
```


Reranking capabilities of a Cohere model. Upstream `RerankingCapabilities` of `cohere-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RerankingCapabilities](/api/Vercel.AI/RerankingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L43)

## Properties

<a id="Vercel_AI_Cohere_CohereRerankingCapabilities_RelevantSpans_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingCapabilities_RelevantSpans"></a>

### RelevantSpans


```csharp
public ModelCapability RelevantSpans { get; init; }
```


Upstream `relevantSpans`: returns the spans of each document that are most relevant to the query.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L46)
