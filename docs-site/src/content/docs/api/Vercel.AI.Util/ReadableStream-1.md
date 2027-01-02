---
title: "ReadableStream<T>"
description: "Pull-based readable stream. Supports enqueue, close, error, backpressure via pull, and a single reader."
editUrl: false
prev: false
next: false
sidebar:
  label: "ReadableStream<T>"
  hidden: true
---

<a id="Vercel_AI_Util_ReadableStream_1"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public class ReadableStream<T>
```


Pull-based readable stream. Supports enqueue, close, error, backpressure via pull, and a single reader.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L169)

## Constructors

<a id="Vercel_AI_Util_ReadableStream_1__ctor_"></a>
<a id="Vercel_AI_Util_ReadableStream_1__ctor_System_Action_Vercel_AI_Util_ReadableStreamController__0___System_Func_Vercel_AI_Util_ReadableStreamController__0__System_Threading_Tasks_Task__System_Func_System_Object_System_Threading_Tasks_Task__"></a>

### `ReadableStream(Action<ReadableStreamController<T>>?, Func<ReadableStreamController<T>, Task>?, Func<object?, Task>?)`


```csharp
public ReadableStream(Action<ReadableStreamController<T>>? start = null, Func<ReadableStreamController<T>, Task>? pull = null, Func<object?, Task>? cancel = null)
```


Creates a stream. `start` runs before the constructor returns. As a web stream with a high-water
mark of 1, the stream then calls `pull` while no chunk is queued, also before the first read. The
first call is made on the thread pool.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `start` | [Action&lt;ReadableStreamController&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `pull` | [Func&lt;ReadableStreamController&lt;T&gt;, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `cancel` | [Func&lt;object, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L193)

## Properties

<a id="Vercel_AI_Util_ReadableStream_1_Locked_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_Locked"></a>

### Locked


```csharp
public bool Locked { get; }
```


Whether a reader currently holds the lock.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L248)

## Methods

<a id="Vercel_AI_Util_ReadableStream_1_CancelAsync_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_CancelAsync_System_Object_"></a>

### CancelAsync(object?)


```csharp
public Task CancelAsync(object? reason = null)
```


Cancels the stream and discards the chunks that are still queued. Throws when a reader holds the lock.
`reason` is passed to the source's cancel callback.
The task fails with the error of that callback. The stream is cancelled either way.
The task of an errored stream fails with the error of the stream, and the callback does not run.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `reason` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L304)

<a id="Vercel_AI_Util_ReadableStream_1_From_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_From_System_Collections_Generic_IAsyncEnumerable__0__"></a>

### `From(IAsyncEnumerable<T>)`


```csharp
public static ReadableStream<T> From(IAsyncEnumerable<T> source)
```


Creates a stream that reads `source`. Cancelling the stream cancels the enumerator's token and disposes it.
An enumerator with a read in flight is disposed when that read ends.
Mirrors `ReadableStream.from`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `source` | [IAsyncEnumerable&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1) |  |

**Returns:** [ReadableStream&lt;T&gt;](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L703)

<a id="Vercel_AI_Util_ReadableStream_1_FromArray_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_FromArray_System_Collections_Generic_IReadOnlyList__0__"></a>

### `FromArray(IReadOnlyList<T>?)`


```csharp
public static ReadableStream<T> FromArray(IReadOnlyList<T>? values)
```


A stream that emits `values` and then closes.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `values` | [IReadOnlyList&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [ReadableStream&lt;T&gt;](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L884)

<a id="Vercel_AI_Util_ReadableStream_1_GetReader_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_GetReader"></a>

### GetReader()


```csharp
public ReadableStreamReader<T> GetReader()
```


Locks the stream and returns its reader.

**Returns:** `ReadableStreamReader&lt;T&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L284)

<a id="Vercel_AI_Util_ReadableStream_1_Tee_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_Tee"></a>

### Tee()


```csharp
public (ReadableStream<T> First, ReadableStream<T> Second) Tee()
```


Splits this stream into two branches that receive every chunk. The stream is locked, and cancelled once both branches
are cancelled, with an array of the two reasons. The cancel of a branch ends when that source cancel ends, or when this
stream fails or is read to its end first, so the first cancel waits for the other branch.
Mirrors `ReadableStream.tee()`.

**Returns:** `(ReadableStream&lt;T&gt; First, ReadableStream&lt;T&gt; Second)`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L540)

<a id="Vercel_AI_Util_ReadableStream_1_ToArrayAsync_"></a>
<a id="Vercel_AI_Util_ReadableStream_1_ToArrayAsync"></a>

### ToArrayAsync()


```csharp
public Task<List<T>> ToArrayAsync()
```


Reads every chunk into a list.

**Returns:** [Task&lt;List&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ReadableStream.cs#L324)
