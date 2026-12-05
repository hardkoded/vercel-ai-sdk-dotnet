---
title: "BrowserRealtimeWebRTCConnectOptions"
description: "The options of ConnectAsync(BrowserRealtimeWebRTCConnectOptions). Maps to the parameter of connect."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeWebRTCConnectOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeWebRTCConnectOptions
```


The options of [ConnectAsync(BrowserRealtimeWebRTCConnectOptions)](/api/Vercel.AI/BrowserRealtimeWebRTC/#Vercel_AI_BrowserRealtimeWebRTC_ConnectAsync_Vercel_AI_BrowserRealtimeWebRTCConnectOptions_). Maps to the parameter of `connect`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L85)

## Constructors

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions__ctor_System_String_System_Int32_"></a>

### BrowserRealtimeWebRTCConnectOptions(string, int)


```csharp
public BrowserRealtimeWebRTCConnectOptions(string api, int timeoutMs)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `api` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `timeoutMs` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L88)

## Properties

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Api_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Api"></a>

### Api


```csharp
public string Api { get; }
```


The endpoint that exchanges the SDP offer for an answer.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L104)

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Capture_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Capture"></a>

### Capture


```csharp
public bool Capture { get; init; }
```


Whether to publish a microphone. Defaults to true.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L116)

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_SessionConfig_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_SessionConfig"></a>

### SessionConfig


```csharp
public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
```


The session configuration sent with the offer.

**Value:** [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L110)

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Stream_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_Stream"></a>

### Stream


```csharp
public IRealtimeMediaStream? Stream { get; init; }
```


Caller-owned tracks are detached, never stopped, on disconnect.

**Value:** [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L113)

<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_TimeoutMs_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTCConnectOptions_TimeoutMs"></a>

### TimeoutMs


```csharp
public int TimeoutMs { get; }
```


The startup bound in milliseconds.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L107)
