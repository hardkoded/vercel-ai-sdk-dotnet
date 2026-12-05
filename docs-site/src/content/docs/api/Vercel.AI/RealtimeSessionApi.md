---
title: "RealtimeSessionApi"
description: "Application endpoints for token, SDP, provider-managed, or relay connections. Maps to RealtimeSessionOptions.api."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeSessionApi"
  hidden: true
---

<a id="Vercel_AI_RealtimeSessionApi"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeSessionApi
```


Application endpoints for token, SDP, provider-managed, or relay connections. Maps to `RealtimeSessionOptions.api`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L17)

## Properties

<a id="Vercel_AI_RealtimeSessionApi_Protocols_"></a>
<a id="Vercel_AI_RealtimeSessionApi_Protocols"></a>

### Protocols


```csharp
public IReadOnlyList<string>? Protocols { get; init; }
```


Relay subprotocols. Maps to `protocols`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L32)

<a id="Vercel_AI_RealtimeSessionApi_Provider_"></a>
<a id="Vercel_AI_RealtimeSessionApi_Provider"></a>

### Provider


```csharp
public string? Provider { get; init; }
```


Provider-managed endpoint. Maps to `provider`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L26)

<a id="Vercel_AI_RealtimeSessionApi_Session_"></a>
<a id="Vercel_AI_RealtimeSessionApi_Session"></a>

### Session


```csharp
public string? Session { get; init; }
```


SDP endpoint (WebRTC). Maps to `session`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L23)

<a id="Vercel_AI_RealtimeSessionApi_Token_"></a>
<a id="Vercel_AI_RealtimeSessionApi_Token"></a>

### Token


```csharp
public string? Token { get; init; }
```


Token endpoint (client-secret WebSocket). Maps to `token`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L20)

<a id="Vercel_AI_RealtimeSessionApi_Websocket_"></a>
<a id="Vercel_AI_RealtimeSessionApi_Websocket"></a>

### Websocket


```csharp
public string? Websocket { get; init; }
```


Relay WebSocket URL. Maps to `websocket`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L29)
