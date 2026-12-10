---
title: "VoyageRerankingCapabilities"
description: "Reranking capabilities of a Voyage model. Maps to the catalog's capabilities.reranking."
editUrl: false
prev: false
next: false
sidebar:
  label: "VoyageRerankingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Voyage_VoyageRerankingCapabilities"></a>

Namespace: [Vercel.AI.Voyage](/api/Vercel.AI.Voyage/)


```csharp
public sealed class VoyageRerankingCapabilities : RerankingCapabilities
```


Reranking capabilities of a Voyage model. Maps to the catalog's `capabilities.reranking`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RerankingCapabilities](/api/Vercel.AI/RerankingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L26)

## Properties

<a id="Vercel_AI_Voyage_VoyageRerankingCapabilities_MaxTokens_"></a>
<a id="Vercel_AI_Voyage_VoyageRerankingCapabilities_MaxTokens"></a>

### MaxTokens


```csharp
public int? MaxTokens { get; init; }
```


Upstream `maxTokens`. Null when the model is not listed.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L29)
