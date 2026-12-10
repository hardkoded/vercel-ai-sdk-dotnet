---
title: "DeepInfraEmbeddingCapabilities"
description: "Embedding capabilities of a DeepInfra model. Upstream spreads maxTokens into capabilities.embedding."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepInfraEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_DeepInfra_DeepInfraEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.DeepInfra](/api/Vercel.AI.DeepInfra/)


```csharp
public sealed class DeepInfraEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of a DeepInfra model. Upstream spreads `maxTokens` into `capabilities.embedding`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCatalog.cs#L75)

## Properties

<a id="Vercel_AI_DeepInfra_DeepInfraEmbeddingCapabilities_MaxTokens_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraEmbeddingCapabilities_MaxTokens"></a>

### MaxTokens


```csharp
public int MaxTokens { get; init; }
```


Upstream `maxTokens`: maximum input tokens.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCatalog.cs#L78)
