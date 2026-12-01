---
title: "RealtimeSessionOptions"
description: "Maps to RealtimeSessionOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeSessionOptions"
  hidden: true
---

<a id="Vercel_AI_RealtimeSessionOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeSessionOptions
```


Maps to `RealtimeSessionOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L83)

## Constructors

<a id="Vercel_AI_RealtimeSessionOptions__ctor_"></a>
<a id="Vercel_AI_RealtimeSessionOptions__ctor_Vercel_AI_Provider_IClientRealtimeModel_Vercel_AI_RealtimeSessionApi_"></a>

### RealtimeSessionOptions(IClientRealtimeModel, RealtimeSessionApi)


```csharp
public RealtimeSessionOptions(IClientRealtimeModel model, RealtimeSessionApi api)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) |  |
| `api` | [RealtimeSessionApi](/api/Vercel.AI/RealtimeSessionApi/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L86)

## Properties

<a id="Vercel_AI_RealtimeSessionOptions_Api_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_Api"></a>

### Api


```csharp
public RealtimeSessionApi Api { get; }
```


The application endpoints. Maps to `api`.

**Value:** [RealtimeSessionApi](/api/Vercel.AI/RealtimeSessionApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L96)

<a id="Vercel_AI_RealtimeSessionOptions_AudioFactory_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_AudioFactory"></a>

### AudioFactory


```csharp
public BrowserRealtimeAudioFactory? AudioFactory { get; init; }
```


Creates the audio. Without it the session does no local audio. .NET-only: .NET has no browser audio.

**Value:** [BrowserRealtimeAudioFactory](/api/Vercel.AI/BrowserRealtimeAudioFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L132)

<a id="Vercel_AI_RealtimeSessionOptions_CloseTimeoutMs_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_CloseTimeoutMs"></a>

### CloseTimeoutMs


```csharp
public int? CloseTimeoutMs { get; init; }
```


Maximum wait for final usage after close(). Default: 15s. Maps to `closeTimeoutMs`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L111)

<a id="Vercel_AI_RealtimeSessionOptions_HttpClient_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_HttpClient"></a>

### HttpClient


```csharp
public HttpClient? HttpClient { get; init; }
```


The client used to fetch the setup. .NET-only: dependency injection.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L135)

<a id="Vercel_AI_RealtimeSessionOptions_MaxEvents_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_MaxEvents"></a>

### MaxEvents


```csharp
public int? MaxEvents { get; init; }
```


The bound on retained events. Maps to `maxEvents`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L105)

<a id="Vercel_AI_RealtimeSessionOptions_MaxPlaybackBufferSeconds_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_MaxPlaybackBufferSeconds"></a>

### MaxPlaybackBufferSeconds


```csharp
public double? MaxPlaybackBufferSeconds { get; init; }
```


Continuous PCM only: playback budget in seconds. Default: 2. Maps to `maxPlaybackBufferSeconds`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L117)

<a id="Vercel_AI_RealtimeSessionOptions_Model_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_Model"></a>

### Model


```csharp
public IClientRealtimeModel Model { get; }
```


The model. Maps to `model`.

**Value:** [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L93)

<a id="Vercel_AI_RealtimeSessionOptions_OnError_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; init; }
```


Receives errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L126)

<a id="Vercel_AI_RealtimeSessionOptions_OnEvent_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_OnEvent"></a>

### OnEvent


```csharp
public Action<RealtimeModelV4ServerEvent>? OnEvent { get; init; }
```


Receives each server event. Maps to `onEvent`.

**Value:** [Action&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L123)

<a id="Vercel_AI_RealtimeSessionOptions_OnToolCall_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_OnToolCall"></a>

### OnToolCall


```csharp
public Func<RealtimeToolCallArgs, Task<JsonElement?>>? OnToolCall { get; init; }
```


Handles tool calls; null means the result is submitted later. Maps to `onToolCall`.

**Value:** [Func&lt;RealtimeToolCallArgs, Task&lt;JsonElement?&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L120)

<a id="Vercel_AI_RealtimeSessionOptions_RtcDisconnectTimeoutMs_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_RtcDisconnectTimeoutMs"></a>

### RtcDisconnectTimeoutMs


```csharp
public int? RtcDisconnectTimeoutMs { get; init; }
```


WebRTC peer disconnect recovery grace period. Default: 5s. Maps to `rtcDisconnectTimeoutMs`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L114)

<a id="Vercel_AI_RealtimeSessionOptions_SampleRate_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; init; }
```


The audio sample rate. Maps to `sampleRate`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L102)

<a id="Vercel_AI_RealtimeSessionOptions_SessionConfig_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_SessionConfig"></a>

### SessionConfig


```csharp
public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
```


The session configuration. Maps to `sessionConfig`.

**Value:** [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L99)

<a id="Vercel_AI_RealtimeSessionOptions_StartupTimeoutMs_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_StartupTimeoutMs"></a>

### StartupTimeoutMs


```csharp
public int? StartupTimeoutMs { get; init; }
```


Maximum time to establish transport and receive readiness. Default: 30s. Maps to `startupTimeoutMs`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L108)

<a id="Vercel_AI_RealtimeSessionOptions_TransportFactory_"></a>
<a id="Vercel_AI_RealtimeSessionOptions_TransportFactory"></a>

### TransportFactory


```csharp
public BrowserRealtimeTransportFactory? TransportFactory { get; init; }
```


Creates the WebSocket transport. Defaults to [BrowserRealtimeTransport](/api/Vercel.AI/BrowserRealtimeTransport/). .NET-only seam for testing.

**Value:** [BrowserRealtimeTransportFactory](/api/Vercel.AI/BrowserRealtimeTransportFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L129)
