---
title: "EncodedRealtimeFrame"
description: "The payload of a realtime WebSocket frame and its exact size on the wire. Maps to EncodedRealtimeFrame. Exactly one of Text, Bytes and Blob is set."
editUrl: false
prev: false
next: false
sidebar:
  label: "EncodedRealtimeFrame"
  hidden: true
---

<a id="Vercel_AI_EncodedRealtimeFrame"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class EncodedRealtimeFrame
```


The payload of a realtime WebSocket frame and its exact size on the wire. Maps to `EncodedRealtimeFrame`.
Exactly one of [Text](#Vercel_AI_EncodedRealtimeFrame_Text), [Bytes](#Vercel_AI_EncodedRealtimeFrame_Bytes) and [Blob](#Vercel_AI_EncodedRealtimeFrame_Blob) is set.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L14)

## Properties

<a id="Vercel_AI_EncodedRealtimeFrame_Blob_"></a>
<a id="Vercel_AI_EncodedRealtimeFrame_Blob"></a>

### Blob


```csharp
public RealtimeBlob? Blob { get; }
```


The blob payload.

**Value:** [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L36)

<a id="Vercel_AI_EncodedRealtimeFrame_ByteLength_"></a>
<a id="Vercel_AI_EncodedRealtimeFrame_ByteLength"></a>

### ByteLength


```csharp
public long ByteLength { get; }
```


The size in bytes of the payload handed to the socket. Maps to `byteLength`.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L39)

<a id="Vercel_AI_EncodedRealtimeFrame_Bytes_"></a>
<a id="Vercel_AI_EncodedRealtimeFrame_Bytes"></a>

### Bytes


```csharp
public ArraySegment<byte>? Bytes { get; }
```


The binary payload, a view over the array that may start past its first byte.

**Value:** [ArraySegment&lt;byte&gt;?](https://learn.microsoft.com/dotnet/api/system.arraysegment-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L33)

<a id="Vercel_AI_EncodedRealtimeFrame_Text_"></a>
<a id="Vercel_AI_EncodedRealtimeFrame_Text"></a>

### Text


```csharp
public string? Text { get; }
```


The text payload.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L30)
