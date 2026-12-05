---
title: "BrowserRealtimeLivePrepareOptions"
description: "Arguments of Prepare(BrowserRealtimeLivePrepareOptions). Maps to the options of prepare."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeLivePrepareOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeLivePrepareOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class BrowserRealtimeLivePrepareOptions
```


Arguments of [Prepare(BrowserRealtimeLivePrepareOptions)](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/#Vercel_AI_BrowserRealtimeLiveWebSocket_Prepare_Vercel_AI_BrowserRealtimeLivePrepareOptions_). Maps to the options of `prepare`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [BrowserRealtimeLiveConnectOptions](/api/Vercel.AI/BrowserRealtimeLiveConnectOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L84)

## Properties

<a id="Vercel_AI_BrowserRealtimeLivePrepareOptions_Capture_"></a>
<a id="Vercel_AI_BrowserRealtimeLivePrepareOptions_Capture"></a>

### Capture


```csharp
public bool? Capture { get; init; }
```


Whether to capture the microphone. Defaults to true. Maps to `capture`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L90)

<a id="Vercel_AI_BrowserRealtimeLivePrepareOptions_Stream_"></a>
<a id="Vercel_AI_BrowserRealtimeLivePrepareOptions_Stream"></a>

### Stream


```csharp
public IRealtimeMediaStream? Stream { get; init; }
```


Caller-owned media. Its tracks are never stopped. Maps to `stream`.

**Value:** [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L87)
