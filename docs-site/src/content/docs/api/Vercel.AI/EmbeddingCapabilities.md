---
title: "EmbeddingCapabilities"
description: "Upstream ModelCapabilities.embedding. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns tha..."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_EmbeddingCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class EmbeddingCapabilities
```


Upstream `ModelCapabilities.embedding`. Not sealed: a provider derives its own type to expose the extra fields
its catalog declares, and its lookup returns that instance, so a caller reads them with a cast.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AlibabaEmbeddingCapabilities](/api/Vercel.AI.Alibaba/AlibabaEmbeddingCapabilities/), [CohereEmbeddingCapabilities](/api/Vercel.AI.Cohere/CohereEmbeddingCapabilities/), [DeepInfraEmbeddingCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraEmbeddingCapabilities/), [FireworksEmbeddingCapabilities](/api/Vercel.AI.Fireworks/FireworksEmbeddingCapabilities/), [PerplexityEmbeddingCapabilities](/api/Vercel.AI.Perplexity/PerplexityEmbeddingCapabilities/), [TogetherAIEmbeddingCapabilities](/api/Vercel.AI.TogetherAI/TogetherAIEmbeddingCapabilities/), [VoyageEmbeddingCapabilities](/api/Vercel.AI.Voyage/VoyageEmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L166)

## Properties

<a id="Vercel_AI_EmbeddingCapabilities_CustomDimensions_"></a>
<a id="Vercel_AI_EmbeddingCapabilities_CustomDimensions"></a>

### CustomDimensions


```csharp
public ModelCapability CustomDimensions { get; init; }
```


Upstream `customDimensions`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L172)

<a id="Vercel_AI_EmbeddingCapabilities_DefaultDimensions_"></a>
<a id="Vercel_AI_EmbeddingCapabilities_DefaultDimensions"></a>

### DefaultDimensions


```csharp
public int? DefaultDimensions { get; init; }
```


Upstream `defaultDimensions`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L169)
