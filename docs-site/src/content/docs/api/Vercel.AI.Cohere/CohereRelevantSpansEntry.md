---
title: "CohereRelevantSpansEntry"
description: "Relevant spans of one reranked document."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRelevantSpansEntry"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed record CohereRelevantSpansEntry : IEquatable<CohereRelevantSpansEntry>
```


Relevant spans of one reranked document.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;CohereRelevantSpansEntry&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1082)

## Constructors

<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry__ctor_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry__ctor_System_Int32_System_Collections_Generic_IReadOnlyList_Vercel_AI_Cohere_CohereRelevantSpan__"></a>

### `CohereRelevantSpansEntry(int, IReadOnlyList<CohereRelevantSpan>)`


```csharp
public CohereRelevantSpansEntry(int Index, IReadOnlyList<CohereRelevantSpan> Spans)
```


Relevant spans of one reranked document.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Index` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `Spans` | [IReadOnlyList&lt;CohereRelevantSpan&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1082)

## Properties

<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry_Index_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry_Index"></a>

### Index


```csharp
public int Index { get; init; }
```


**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1082)

<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry_Spans_"></a>
<a id="Vercel_AI_Cohere_CohereRelevantSpansEntry_Spans"></a>

### Spans


```csharp
public IReadOnlyList<CohereRelevantSpan> Spans { get; init; }
```


**Value:** [IReadOnlyList&lt;CohereRelevantSpan&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1082)
