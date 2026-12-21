---
title: "VoyageEmbeddingCapabilities"
description: "Embedding capabilities of a Voyage model. Maps to the catalog's capabilities.embedding."
editUrl: false
prev: false
next: false
sidebar:
  label: "VoyageEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.Voyage](/api/Vercel.AI.Voyage/)


```csharp
public sealed class VoyageEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of a Voyage model. Maps to the catalog's `capabilities.embedding`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L10)

## Properties

<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_Dimensions_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_Dimensions"></a>

### Dimensions


```csharp
public IReadOnlyList<int>? Dimensions { get; init; }
```


Upstream `dimensions`. Null when the model has fixed dimensions.

**Value:** [IReadOnlyList&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L16)

<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int MaxEmbeddingsPerCall { get; init; }
```


Upstream `maxEmbeddingsPerCall`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L19)

<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_MaxTokens_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_MaxTokens"></a>

### MaxTokens


```csharp
public int MaxTokens { get; init; }
```


Upstream `maxTokens`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L13)

<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingCapabilities_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; init; }
```


Upstream `supportsParallelCalls`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCatalog.cs#L22)
