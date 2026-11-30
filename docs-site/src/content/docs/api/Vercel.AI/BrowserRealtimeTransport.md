---
title: "BrowserRealtimeTransport"
description: "A WebSocket transport over ClientWebSocket. Maps to BrowserRealtimeTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeTransport"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeTransport"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeTransport : IBrowserRealtimeTransport, IDisposable
```


A WebSocket transport over [ClientWebSocket](https://learn.microsoft.com/dotnet/api/system.net.websockets.clientwebsocket). Maps to `BrowserRealtimeTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IBrowserRealtimeTransport](/api/Vercel.AI/IBrowserRealtimeTransport/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L100)

## Constructors

<a id="Vercel_AI_BrowserRealtimeTransport__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport__ctor_Vercel_AI_BrowserRealtimeTransportOptions_"></a>

### BrowserRealtimeTransport(BrowserRealtimeTransportOptions)


```csharp
public BrowserRealtimeTransport(BrowserRealtimeTransportOptions options)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeTransportOptions](/api/Vercel.AI/BrowserRealtimeTransportOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L113)

## Properties

<a id="Vercel_AI_BrowserRealtimeTransport_IsOpen_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_IsOpen"></a>

### IsOpen


```csharp
public bool IsOpen { get; }
```


Whether the socket is open. Maps to `isOpen`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L119)

## Methods

<a id="Vercel_AI_BrowserRealtimeTransport_Connect_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_Connect_Vercel_AI_BrowserRealtimeConnectOptions_"></a>

### Connect(BrowserRealtimeConnectOptions)


```csharp
public void Connect(BrowserRealtimeConnectOptions options)
```


Opens the connection. Maps to `connect`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeConnectOptions](/api/Vercel.AI/BrowserRealtimeConnectOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L122)

<a id="Vercel_AI_BrowserRealtimeTransport_Disconnect_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_Disconnect"></a>

### Disconnect()


```csharp
public void Disconnect()
```


Closes the connection. Maps to `disconnect`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L328)

<a id="Vercel_AI_BrowserRealtimeTransport_Dispose_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L429)

<a id="Vercel_AI_BrowserRealtimeTransport_Fail_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_Fail_System_Exception_"></a>

### Fail(Exception)


```csharp
public void Fail(Exception error)
```


Drains accepted events when media or protocol continuity is lost. Maps to `fail`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L426)

<a id="Vercel_AI_BrowserRealtimeTransport_Finish_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_Finish"></a>

### Finish()


```csharp
public Task Finish()
```


Drains accepted incoming events. Maps to `finish`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L397)

<a id="Vercel_AI_BrowserRealtimeTransport_SendEvent_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_SendEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Func_System_Boolean__System_Boolean_"></a>

### `SendEvent(RealtimeModelV4ClientEvent, Func<bool>?, bool)`


```csharp
public Task SendEvent(RealtimeModelV4ClientEvent clientEvent, Func<bool>? shouldSend = null, bool automaticAudio = false)
```


Sends an event. Maps to `sendEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `shouldSend` | [Func&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `automaticAudio` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L352)

<a id="Vercel_AI_BrowserRealtimeTransport_SendRaw_"></a>
<a id="Vercel_AI_BrowserRealtimeTransport_SendRaw_System_Text_Json_Nodes_JsonNode_"></a>

### SendRaw(JsonNode?)


```csharp
public void SendRaw(JsonNode? data)
```


Sends a serialized message. Maps to `sendRaw`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L400)
