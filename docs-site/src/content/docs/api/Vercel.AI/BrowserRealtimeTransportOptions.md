---
title: "BrowserRealtimeTransportOptions"
description: "Options of a BrowserRealtimeTransport. Maps to BrowserRealtimeTransportOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeTransportOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeTransportOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeTransportOptions
```


Options of a [BrowserRealtimeTransport](/api/Vercel.AI/BrowserRealtimeTransport/). Maps to `BrowserRealtimeTransportOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L12)

## Constructors

<a id="Vercel_AI_BrowserRealtimeTransportOptions__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions__ctor_Vercel_AI_Provider_IClientRealtimeModel_System_Func_Vercel_AI_Provider_RealtimeModelV4ServerEvent_System_Threading_Tasks_Task__System_Action_System_Exception__System_Action_System_Exception__"></a>

### `BrowserRealtimeTransportOptions(IClientRealtimeModel, Func<RealtimeModelV4ServerEvent, Task>, Action<Exception>, Action<Exception?>)`


```csharp
public BrowserRealtimeTransportOptions(IClientRealtimeModel model, Func<RealtimeModelV4ServerEvent, Task> onServerEvent, Action<Exception> onError, Action<Exception?> onClose)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) |  |
| `onServerEvent` | [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `onError` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onClose` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L15)

## Properties

<a id="Vercel_AI_BrowserRealtimeTransportOptions_CreateWebSocket_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_CreateWebSocket"></a>

### CreateWebSocket


```csharp
public Func<string, IReadOnlyList<string>?, IRealtimeWebSocket>? CreateWebSocket { get; init; }
```


Opens the socket for a URL and subprotocols. Stands in for the global `WebSocket` constructor. Defaults to a
[ClientWebSocket](https://learn.microsoft.com/dotnet/api/system.net.websockets.clientwebsocket).

**Value:** [Func&lt;string, IReadOnlyList&lt;string&gt;, IRealtimeWebSocket&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L50)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_Model_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_Model"></a>

### Model


```csharp
public IClientRealtimeModel Model { get; }
```


The model whose codec the transport uses. Maps to `model`.

**Value:** [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L29)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnClose_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnClose"></a>

### OnClose


```csharp
public Action<Exception?> OnClose { get; }
```


Called when the connection closed. Maps to `onClose`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L44)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnClosing_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnClosing"></a>

### OnClosing


```csharp
public Action? OnClosing { get; init; }
```


Called once when the connection starts closing. Maps to `onClosing`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L41)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnError_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnError"></a>

### OnError


```csharp
public Action<Exception> OnError { get; }
```


Receives recoverable errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L35)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnFatalError_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnFatalError"></a>

### OnFatalError


```csharp
public Action<Exception, Task?>? OnFatalError { get; init; }
```


Receives fatal errors with the drain of accepted events. Maps to `onFatalError`.

**Value:** [Action&lt;Exception, Task&gt;](https://learn.microsoft.com/dotnet/api/system.action-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L38)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnServerEvent_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_OnServerEvent"></a>

### OnServerEvent


```csharp
public Func<RealtimeModelV4ServerEvent, Task> OnServerEvent { get; }
```


Receives each normalized server event. Maps to `onServerEvent`.

**Value:** [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L32)

<a id="Vercel_AI_BrowserRealtimeTransportOptions_ScheduleTimeout_"></a>
<a id="Vercel_AI_BrowserRealtimeTransportOptions_ScheduleTimeout"></a>

### ScheduleTimeout


```csharp
public Func<TimeSpan, Action, IDisposable>? ScheduleTimeout { get; init; }
```


Schedules a callback after a delay and returns a handle that cancels it. Stands in for the global
`setTimeout` and `clearTimeout` of the drain timeout. Defaults to a [Timer](https://learn.microsoft.com/dotnet/api/system.threading.timer).

**Value:** [Func&lt;TimeSpan, Action, IDisposable&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L56)
