---
title: "GoogleVertexRagStoreOptions"
description: "Arguments of String)."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexRagStoreOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexRagStoreOptions
```


Arguments of `String)`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L41)

## Constructors

<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions__ctor_"></a>
<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions__ctor_System_String_"></a>

### GoogleVertexRagStoreOptions(string)


```csharp
public GoogleVertexRagStoreOptions(string ragCorpus)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `ragCorpus` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L44)

## Properties

<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions_RagCorpus_"></a>
<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions_RagCorpus"></a>

### RagCorpus


```csharp
public string RagCorpus { get; }
```


The RAG corpus resource name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L50)

<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions_TopK_"></a>
<a id="Vercel_AI_Google_GoogleVertexRagStoreOptions_TopK"></a>

### TopK


```csharp
public int? TopK { get; init; }
```


Number of results to retrieve.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L53)
