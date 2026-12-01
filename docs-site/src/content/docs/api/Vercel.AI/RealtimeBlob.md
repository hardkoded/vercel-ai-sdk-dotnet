---
title: "RealtimeBlob"
description: "A binary WebSocket message whose text is decoded on demand. Stands in for the JavaScript Blob that a browser WebSocket delivers."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeBlob"
  hidden: true
---

<a id="Vercel_AI_RealtimeBlob"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class RealtimeBlob
```


A binary WebSocket message whose text is decoded on demand. Stands in for the JavaScript `Blob` that a
browser WebSocket delivers.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeBlob.cs#L13)

## Constructors

<a id="Vercel_AI_RealtimeBlob__ctor_"></a>
<a id="Vercel_AI_RealtimeBlob__ctor_System_Byte___"></a>

### RealtimeBlob(byte[]?)


```csharp
public RealtimeBlob(byte[]? bytes = null)
```


Creates a blob over &lt;code class="paramref"&gt;bytes&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `bytes` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeBlob.cs#L18)

## Properties

<a id="Vercel_AI_RealtimeBlob_Size_"></a>
<a id="Vercel_AI_RealtimeBlob_Size"></a>

### Size


```csharp
public virtual long Size { get; }
```


The size in bytes. Maps to `size`.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeBlob.cs#L24)

## Methods

<a id="Vercel_AI_RealtimeBlob_TextAsync_"></a>
<a id="Vercel_AI_RealtimeBlob_TextAsync"></a>

### TextAsync()


```csharp
public virtual Task<string> TextAsync()
```


Decodes the content as UTF-8 text. Maps to `text()`.

**Returns:** [Task&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeBlob.cs#L27)
