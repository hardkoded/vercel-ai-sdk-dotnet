---
title: "GoogleEmbeddingModelOptions"
description: "Provider options of Google embedding models. Assign it to ProviderOptions as it is. Maps to GoogleEmbeddingModelOptions of google-embedding-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of Google embedding models. Assign it to `ProviderOptions` as it is. Maps to
`GoogleEmbeddingModelOptions` of `google-embedding-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L144)

## Properties

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_Content_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_Content"></a>

### Content


```csharp
public IReadOnlyList<IReadOnlyList<GoogleEmbeddingContentPart>?>? Content { get; set; }
```


Per-value multimodal content parts. Each entry belongs to the embedding value at the same index, and is
&lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; for a text-only value. The length must match the number of values.

**Value:** [IReadOnlyList&lt;IReadOnlyList&lt;GoogleEmbeddingContentPart&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L159)

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L147)

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_OutputDimensionality_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_OutputDimensionality"></a>

### OutputDimensionality


```csharp
public int? OutputDimensionality { get; set; }
```


A reduced dimension for the output embedding. Excess values are truncated from the end.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L150)

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_TaskType_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_TaskType"></a>

### TaskType


```csharp
public GoogleEmbeddingTaskType? TaskType { get; set; }
```


The intended use of the embeddings.

**Value:** `GoogleEmbeddingTaskType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L153)

## Methods

<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A content entry has no parts. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L163)
