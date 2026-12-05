---
title: "BrowserRealtimeLiveWebSocketOptions"
description: "Options of a BrowserRealtimeLiveWebSocket. Maps to the constructor options."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeLiveWebSocketOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeLiveWebSocketOptions
```


Options of a [BrowserRealtimeLiveWebSocket](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/). Maps to the constructor options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L11)

## Constructors

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions__ctor_Vercel_AI_Provider_IClientRealtimeModel_System_Func_Vercel_AI_Provider_RealtimeModelV4ServerEvent_System_Threading_Tasks_Task__System_Action_System_Exception__System_Action_System_Exception_System_Threading_Tasks_Task__System_Action_System_Exception__System_Action_System_Boolean__System_Action_System_Boolean__"></a>

### `BrowserRealtimeLiveWebSocketOptions(IClientRealtimeModel, Func<RealtimeModelV4ServerEvent, Task>, Action<Exception>, Action<Exception, Task?>, Action<Exception?>, Action<bool>, Action<bool>)`


```csharp
public BrowserRealtimeLiveWebSocketOptions(IClientRealtimeModel model, Func<RealtimeModelV4ServerEvent, Task> onEvent, Action<Exception> onError, Action<Exception, Task?> onFatalError, Action<Exception?> onClose, Action<bool> onCapturing, Action<bool> onPlaying)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) |  |
| `onEvent` | [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `onError` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onFatalError` | [Action&lt;Exception, Task&gt;](https://learn.microsoft.com/dotnet/api/system.action-2) |  |
| `onClose` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onCapturing` | [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onPlaying` | [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L14)

## Properties

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_AudioEnvironment_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_AudioEnvironment"></a>

### AudioEnvironment


```csharp
public RealtimeAudioEnvironment? AudioEnvironment { get; init; }
```


The audio APIs. Needed unless [AudioFactory](#Vercel_AI_BrowserRealtimeLiveWebSocketOptions_AudioFactory) is set. .NET-only.

**Value:** [RealtimeAudioEnvironment](/api/Vercel.AI/RealtimeAudioEnvironment/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L67)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_AudioFactory_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_AudioFactory"></a>

### AudioFactory


```csharp
public BrowserRealtimeAudioFactory? AudioFactory { get; init; }
```


Creates the audio. Defaults to [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/). .NET-only seam. The audio must stay usable
after `Dispose`: [Prepare(BrowserRealtimeLivePrepareOptions)](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/#Vercel_AI_BrowserRealtimeLiveWebSocket_Prepare_Vercel_AI_BrowserRealtimeLivePrepareOptions_) disposes it before every connection, as
upstream's `prepare` does.

**Value:** [BrowserRealtimeAudioFactory](/api/Vercel.AI/BrowserRealtimeAudioFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L74)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_CreateWebSocket_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_CreateWebSocket"></a>

### CreateWebSocket


```csharp
public Func<string, IReadOnlyList<string>?, IRealtimeWebSocket>? CreateWebSocket { get; init; }
```


Opens the socket. Defaults to a [ClientWebSocket](https://learn.microsoft.com/dotnet/api/system.net.websockets.clientwebsocket). .NET-only seam.

**Value:** [Func&lt;string, IReadOnlyList&lt;string&gt;, IRealtimeWebSocket&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L80)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_MaxPlaybackBufferSeconds_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_MaxPlaybackBufferSeconds"></a>

### MaxPlaybackBufferSeconds


```csharp
public double? MaxPlaybackBufferSeconds { get; init; }
```


The playback buffer budget in seconds. Defaults to 2. Maps to `maxPlaybackBufferSeconds`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L43)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_Model_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_Model"></a>

### Model


```csharp
public IClientRealtimeModel Model { get; }
```


The model. Maps to `model`.

**Value:** [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L34)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnCapturing_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnCapturing"></a>

### OnCapturing


```csharp
public Action<bool> OnCapturing { get; }
```


Receives capture state changes. Maps to `onCapturing`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L61)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnClose_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnClose"></a>

### OnClose


```csharp
public Action<Exception?> OnClose { get; }
```


Called when the connection closed. Maps to `onClose`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L58)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnClosing_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnClosing"></a>

### OnClosing


```csharp
public Action? OnClosing { get; init; }
```


Called when the connection starts closing. Maps to `onClosing`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L55)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnError_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnError"></a>

### OnError


```csharp
public Action<Exception> OnError { get; }
```


Receives recoverable errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L49)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnEvent_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnEvent"></a>

### OnEvent


```csharp
public Func<RealtimeModelV4ServerEvent, Task> OnEvent { get; }
```


Receives each server event. Maps to `onEvent`.

**Value:** [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L46)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnFatalError_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnFatalError"></a>

### OnFatalError


```csharp
public Action<Exception, Task?> OnFatalError { get; }
```


Receives fatal errors with the drain of accepted events. Maps to `onFatalError`.

**Value:** [Action&lt;Exception, Task&gt;](https://learn.microsoft.com/dotnet/api/system.action-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L52)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnPlaying_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_OnPlaying"></a>

### OnPlaying


```csharp
public Action<bool> OnPlaying { get; }
```


Receives playback state changes. Maps to `onPlaying`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L64)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_SampleRate_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; init; }
```


The PCM rate when the configuration sets none. Defaults to 24000. Maps to `sampleRate`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L40)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_SessionConfig_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_SessionConfig"></a>

### SessionConfig


```csharp
public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
```


Session configuration. Never mutated. Maps to `sessionConfig`.

**Value:** [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L37)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_TransportFactory_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocketOptions_TransportFactory"></a>

### TransportFactory


```csharp
public BrowserRealtimeTransportFactory? TransportFactory { get; init; }
```


Creates the transport. Defaults to [BrowserRealtimeTransport](/api/Vercel.AI/BrowserRealtimeTransport/). .NET-only seam.

**Value:** [BrowserRealtimeTransportFactory](/api/Vercel.AI/BrowserRealtimeTransportFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L77)
