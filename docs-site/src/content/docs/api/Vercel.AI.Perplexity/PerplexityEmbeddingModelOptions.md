---
title: "PerplexityEmbeddingModelOptions"
description: "Perplexity embedding options. Assign it to ProviderOptions as it is. Maps to PerplexityEmbeddingModelOptions of perplexity-embedding-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Perplexity embedding options. Assign it to `ProviderOptions` as it is. Maps to `PerplexityEmbeddingModelOptions`
of `perplexity-embedding-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L25)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_Dimensions_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


Number of dimensions of the output embeddings.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L32)

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_EncodingFormat_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_EncodingFormat"></a>

### EncodingFormat


```csharp
public PerplexityEncodingFormat? EncodingFormat { get; set; }
```


Encoding format returned by the API.

**Value:** `PerplexityEncodingFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L35)

<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Perplexity_PerplexityEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityEmbeddingModelOptions.cs#L28)
