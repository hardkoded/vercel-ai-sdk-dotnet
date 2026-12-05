---
title: "ClientRealtimeWebSocket"
description: "An IRealtimeWebSocket over ClientWebSocket. Stands in for the browser WebSocket that BrowserRealtimeTransport opens upstream."
editUrl: false
prev: false
next: false
sidebar:
  label: "ClientRealtimeWebSocket"
  hidden: true
---

<a id="Vercel_AI_ClientRealtimeWebSocket"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ClientRealtimeWebSocket : IRealtimeWebSocket
```


An [IRealtimeWebSocket](/api/Vercel.AI/IRealtimeWebSocket/) over [ClientWebSocket](https://learn.microsoft.com/dotnet/api/system.net.websockets.clientwebsocket). Stands in for the browser `WebSocket`
that `BrowserRealtimeTransport` opens upstream.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IRealtimeWebSocket](/api/Vercel.AI/IRealtimeWebSocket/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L14)

## Constructors

<a id="Vercel_AI_ClientRealtimeWebSocket__ctor_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `ClientRealtimeWebSocket(string, IReadOnlyList<string>?)`


```csharp
public ClientRealtimeWebSocket(string url, IReadOnlyList<string>? protocols = null)
```


Creates a socket for &lt;code class="paramref"&gt;url&lt;/code&gt;. It connects on [Start()](#Vercel_AI_ClientRealtimeWebSocket_Start).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `protocols` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L23)

## Properties

<a id="Vercel_AI_ClientRealtimeWebSocket_BufferedAmount_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_BufferedAmount"></a>

### BufferedAmount


```csharp
public long BufferedAmount { get; }
```


Always zero: [Send(EncodedRealtimeFrame)](#Vercel_AI_ClientRealtimeWebSocket_Send_Vercel_AI_EncodedRealtimeFrame_) completes when the frame is handed to the socket.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L50)

<a id="Vercel_AI_ClientRealtimeWebSocket_OnClose_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_OnClose"></a>

### OnClose


```csharp
public Action<RealtimeWebSocketCloseEvent>? OnClose { get; set; }
```


Called when the socket closes. Maps to `onclose`.

**Value:** [Action&lt;RealtimeWebSocketCloseEvent&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L62)

<a id="Vercel_AI_ClientRealtimeWebSocket_OnError_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_OnError"></a>

### OnError


```csharp
public Action? OnError { get; set; }
```


Called on a connection error. Maps to `onerror`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L59)

<a id="Vercel_AI_ClientRealtimeWebSocket_OnMessage_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_OnMessage"></a>

### OnMessage


```csharp
public Action<RealtimeWebSocketMessage>? OnMessage { get; set; }
```


Called with each message. Maps to `onmessage`.

**Value:** [Action&lt;RealtimeWebSocketMessage&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L56)

<a id="Vercel_AI_ClientRealtimeWebSocket_OnOpen_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_OnOpen"></a>

### OnOpen


```csharp
public Action? OnOpen { get; set; }
```


Called when the socket opens. Maps to `onopen`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L53)

<a id="Vercel_AI_ClientRealtimeWebSocket_ReadyState_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_ReadyState"></a>

### ReadyState


```csharp
public RealtimeWebSocketReadyState ReadyState { get; }
```


The state of the socket. Maps to `readyState`.

**Value:** [RealtimeWebSocketReadyState](/api/Vercel.AI/RealtimeWebSocketReadyState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L36)

## Methods

<a id="Vercel_AI_ClientRealtimeWebSocket_Close_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_Close"></a>

### Close()


```csharp
public void Close()
```


Starts closing the socket. Maps to `close`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L117)

<a id="Vercel_AI_ClientRealtimeWebSocket_Send_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_Send_Vercel_AI_EncodedRealtimeFrame_"></a>

### Send(EncodedRealtimeFrame)


```csharp
public void Send(EncodedRealtimeFrame frame)
```


Sends a frame. Maps to `send`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `frame` | [EncodedRealtimeFrame](/api/Vercel.AI/EncodedRealtimeFrame/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L74)

<a id="Vercel_AI_ClientRealtimeWebSocket_Start_"></a>
<a id="Vercel_AI_ClientRealtimeWebSocket_Start"></a>

### Start()


```csharp
public void Start()
```


Begins connecting. The transport calls it once every handler is set, because a browser socket connects on
construction and delivers its events later.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ClientRealtimeWebSocket.cs#L65)
