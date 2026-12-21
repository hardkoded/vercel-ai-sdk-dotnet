---
title: "CohereEmbeddingCapabilities"
description: "Embedding capabilities of a Cohere model. Upstream EmbeddingCapabilities of cohere-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of a Cohere model. Upstream `EmbeddingCapabilities` of `cohere-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L67)

## Properties

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_Dimensions_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_Dimensions"></a>

### Dimensions


```csharp
public IReadOnlyList<int> Dimensions { get; init; }
```


Upstream `dimensions`: the output dimensions the model accepts.

**Value:** [IReadOnlyList&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L70)

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_EmbeddingTypes_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_EmbeddingTypes"></a>

### EmbeddingTypes


```csharp
public IReadOnlyList<string> EmbeddingTypes { get; init; }
```


Upstream `embeddingTypes`: the embedding formats the model returns.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L73)

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_ImageInput_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_ImageInput"></a>

### ImageInput


```csharp
public ModelCapability ImageInput { get; init; }
```


Upstream `imageInput`: embeds images that are passed with the `content` provider option.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L76)

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int MaxEmbeddingsPerCall { get; init; }
```


Upstream `maxEmbeddingsPerCall`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L79)

<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingCapabilities_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; init; }
```


Upstream `supportsParallelCalls`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L82)
