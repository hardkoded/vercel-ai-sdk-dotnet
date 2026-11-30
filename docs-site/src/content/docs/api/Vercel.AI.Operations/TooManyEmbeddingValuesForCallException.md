---
title: "TooManyEmbeddingValuesForCallException"
description: "One embedding call got more values than the model accepts. Maps to TooManyEmbeddingValuesForCallError."
editUrl: false
prev: false
next: false
sidebar:
  label: "TooManyEmbeddingValuesForCallException"
  hidden: true
---

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class TooManyEmbeddingValuesForCallException : AiSdkException, ISerializable
```


One embedding call got more values than the model accepts. Maps to `TooManyEmbeddingValuesForCallError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L202)

## Constructors

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException__ctor_"></a>
<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException__ctor_System_String_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `TooManyEmbeddingValuesForCallException(string, string, int, IReadOnlyList<string>)`


```csharp
public TooManyEmbeddingValuesForCallException(string provider, string modelId, int maxEmbeddingsPerCall, IReadOnlyList<string> values)
```


Creates the exception.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `maxEmbeddingsPerCall` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L205)

## Properties

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int MaxEmbeddingsPerCall { get; }
```


Maximum values the model accepts in one call.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L236)

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_ModelId_"></a>
<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L233)

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_Provider_"></a>
<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L230)

<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_Values_"></a>
<a id="Vercel_AI_Operations_TooManyEmbeddingValuesForCallException_Values"></a>

### Values


```csharp
public IReadOnlyList<string> Values { get; }
```


Values of the rejected call.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/OperationSupport.cs#L239)
