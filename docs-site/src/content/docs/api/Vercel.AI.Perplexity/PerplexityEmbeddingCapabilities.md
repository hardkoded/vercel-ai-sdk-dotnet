---
title: "PerplexityEmbeddingCapabilities"
description: "Embedding capabilities of a Perplexity model. Upstream EmbeddingCapabilities of perplexity-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of a Perplexity model. Upstream `EmbeddingCapabilities` of `perplexity-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L63)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_EncodingFormats_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_EncodingFormats"></a>

### EncodingFormats


```csharp
public IReadOnlyList<string> EncodingFormats { get; init; }
```


Upstream `encodingFormats`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L69)

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int MaxEmbeddingsPerCall { get; init; }
```


Upstream `maxEmbeddingsPerCall`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L72)

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_MinimumDimensions_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_MinimumDimensions"></a>

### MinimumDimensions


```csharp
public int MinimumDimensions { get; init; }
```


Upstream `minimumDimensions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L66)

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingCapabilities_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; init; }
```


Upstream `supportsParallelCalls`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L75)
