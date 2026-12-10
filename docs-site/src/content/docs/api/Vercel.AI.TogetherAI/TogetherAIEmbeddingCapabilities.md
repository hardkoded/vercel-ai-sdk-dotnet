---
title: "TogetherAIEmbeddingCapabilities"
description: "Embedding capabilities of a Together AI model. Upstream spreads maxTokens into capabilities.embedding."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIEmbeddingCapabilities"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIEmbeddingCapabilities"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIEmbeddingCapabilities : EmbeddingCapabilities
```


Embedding capabilities of a Together AI model. Upstream spreads `maxTokens` into `capabilities.embedding`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [EmbeddingCapabilities](/api/Vercel.AI/EmbeddingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L84)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIEmbeddingCapabilities_MaxTokens_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIEmbeddingCapabilities_MaxTokens"></a>

### MaxTokens


```csharp
public int MaxTokens { get; init; }
```


Upstream `maxTokens`: maximum input tokens.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L87)
