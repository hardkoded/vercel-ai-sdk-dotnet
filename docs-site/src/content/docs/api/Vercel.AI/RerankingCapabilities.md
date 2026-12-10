---
title: "RerankingCapabilities"
description: "Upstream ModelCapabilities.reranking. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns tha..."
editUrl: false
prev: false
next: false
sidebar:
  label: "RerankingCapabilities"
  hidden: true
---

<a id="Vercel_AI_RerankingCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class RerankingCapabilities
```


Upstream `ModelCapabilities.reranking`. Not sealed: a provider derives its own type to expose the extra fields
its catalog declares, and its lookup returns that instance, so a caller reads them with a cast.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [CohereRerankingCapabilities](/api/Vercel.AI.Cohere/CohereRerankingCapabilities/), [VoyageRerankingCapabilities](/api/Vercel.AI.Voyage/VoyageRerankingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L269)

## Properties

<a id="Vercel_AI_RerankingCapabilities_Documents_"></a>
<a id="Vercel_AI_RerankingCapabilities_Documents"></a>

### Documents


```csharp
public RerankingDocumentCapabilities Documents { get; init; }
```


Input support exposed by the provider, including compatibility conversions.

**Value:** [RerankingDocumentCapabilities](/api/Vercel.AI/RerankingDocumentCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L272)

<a id="Vercel_AI_RerankingCapabilities_TopN_"></a>
<a id="Vercel_AI_RerankingCapabilities_TopN"></a>

### TopN


```csharp
public ModelCapability TopN { get; init; }
```


Upstream `topN`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L275)
