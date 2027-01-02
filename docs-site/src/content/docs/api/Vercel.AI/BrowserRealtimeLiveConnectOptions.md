---
title: "BrowserRealtimeLiveConnectOptions"
description: "Arguments of Connect(BrowserRealtimeLiveConnectOptions). Maps to the options of connect."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeLiveConnectOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeLiveConnectOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeLiveConnectOptions : BrowserRealtimeLivePrepareOptions
```


Arguments of [Connect(BrowserRealtimeLiveConnectOptions)](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/#Vercel_AI_BrowserRealtimeLiveWebSocket_Connect_Vercel_AI_BrowserRealtimeLiveConnectOptions_). Maps to the options of `connect`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BrowserRealtimeLivePrepareOptions](/api/Vercel.AI/BrowserRealtimeLivePrepareOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L97)

## Properties

<a id="Vercel_AI_BrowserRealtimeLiveConnectOptions_Protocols_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveConnectOptions_Protocols"></a>

### Protocols


```csharp
public IReadOnlyList<string>? Protocols { get; init; }
```


The subprotocols of the relay. Maps to `protocols`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L103)

<a id="Vercel_AI_BrowserRealtimeLiveConnectOptions_Url_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveConnectOptions_Url"></a>

### Url


```csharp
public string Url { get; init; }
```


The relay URL. Maps to `url`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L100)
