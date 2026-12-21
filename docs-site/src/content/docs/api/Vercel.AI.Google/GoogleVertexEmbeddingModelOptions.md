---
title: "GoogleVertexEmbeddingModelOptions"
description: "Provider options of Google Vertex embedding models. Assign it to ProviderOptions as it is. Maps to GoogleVertexEmbeddingModelOptions of google-vertex-embeddi..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexEmbeddingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexEmbeddingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of Google Vertex embedding models. Assign it to `ProviderOptions` as it is. Maps to
`GoogleVertexEmbeddingModelOptions` of `google-vertex-embedding-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L174)

## Properties

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_AutoTruncate_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_AutoTruncate"></a>

### AutoTruncate


```csharp
public bool? AutoTruncate { get; set; }
```


Truncates input text that is too long. When false, an error is returned instead. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L189)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Content_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Content"></a>

### Content


```csharp
public IReadOnlyList<IReadOnlyList<GoogleEmbeddingContentPart>?>? Content { get; set; }
```


Per-value multimodal content parts. Each entry belongs to the embedding value at the same index, and is
&lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; for a text-only value. The length must match the number of values. Only models that use
the `embedContent` endpoint, such as `gemini-embedding-2`, support it.

**Value:** [IReadOnlyList&lt;IReadOnlyList&lt;GoogleEmbeddingContentPart&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L196)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L177)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_OutputDimensionality_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_OutputDimensionality"></a>

### OutputDimensionality


```csharp
public int? OutputDimensionality { get; set; }
```


A reduced dimension for the output embedding. Excess values are truncated from the end.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L180)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_TaskType_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_TaskType"></a>

### TaskType


```csharp
public GoogleEmbeddingTaskType? TaskType { get; set; }
```


The intended use of the embeddings.

**Value:** `GoogleEmbeddingTaskType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L183)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Title_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The title of the document being embedded. Only valid with [RetrievalDocument](/api/Vercel.AI.Google/GoogleEmbeddingTaskType/#Vercel_AI_Google_GoogleEmbeddingTaskType_RetrievalDocument).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L186)

## Methods

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `googleVertex` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A content entry has no parts. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L200)
