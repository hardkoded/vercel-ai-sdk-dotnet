---
title: "RealtimeDataChannelMessage"
description: "A message received on a data channel: text, bytes or a RealtimeBlob. Stands in for the data of a MessageEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeDataChannelMessage"
  hidden: true
---

<a id="Vercel_AI_RealtimeDataChannelMessage"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeDataChannelMessage
```


A message received on a data channel: text, bytes or a [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/). Stands in for the
`data` of a `MessageEvent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L81)

## Properties

<a id="Vercel_AI_RealtimeDataChannelMessage_Blob_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_Blob"></a>

### Blob


```csharp
public RealtimeBlob? Blob { get; }
```


The blob of a binary message.

**Value:** [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L97)

<a id="Vercel_AI_RealtimeDataChannelMessage_Bytes_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_Bytes"></a>

### Bytes


```csharp
public byte[]? Bytes { get; }
```


The bytes of a binary message.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L94)

<a id="Vercel_AI_RealtimeDataChannelMessage_Text_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_Text"></a>

### Text


```csharp
public string? Text { get; }
```


The text of a text message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L91)

## Methods

<a id="Vercel_AI_RealtimeDataChannelMessage_FromBlob_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_FromBlob_Vercel_AI_RealtimeBlob_"></a>

### FromBlob(RealtimeBlob)


```csharp
public static RealtimeDataChannelMessage FromBlob(RealtimeBlob blob)
```


Creates a blob message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `blob` | [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/) |  |

**Returns:** [RealtimeDataChannelMessage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L108)

<a id="Vercel_AI_RealtimeDataChannelMessage_FromBytes_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_FromBytes_System_Byte___"></a>

### FromBytes(byte[])


```csharp
public static RealtimeDataChannelMessage FromBytes(byte[] bytes)
```


Creates a binary message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `bytes` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |

**Returns:** [RealtimeDataChannelMessage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L104)

<a id="Vercel_AI_RealtimeDataChannelMessage_FromText_"></a>
<a id="Vercel_AI_RealtimeDataChannelMessage_FromText_System_String_"></a>

### FromText(string)


```csharp
public static RealtimeDataChannelMessage FromText(string text)
```


Creates a text message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [RealtimeDataChannelMessage](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L100)
