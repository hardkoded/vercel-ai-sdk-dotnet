---
title: "EncodeRealtimeFrame"
description: "Wire budgets and frame encoding of the live continuous transports. Maps to encode-realtime-frame.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "EncodeRealtimeFrame"
  hidden: true
---

<a id="Vercel_AI_EncodeRealtimeFrame"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class EncodeRealtimeFrame
```


Wire budgets and frame encoding of the live continuous transports. Maps to `encode-realtime-frame.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L43)

## Fields

<a id="Vercel_AI_EncodeRealtimeFrame_MaxBufferedBytes"></a>

### MaxBufferedBytes


```csharp
public const int MaxBufferedBytes = 131072
```


The largest backlog of unsent bytes. Maps to `REALTIME_MAX_BUFFERED_BYTES`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L49)

<a id="Vercel_AI_EncodeRealtimeFrame_MaxFrameBytes"></a>

### MaxFrameBytes


```csharp
public const int MaxFrameBytes = 131072
```


The largest frame in bytes. Maps to `REALTIME_MAX_FRAME_BYTES`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L46)

## Methods

<a id="Vercel_AI_EncodeRealtimeFrame_AssertRealtimeFrameBudget_"></a>
<a id="Vercel_AI_EncodeRealtimeFrame_AssertRealtimeFrameBudget_Vercel_AI_EncodedRealtimeFrame_System_Int64_"></a>

### AssertRealtimeFrameBudget(EncodedRealtimeFrame, long)


```csharp
public static void AssertRealtimeFrameBudget(EncodedRealtimeFrame frame, long bufferedAmount)
```


Throws when the frame exceeds the frame limit or would overflow the send buffer. Maps to `assertRealtimeFrameBudget`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `frame` | [EncodedRealtimeFrame](/api/Vercel.AI/EncodedRealtimeFrame/) |  |
| `bufferedAmount` | [long](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L90)

<a id="Vercel_AI_EncodeRealtimeFrame_Encode_"></a>
<a id="Vercel_AI_EncodeRealtimeFrame_Encode_System_Text_Json_Nodes_JsonNode_"></a>

### Encode(JsonNode?)


```csharp
public static EncodedRealtimeFrame Encode(JsonNode? value)
```


Serializes once, measuring the exact payload passed to the socket. A [JsonValue](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonvalue) that wraps a
`byte[]`, an `ArraySegment<byte>` or a [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/) is binary, and one that wraps
a string is sent as it is. Anything else is sent as its JSON. Maps to `encodeRealtimeFrame`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode) |  |

**Returns:** [EncodedRealtimeFrame](/api/Vercel.AI/EncodedRealtimeFrame/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/EncodeRealtimeFrame.cs#L56)
