---
title: "RealtimeState"
description: "The state a RealtimeEventReducer folds events into. Maps to RealtimeState."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeState"
  hidden: true
---

<a id="Vercel_AI_RealtimeState"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed record RealtimeState : IEquatable<RealtimeState>
```


The state a [RealtimeEventReducer](/api/Vercel.AI/RealtimeEventReducer/) folds events into. Maps to `RealtimeState`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;RealtimeState&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L32)

## Properties

<a id="Vercel_AI_RealtimeState_Events_"></a>
<a id="Vercel_AI_RealtimeState_Events"></a>

### Events


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> Events { get; init; }
```


The most recent server events.

**Value:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L41)

<a id="Vercel_AI_RealtimeState_IsCapturing_"></a>
<a id="Vercel_AI_RealtimeState_IsCapturing"></a>

### IsCapturing


```csharp
public bool IsCapturing { get; init; }
```


Whether the microphone is capturing.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L44)

<a id="Vercel_AI_RealtimeState_IsPlaying_"></a>
<a id="Vercel_AI_RealtimeState_IsPlaying"></a>

### IsPlaying


```csharp
public bool IsPlaying { get; init; }
```


Whether audio is playing.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L47)

<a id="Vercel_AI_RealtimeState_Messages_"></a>
<a id="Vercel_AI_RealtimeState_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The conversation as UI messages.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L38)

<a id="Vercel_AI_RealtimeState_Session_"></a>
<a id="Vercel_AI_RealtimeState_Session"></a>

### Session


```csharp
public RealtimeSessionState? Session { get; init; }
```


The session-level state.

**Value:** [RealtimeSessionState](/api/Vercel.AI/RealtimeSessionState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L50)

<a id="Vercel_AI_RealtimeState_Status_"></a>
<a id="Vercel_AI_RealtimeState_Status"></a>

### Status


```csharp
public RealtimeStatus Status { get; init; }
```


The connection status.

**Value:** [RealtimeStatus](/api/Vercel.AI/RealtimeStatus/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L35)
