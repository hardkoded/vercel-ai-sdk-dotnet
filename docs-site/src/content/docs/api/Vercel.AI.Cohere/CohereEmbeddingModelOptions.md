---
title: "CohereEmbeddingModelOptions"
description: "Cohere embedding options. Assign it to ProviderOptions as it is. Maps to CohereEmbeddingModelOptions of cohere-embedding-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cohere embedding options. Assign it to `ProviderOptions` as it is. Maps to `CohereEmbeddingModelOptions` of
`cohere-embedding-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L89)

## Properties

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Content_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Content"></a>

### Content


```csharp
public IReadOnlyList<IReadOnlyList<CohereEmbeddingContentPart>?>? Content { get; set; }
```


One entry per value: the parts that are sent after the text of the value at the same index, or null for a
text-only value.

**Value:** [IReadOnlyList&lt;IReadOnlyList&lt;CohereEmbeddingContentPart&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L110)

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_EmbeddingType_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_EmbeddingType"></a>

### EmbeddingType


```csharp
public CohereEmbeddingType? EmbeddingType { get; set; }
```


The format of the returned embeddings.

**Value:** `CohereEmbeddingType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L101)

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L92)

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_InputType_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_InputType"></a>

### InputType


```csharp
public CohereInputType? InputType { get; set; }
```


Intended use of the embeddings.

**Value:** `CohereInputType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L95)

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_OutputDimension_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_OutputDimension"></a>

### OutputDimension


```csharp
public int? OutputDimension { get; set; }
```


The output dimension: 256, 512, 768, 1024, 1536 or 2048.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L104)

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Truncate_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_Truncate"></a>

### Truncate


```csharp
public CohereTruncate? Truncate { get; set; }
```


How inputs that exceed the token limit are truncated.

**Value:** `CohereTruncate?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L98)

## Methods

<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `cohere`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L113)
