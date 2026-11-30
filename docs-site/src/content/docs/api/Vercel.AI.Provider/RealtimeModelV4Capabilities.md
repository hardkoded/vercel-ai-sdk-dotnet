---
title: "RealtimeModelV4Capabilities"
description: "Conversation semantics and supported transports. Maps to RealtimeModelV4.capabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeModelV4Capabilities"
  hidden: true
---

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class RealtimeModelV4Capabilities
```


Conversation semantics and supported transports. Maps to `RealtimeModelV4.capabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L8)

## Properties

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Connections_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Connections"></a>

### Connections


```csharp
public IReadOnlyList<string>? Connections { get; init; }
```


Supported connections: `client-secret-websocket`, `server-websocket`, `webrtc`, `provider`.
Omission preserves the legacy client-secret WebSocket connection.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L20)

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Conversation_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Conversation"></a>

### Conversation


```csharp
public string Conversation { get; init; }
```


`continuous` or `turn-based`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L11)

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Finalization_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Finalization"></a>

### Finalization


```csharp
public string? Finalization { get; init; }
```


`session-close` or `transport-close`. Omission preserves transport-close finalization.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L26)

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Startup_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Startup"></a>

### Startup


```csharp
public string? Startup { get; init; }
```


`session-start` or `session-update`. Omission preserves session-update startup.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L23)

<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Transports_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4Capabilities_Transports"></a>

### Transports


```csharp
public IReadOnlyList<string> Transports { get; init; }
```


Supported transports: `websocket` and/or `webrtc`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L14)
