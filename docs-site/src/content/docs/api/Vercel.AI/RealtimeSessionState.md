---
title: "RealtimeSessionState"
description: "Session-level state of a realtime conversation. Maps to RealtimeSessionState."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeSessionState"
  hidden: true
---

<a id="Vercel_AI_RealtimeSessionState"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed record RealtimeSessionState : IEquatable<RealtimeSessionState>
```


Session-level state of a realtime conversation. Maps to `RealtimeSessionState`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;RealtimeSessionState&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L23)

## Properties

<a id="Vercel_AI_RealtimeSessionState_DelegationMode_"></a>
<a id="Vercel_AI_RealtimeSessionState_DelegationMode"></a>

### DelegationMode


```csharp
public string? DelegationMode { get; init; }
```


The delegation mode: `client` or `provider`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L26)

<a id="Vercel_AI_RealtimeSessionState_Delegations_"></a>
<a id="Vercel_AI_RealtimeSessionState_Delegations"></a>

### Delegations


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> Delegations { get; init; }
```


The delegations the provider created.

**Value:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L35)

<a id="Vercel_AI_RealtimeSessionState_Finalization_"></a>
<a id="Vercel_AI_RealtimeSessionState_Finalization"></a>

### Finalization


```csharp
public RealtimeFinalization Finalization { get; init; }
```


Whether the end of the session is confirmed.

**Value:** [RealtimeFinalization](/api/Vercel.AI/RealtimeFinalization/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L41)

<a id="Vercel_AI_RealtimeSessionState_IsInputMuted_"></a>
<a id="Vercel_AI_RealtimeSessionState_IsInputMuted"></a>

### IsInputMuted


```csharp
public bool IsInputMuted { get; init; }
```


Whether the input is muted.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L47)

<a id="Vercel_AI_RealtimeSessionState_SessionId_"></a>
<a id="Vercel_AI_RealtimeSessionState_SessionId"></a>

### SessionId


```csharp
public string? SessionId { get; init; }
```


The session id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L29)

<a id="Vercel_AI_RealtimeSessionState_TerminationReason_"></a>
<a id="Vercel_AI_RealtimeSessionState_TerminationReason"></a>

### TerminationReason


```csharp
public string? TerminationReason { get; init; }
```


Why the session ended.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L44)

<a id="Vercel_AI_RealtimeSessionState_Transcripts_"></a>
<a id="Vercel_AI_RealtimeSessionState_Transcripts"></a>

### Transcripts


```csharp
public IReadOnlyList<RealtimeModelV4ServerEvent> Transcripts { get; init; }
```


The transcript fragments, oldest first.

**Value:** [IReadOnlyList&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L32)

<a id="Vercel_AI_RealtimeSessionState_Usage_"></a>
<a id="Vercel_AI_RealtimeSessionState_Usage"></a>

### Usage


```csharp
public RealtimeModelV4Usage? Usage { get; init; }
```


The last reported usage.

**Value:** [RealtimeModelV4Usage](/api/Vercel.AI.Provider/RealtimeModelV4Usage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L38)

## Methods

<a id="Vercel_AI_RealtimeSessionState_CreateSessionState_"></a>
<a id="Vercel_AI_RealtimeSessionState_CreateSessionState"></a>

### CreateSessionState()


```csharp
public static RealtimeSessionState CreateSessionState()
```


Creates the initial state. Maps to `createSessionState`.

**Returns:** [RealtimeSessionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L50)

<a id="Vercel_AI_RealtimeSessionState_ReduceSessionState_"></a>
<a id="Vercel_AI_RealtimeSessionState_ReduceSessionState_Vercel_AI_RealtimeSessionState_Vercel_AI_Provider_RealtimeModelV4ServerEvent_System_Int32_System_Nullable_System_Boolean__"></a>

### ReduceSessionState(RealtimeSessionState, RealtimeModelV4ServerEvent, int, bool?)


```csharp
public static RealtimeSessionState ReduceSessionState(RealtimeSessionState state, RealtimeModelV4ServerEvent serverEvent, int limit, bool? muted = null)
```


Applies a server event to a session state. Maps to `reduceSessionState`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeSessionState](./) |  |
| `serverEvent` | [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/) |  |
| `limit` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `muted` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [RealtimeSessionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSessionState.cs#L53)
