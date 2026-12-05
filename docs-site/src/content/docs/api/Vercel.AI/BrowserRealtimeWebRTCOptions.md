---
title: "BrowserRealtimeWebRTCOptions"
description: "The options of a BrowserRealtimeWebRTC. Maps to the constructor options of BrowserRealtimeWebRTC."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeWebRTCOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeWebRTCOptions
```


The options of a [BrowserRealtimeWebRTC](/api/Vercel.AI/BrowserRealtimeWebRTC/). Maps to the constructor options of `BrowserRealtimeWebRTC`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L15)

## Constructors

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions__ctor_Vercel_AI_Provider_IClientRealtimeModel_System_Func_Vercel_AI_Provider_RealtimeModelV4ServerEvent_System_Threading_Tasks_Task__System_Action_System_Exception__System_Action_System_Exception__System_Action_System_Boolean__System_Action_System_Boolean__Vercel_AI_RealtimeWebRTCEnvironment_"></a>

### `BrowserRealtimeWebRTCOptions(IClientRealtimeModel, Func<RealtimeModelV4ServerEvent, Task>, Action<Exception>, Action<Exception?>, Action<bool>, Action<bool>, RealtimeWebRTCEnvironment)`


```csharp
public BrowserRealtimeWebRTCOptions(IClientRealtimeModel model, Func<RealtimeModelV4ServerEvent, Task> onEvent, Action<Exception> onError, Action<Exception?> onClose, Action<bool> onCapturing, Action<bool> onPlaying, RealtimeWebRTCEnvironment environment)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) |  |
| `onEvent` | [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `onError` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onClose` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onCapturing` | [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onPlaying` | [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `environment` | [RealtimeWebRTCEnvironment](/api/Vercel.AI/RealtimeWebRTCEnvironment/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L18)

## Properties

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_DisconnectTimeoutMs_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_DisconnectTimeoutMs"></a>

### DisconnectTimeoutMs


```csharp
public int? DisconnectTimeoutMs { get; init; }
```


How long a disconnected peer may recover. Defaults to 5000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L62)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_Environment_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_Environment"></a>

### Environment


```csharp
public RealtimeWebRTCEnvironment Environment { get; }
```


The browser APIs the transport uses. A .NET-only concern.

**Value:** [RealtimeWebRTCEnvironment](/api/Vercel.AI/RealtimeWebRTCEnvironment/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L56)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_Model_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_Model"></a>

### Model


```csharp
public IClientRealtimeModel Model { get; }
```


The model whose codec the transport uses.

**Value:** [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L38)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnCapturing_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnCapturing"></a>

### OnCapturing


```csharp
public Action<bool> OnCapturing { get; }
```


Receives whether the microphone is being sent.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L50)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnClose_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnClose"></a>

### OnClose


```csharp
public Action<Exception?> OnClose { get; }
```


Receives the close of the connection, with its error when it was not clean.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L47)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnClosing_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnClosing"></a>

### OnClosing


```csharp
public Action? OnClosing { get; init; }
```


Called once when teardown begins, before capture callbacks.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L81)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnError_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnError"></a>

### OnError


```csharp
public Action<Exception> OnError { get; }
```


Receives recoverable errors.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L44)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnEvent_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnEvent"></a>

### OnEvent


```csharp
public Func<RealtimeModelV4ServerEvent, Task> OnEvent { get; }
```


Receives each normalized server event.

**Value:** [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L41)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnFatalError_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnFatalError"></a>

### OnFatalError


```csharp
public Action<Exception, Task?>? OnFatalError { get; init; }
```


Receives a fatal error and the drain of accepted events, instead of the transport closing itself.

**Value:** [Action&lt;Exception, Task&gt;](https://learn.microsoft.com/dotnet/api/system.action-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L59)

<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnPlaying_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCOptions_OnPlaying"></a>

### OnPlaying


```csharp
public Action<bool> OnPlaying { get; }
```


Receives whether the model's audio is playing.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L53)
