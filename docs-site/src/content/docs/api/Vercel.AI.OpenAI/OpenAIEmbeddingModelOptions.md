---
title: "OpenAIEmbeddingModelOptions"
description: "OpenAI embedding options. Assign it to ProviderOptions as it is. Maps to OpenAIEmbeddingModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI embedding options. Assign it to `ProviderOptions` as it is. Maps to `OpenAIEmbeddingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Embedding/OpenAIEmbeddingModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_Dimensions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


The number of dimensions of the output embeddings. `text-embedding-3` and later.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Embedding/OpenAIEmbeddingModelOptions.cs#L20)

<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Embedding/OpenAIEmbeddingModelOptions.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


An identifier of your end user, which helps OpenAI to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Embedding/OpenAIEmbeddingModelOptions.cs#L23)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Embedding/OpenAIEmbeddingModelOptions.cs#L26)
