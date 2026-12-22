---
title: "OpenAICompatibleEmbeddingModelOptions"
description: "OpenAI-compatible embedding options, sent under openaiCompatible. Assign it to ProviderOptions as it is. Maps to OpenAICompatibleEmbeddingModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI-compatible embedding options, sent under `openaiCompatible`. Assign it to `ProviderOptions` as it is. Maps to `OpenAICompatibleEmbeddingModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleEmbeddingModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_Dimensions_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


The number of dimensions of the output embeddings.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleEmbeddingModelOptions.cs#L20)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleEmbeddingModelOptions.cs#L17)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_User_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


An identifier of your end user, which helps the provider to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleEmbeddingModelOptions.cs#L23)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleEmbeddingModelOptions.cs#L26)
