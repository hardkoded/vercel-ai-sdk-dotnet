---
title: "ServerResponse"
description: "Byte sink with status, headers, and optional write backpressure. Mirrors the subset of Node ServerResponse used by the text-stream helpers. Call Destroy() wh..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ServerResponse"
  hidden: true
---

<a id="Vercel_AI_Util_ServerResponse"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class ServerResponse
```


Byte sink with status, headers, and optional write backpressure.
Mirrors the subset of Node `ServerResponse` used by the text-stream helpers.
Call [Destroy()](#Vercel_AI_Util_ServerResponse_Destroy) when the client disconnects.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L14)

## Constructors

<a id="Vercel_AI_Util_ServerResponse__ctor_"></a>
<a id="Vercel_AI_Util_ServerResponse__ctor"></a>

### ServerResponse()


```csharp
public ServerResponse()
```


Creates an empty response.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L25)

## Properties

<a id="Vercel_AI_Util_ServerResponse_Destroyed_"></a>
<a id="Vercel_AI_Util_ServerResponse_Destroyed"></a>

### Destroyed


```csharp
public bool Destroyed { get; }
```


Whether [Destroy()](#Vercel_AI_Util_ServerResponse_Destroy) has run. Maps to Node `destroyed`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L50)

<a id="Vercel_AI_Util_ServerResponse_DrainCount_"></a>
<a id="Vercel_AI_Util_ServerResponse_DrainCount"></a>

### DrainCount


```csharp
public int DrainCount { get; }
```


How many times [SimulateDrain()](#Vercel_AI_Util_ServerResponse_SimulateDrain) ran.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L68)

<a id="Vercel_AI_Util_ServerResponse_EnableBackpressure_"></a>
<a id="Vercel_AI_Util_ServerResponse_EnableBackpressure"></a>

### EnableBackpressure


```csharp
public bool EnableBackpressure { get; set; }
```


When true, the first write succeeds and later writes return false until [SimulateDrain()](#Vercel_AI_Util_ServerResponse_SimulateDrain).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L71)

<a id="Vercel_AI_Util_ServerResponse_Ended_"></a>
<a id="Vercel_AI_Util_ServerResponse_Ended"></a>

### Ended


```csharp
public bool Ended { get; }
```


Whether [End()](#Vercel_AI_Util_ServerResponse_End) has run.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L47)

<a id="Vercel_AI_Util_ServerResponse_Flush_"></a>
<a id="Vercel_AI_Util_ServerResponse_Flush"></a>

### Flush


```csharp
public Action<ServerResponse>? Flush { get; set; }
```


Called after each successful [Write(byte\[\])](#Vercel_AI_Util_ServerResponse_Write_System_Byte___) with this response.

**Value:** [Action&lt;ServerResponse&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L74)

<a id="Vercel_AI_Util_ServerResponse_Headers_"></a>
<a id="Vercel_AI_Util_ServerResponse_Headers"></a>

### Headers


```csharp
public Dictionary<string, object> Headers { get; }
```


Lowercased headers. Repeated names become a string array.

**Value:** [Dictionary&lt;string, object&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L38)

<a id="Vercel_AI_Util_ServerResponse_StatusCode_"></a>
<a id="Vercel_AI_Util_ServerResponse_StatusCode"></a>

### StatusCode


```csharp
public int StatusCode { get; }
```


Status code passed to [WriteHead(int, string)](#Vercel_AI_Util_ServerResponse_WriteHead_System_Int32_System_String_).

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L32)

<a id="Vercel_AI_Util_ServerResponse_StatusMessage_"></a>
<a id="Vercel_AI_Util_ServerResponse_StatusMessage"></a>

### StatusMessage


```csharp
public string StatusMessage { get; }
```


Status text passed to [WriteHead(int, string)](#Vercel_AI_Util_ServerResponse_WriteHead_System_Int32_System_String_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L35)

<a id="Vercel_AI_Util_ServerResponse_WriteCallCount_"></a>
<a id="Vercel_AI_Util_ServerResponse_WriteCallCount"></a>

### WriteCallCount


```csharp
public int WriteCallCount { get; }
```


How many times [Write(byte\[\])](#Vercel_AI_Util_ServerResponse_Write_System_Byte___) was called.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L44)

<a id="Vercel_AI_Util_ServerResponse_WrittenChunks_"></a>
<a id="Vercel_AI_Util_ServerResponse_WrittenChunks"></a>

### WrittenChunks


```csharp
public List<byte[]> WrittenChunks { get; }
```


Chunks accepted by [Write(byte\[\])](#Vercel_AI_Util_ServerResponse_Write_System_Byte___).

**Value:** [List&lt;byte\[\]&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L41)

## Events

<a id="Vercel_AI_Util_ServerResponse_Closed"></a>

### Closed


```csharp
public event EventHandler? Closed
```


Raised once, when [Destroy()](#Vercel_AI_Util_ServerResponse_Destroy) runs. Maps to the Node `close` event of a destroyed response.

**Value:** [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L62)

## Methods

<a id="Vercel_AI_Util_ServerResponse_Destroy_"></a>
<a id="Vercel_AI_Util_ServerResponse_Destroy"></a>

### Destroy()


```csharp
public void Destroy()
```


Marks the client connection as gone, for example from `HttpContext.RequestAborted`. A pending
[WaitForDrainAsync(CancellationToken)](#Vercel_AI_Util_ServerResponse_WaitForDrainAsync_System_Threading_CancellationToken_) completes, and [WriteAsync(ServerResponse, ReadableStream&lt;byte\[\]&gt;, int?, string, HeaderCollection, CancellationToken)](/api/Vercel.AI.Util/ServerResponseWriter/#Vercel_AI_Util_ServerResponseWriter_WriteAsync_Vercel_AI_Util_ServerResponse_Vercel_AI_Util_ReadableStream_System_Byte____System_Nullable_System_Int32__System_String_Vercel_AI_Util_HeaderCollection_System_Threading_CancellationToken_) cancels its stream
and writes no more chunks. Maps to Node `destroy`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L236)

<a id="Vercel_AI_Util_ServerResponse_End_"></a>
<a id="Vercel_AI_Util_ServerResponse_End"></a>

### End()


```csharp
public void End()
```


Marks the response finished.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L225)

<a id="Vercel_AI_Util_ServerResponse_GetDecodedChunks_"></a>
<a id="Vercel_AI_Util_ServerResponse_GetDecodedChunks"></a>

### GetDecodedChunks()


```csharp
public List<string> GetDecodedChunks()
```


Decodes each written chunk as UTF-8.

**Returns:** [List&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L270)

<a id="Vercel_AI_Util_ServerResponse_SetHeaders_"></a>
<a id="Vercel_AI_Util_ServerResponse_SetHeaders_Vercel_AI_Util_HeaderCollection_"></a>

### SetHeaders(HeaderCollection?)


```csharp
public void SetHeaders(HeaderCollection? headers)
```


Stores headers, lowercasing names and grouping duplicates.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `headers` | [HeaderCollection](/api/Vercel.AI.Util/HeaderCollection/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L77)

<a id="Vercel_AI_Util_ServerResponse_SimulateDrain_"></a>
<a id="Vercel_AI_Util_ServerResponse_SimulateDrain"></a>

### SimulateDrain()


```csharp
public void SimulateDrain()
```


Releases a write that returned false.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L154)

<a id="Vercel_AI_Util_ServerResponse_WaitForDrainAsync_"></a>
<a id="Vercel_AI_Util_ServerResponse_WaitForDrainAsync_System_Threading_CancellationToken_"></a>

### WaitForDrainAsync(CancellationToken)


```csharp
public Task WaitForDrainAsync(CancellationToken cancellationToken = default)
```


Completes when [SimulateDrain()](#Vercel_AI_Util_ServerResponse_SimulateDrain) runs, or at once when it already ran after the last held write.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L172)

<a id="Vercel_AI_Util_ServerResponse_WaitForEndAsync_"></a>
<a id="Vercel_AI_Util_ServerResponse_WaitForEndAsync"></a>

### WaitForEndAsync()


```csharp
public Task WaitForEndAsync()
```


Completes when [End()](#Vercel_AI_Util_ServerResponse_End) runs. A writer does not end a [Destroyed](#Vercel_AI_Util_ServerResponse_Destroyed) response.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L264)

<a id="Vercel_AI_Util_ServerResponse_Write_"></a>
<a id="Vercel_AI_Util_ServerResponse_Write_System_Byte___"></a>

### Write(byte[])


```csharp
public bool Write(byte[] chunk)
```


Appends `chunk`. Returns false when the caller should wait for drain.
A [Destroyed](#Vercel_AI_Util_ServerResponse_Destroyed) response drops the chunk and returns false.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `chunk` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L121)

<a id="Vercel_AI_Util_ServerResponse_WriteHead_"></a>
<a id="Vercel_AI_Util_ServerResponse_WriteHead_System_Int32_System_String_"></a>

### WriteHead(int, string?)


```csharp
public void WriteHead(int statusCode, string? statusText = null)
```


Sets the status code and, when provided, the status text.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `statusText` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/ServerResponse.cs#L108)
