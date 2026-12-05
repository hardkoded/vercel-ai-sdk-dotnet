---
title: "BrowserRealtimeConnectOptions"
description: "Arguments of Connect(BrowserRealtimeConnectOptions). Maps to the options of connect."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeConnectOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeConnectOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeConnectOptions
```


Arguments of [Connect(BrowserRealtimeConnectOptions)](/api/Vercel.AI/IBrowserRealtimeTransport/#Vercel_AI_IBrowserRealtimeTransport_Connect_Vercel_AI_BrowserRealtimeConnectOptions_). Maps to the options of `connect`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L60)

## Properties

<a id="Vercel_AI_BrowserRealtimeConnectOptions_Mode_"></a>
<a id="Vercel_AI_BrowserRealtimeConnectOptions_Mode"></a>

### Mode


```csharp
public string? Mode { get; init; }
```


`client-secret` or `relay`. A caller without a token must select `relay` explicitly. Maps to `mode`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L65)

<a id="Vercel_AI_BrowserRealtimeConnectOptions_OnOpen_"></a>
<a id="Vercel_AI_BrowserRealtimeConnectOptions_OnOpen"></a>

### OnOpen


```csharp
public Func<Task?>? OnOpen { get; init; }
```


Called once the socket opened. Maps to `onOpen`.

**Value:** [Func&lt;Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L77)

<a id="Vercel_AI_BrowserRealtimeConnectOptions_Protocols_"></a>
<a id="Vercel_AI_BrowserRealtimeConnectOptions_Protocols"></a>

### Protocols


```csharp
public IReadOnlyList<string>? Protocols { get; init; }
```


Subprotocols, for `relay` mode. Maps to `protocols`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L74)

<a id="Vercel_AI_BrowserRealtimeConnectOptions_Token_"></a>
<a id="Vercel_AI_BrowserRealtimeConnectOptions_Token"></a>

### Token


```csharp
public string? Token { get; init; }
```


The client secret, for `client-secret` mode. Maps to `token`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L68)

<a id="Vercel_AI_BrowserRealtimeConnectOptions_Url_"></a>
<a id="Vercel_AI_BrowserRealtimeConnectOptions_Url"></a>

### Url


```csharp
public string Url { get; init; }
```


The WebSocket URL. Maps to `url`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L71)
