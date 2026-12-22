---
title: "PerplexityEncodingFormat"
description: "Encoding format of Perplexity embeddings."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityEncodingFormat"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityEncodingFormat"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public enum PerplexityEncodingFormat
```


Encoding format of Perplexity embeddings.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L12)

## Fields

<a id="Vercel_AI_Perplexity_PerplexityEncodingFormat_Base64Binary"></a>

### Base64Binary


```csharp
Base64Binary = 1
```


`base64_binary`: packed bits, compared by Hamming distance.

**Value:** [PerplexityEncodingFormat](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L18)

<a id="Vercel_AI_Perplexity_PerplexityEncodingFormat_Base64Int8"></a>

### Base64Int8


```csharp
Base64Int8 = 0
```


`base64_int8`: signed int8 values, compared by cosine similarity.

**Value:** [PerplexityEncodingFormat](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L15)
