---
title: "AlibabaEmbeddingCapabilities"
description: "Embedding capabilities of an Alibaba model. Upstream capabilities.embedding."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of an Alibaba model. Upstream `capabilities.embedding`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L124)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_Dimensions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_Dimensions"></a>

### Dimensions


```csharp
public IReadOnlyList<int> Dimensions { get; init; }
```


Upstream `dimensions`: the output dimensions the model accepts.

**Value:** [IReadOnlyList&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L127)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int MaxEmbeddingsPerCall { get; init; }
```


Upstream `maxEmbeddingsPerCall`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L130)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingCapabilities_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; init; }
```


Upstream `supportsParallelCalls`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L133)
