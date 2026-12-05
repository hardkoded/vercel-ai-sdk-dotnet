---
title: "RealtimeWebSocketMessage"
description: "A message received from a socket. Exactly one of the properties is set. Maps to MessageEvent.data."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeWebSocketMessage"
  hidden: true
---

<a id="Vercel_AI_RealtimeWebSocketMessage"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeWebSocketMessage
```


A message received from a socket. Exactly one of the properties is set. Maps to `MessageEvent.data`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L24)

## Constructors

<a id="Vercel_AI_RealtimeWebSocketMessage__ctor_"></a>
<a id="Vercel_AI_RealtimeWebSocketMessage__ctor_System_Byte___"></a>

### RealtimeWebSocketMessage(byte[])


```csharp
public RealtimeWebSocketMessage(byte[] bytes)
```


Creates a binary message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `bytes` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L33)

<a id="Vercel_AI_RealtimeWebSocketMessage__ctor_System_String_"></a>

### RealtimeWebSocketMessage(string)


```csharp
public RealtimeWebSocketMessage(string text)
```


Creates a text message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L27)

<a id="Vercel_AI_RealtimeWebSocketMessage__ctor_Vercel_AI_RealtimeBlob_"></a>

### RealtimeWebSocketMessage(RealtimeBlob)


```csharp
public RealtimeWebSocketMessage(RealtimeBlob blob)
```


Creates a blob message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `blob` | [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L39)

## Properties

<a id="Vercel_AI_RealtimeWebSocketMessage_Blob_"></a>
<a id="Vercel_AI_RealtimeWebSocketMessage_Blob"></a>

### Blob


```csharp
public RealtimeBlob? Blob { get; }
```


The content of a blob message.

**Value:** [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L51)

<a id="Vercel_AI_RealtimeWebSocketMessage_Bytes_"></a>
<a id="Vercel_AI_RealtimeWebSocketMessage_Bytes"></a>

### Bytes


```csharp
public byte[]? Bytes { get; }
```


The content of a binary message.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L48)

<a id="Vercel_AI_RealtimeWebSocketMessage_Text_"></a>
<a id="Vercel_AI_RealtimeWebSocketMessage_Text"></a>

### Text


```csharp
public string? Text { get; }
```


The text of a text message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L45)
