---
title: "VoyageEmbeddingModelOptions"
description: "Voyage embedding options. Assign it to ProviderOptions as it is. Maps to VoyageEmbeddingModelOptions of voyage-embedding-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "VoyageEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Voyage](/api/Vercel.AI.Voyage/)


```csharp
public sealed class VoyageEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Voyage embedding options. Assign it to `ProviderOptions` as it is. Maps to `VoyageEmbeddingModelOptions` of
`voyage-embedding-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L44)

## Properties

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L47)

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_InputType_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_InputType"></a>

### InputType


```csharp
public VoyageInputType? InputType { get; set; }
```


Type of the input.

**Value:** `VoyageInputType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L51)

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_OutputDimension_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_OutputDimension"></a>

### OutputDimension


```csharp
public int? OutputDimension { get; set; }
```


Number of dimensions of the output embeddings.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L57)

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_OutputDtype_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_OutputDtype"></a>

### OutputDtype


```csharp
public VoyageOutputDtype? OutputDtype { get; set; }
```


Data type of the returned embeddings.

**Value:** `VoyageOutputDtype?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L60)

<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_Truncation_"></a>
<a id="Vercel_AI_Voyage_VoyageEmbeddingModelOptions_Truncation"></a>

### Truncation


```csharp
public bool? Truncation { get; set; }
```


Whether over-length inputs are truncated.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageEmbeddingModelOptions.cs#L54)
