---
title: "ConnectRealtimeOptions"
description: "The options of ConnectAsync(ConnectRealtimeOptions). Maps to the parameter of connectRealtime."
editUrl: false
prev: false
next: false
sidebar:
  label: "ConnectRealtimeOptions"
  hidden: true
---

<a id="Vercel_AI_ConnectRealtimeOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ConnectRealtimeOptions
```


The options of [ConnectAsync(ConnectRealtimeOptions)](/api/Vercel.AI/ConnectRealtime/#Vercel_AI_ConnectRealtime_ConnectAsync_Vercel_AI_ConnectRealtimeOptions_). Maps to the parameter of `connectRealtime`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L15)

## Constructors

<a id="Vercel_AI_ConnectRealtimeOptions__ctor_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions__ctor_Vercel_AI_Provider_IRealtimeModel_"></a>

### ConnectRealtimeOptions(IRealtimeModel)


```csharp
public ConnectRealtimeOptions(IRealtimeModel model)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L18)

## Properties

<a id="Vercel_AI_ConnectRealtimeOptions_AbortSignal_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_AbortSignal"></a>

### AbortSignal


```csharp
public CancellationToken AbortSignal { get; init; }
```


Fails the connection promise while connecting and errors the event iterator after opening. Maps to `abortSignal`.

**Value:** [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L48)

<a id="Vercel_AI_ConnectRealtimeOptions_Intent_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_Intent"></a>

### Intent


```csharp
public RealtimeModelV4SessionIntent? Intent { get; init; }
```


Session intent passed to the model. Null uses the model default. Maps to `intent`.

**Value:** `RealtimeModelV4SessionIntent?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L39)

<a id="Vercel_AI_ConnectRealtimeOptions_Model_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_Model"></a>

### Model


```csharp
public IRealtimeModel Model { get; }
```


A realtime model that supports server-owned WebSocket connections. Maps to `model`.

**Value:** [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L24)

<a id="Vercel_AI_ConnectRealtimeOptions_SendStartupEvent_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_SendStartupEvent"></a>

### SendStartupEvent


```csharp
public bool SendStartupEvent { get; init; }
```


Whether to send the startup event. Set to `false` to send it yourself. A .NET-only stand-in for
`sessionConfig: false`, because C# has no `config | false` union.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L36)

<a id="Vercel_AI_ConnectRealtimeOptions_SessionConfig_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_SessionConfig"></a>

### SessionConfig


```csharp
public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
```


Sent as the model's startup event (`session-update` or `session-start`) right after the socket opens.
Null starts with provider defaults (`{}`). Maps to `sessionConfig`.

**Value:** [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L30)

<a id="Vercel_AI_ConnectRealtimeOptions_WebSocket_"></a>
<a id="Vercel_AI_ConnectRealtimeOptions_WebSocket"></a>

### WebSocket


```csharp
public WebSocketFactory? WebSocket { get; init; }
```


A WebSocket implementation that accepts headers. Null uses [ClientWebSocket](https://learn.microsoft.com/dotnet/api/system.net.websockets.clientwebsocket).
Maps to `webSocket`.

**Value:** [WebSocketFactory](/api/Vercel.AI.ProviderUtils/WebSocketFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L45)
