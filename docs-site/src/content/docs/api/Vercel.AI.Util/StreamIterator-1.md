---
title: "StreamIterator<T>"
description: "Async iterator over a ReadableStream<T>."
editUrl: false
prev: false
next: false
sidebar:
  label: "StreamIterator<T>"
  hidden: true
---

<a id="Vercel_AI_Util_StreamIterator_1"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class StreamIterator<T>
```


Async iterator over a [ReadableStream&lt;T&gt;](/api/Vercel.AI.Util/ReadableStream-1/).

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L1184)

## Methods

<a id="Vercel_AI_Util_StreamIterator_1_NextAsync_"></a>
<a id="Vercel_AI_Util_StreamIterator_1_NextAsync"></a>

### NextAsync()


```csharp
public Task<IteratorResult<T>> NextAsync()
```


Reads the next chunk.

**Returns:** [Task&lt;IteratorResult&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L1198)

<a id="Vercel_AI_Util_StreamIterator_1_ReturnAsync_"></a>
<a id="Vercel_AI_Util_StreamIterator_1_ReturnAsync_System_Object_"></a>

### ReturnAsync(object?)


```csharp
public Task<IteratorResult<T>> ReturnAsync(object? reason = null)
```


Stops iteration and cancels the stream.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `reason` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [Task&lt;IteratorResult&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L1228)

<a id="Vercel_AI_Util_StreamIterator_1_ThrowAsync_"></a>
<a id="Vercel_AI_Util_StreamIterator_1_ThrowAsync_System_Exception_"></a>

### ThrowAsync(Exception)


```csharp
public Task ThrowAsync(Exception error)
```


Stops iteration, cancels the stream, and throws `error`. When the cancel fails, its error is
thrown instead, as upstream's `throw` does.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L1238)
