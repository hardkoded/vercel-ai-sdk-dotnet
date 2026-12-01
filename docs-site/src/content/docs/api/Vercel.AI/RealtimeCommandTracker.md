---
title: "RealtimeCommandTracker"
description: "Attempt-local ACK correlation; unresolved commands are never evicted. Maps to RealtimeCommandTracker."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeCommandTracker"
  hidden: true
---

<a id="Vercel_AI_RealtimeCommandTracker"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeCommandTracker
```


Attempt-local ACK correlation; unresolved commands are never evicted. Maps to `RealtimeCommandTracker`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L24)

## Constructors

<a id="Vercel_AI_RealtimeCommandTracker__ctor_"></a>
<a id="Vercel_AI_RealtimeCommandTracker__ctor_System_Func_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Threading_Tasks_Task__"></a>

### `RealtimeCommandTracker(Func<RealtimeModelV4ClientEvent, Task>)`


```csharp
public RealtimeCommandTracker(Func<RealtimeModelV4ClientEvent, Task> sendCommand)
```


Creates a tracker that sends commands with &lt;code class="paramref"&gt;sendCommand&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `sendCommand` | [Func&lt;RealtimeModelV4ClientEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L33)

## Methods

<a id="Vercel_AI_RealtimeCommandTracker_Receive_"></a>
<a id="Vercel_AI_RealtimeCommandTracker_Receive_Vercel_AI_Provider_RealtimeModelV4ServerEvent_"></a>

### Receive(RealtimeModelV4ServerEvent)


```csharp
public RealtimeCommand? Receive(RealtimeModelV4ServerEvent serverEvent)
```


Completes the command a server event acknowledges or rejects. Maps to `receive`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serverEvent` | [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/) |  |

**Returns:** [RealtimeCommand](/api/Vercel.AI/RealtimeCommand/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L91)

<a id="Vercel_AI_RealtimeCommandTracker_Send_"></a>
<a id="Vercel_AI_RealtimeCommandTracker_Send_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### Send(RealtimeModelV4ClientEvent)


```csharp
public Task Send(RealtimeModelV4ClientEvent clientEvent)
```


Sends a command and tracks its identifier. Maps to `send`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L48)

<a id="Vercel_AI_RealtimeCommandTracker_ValidateId_"></a>
<a id="Vercel_AI_RealtimeCommandTracker_ValidateId_System_String_"></a>

### ValidateId(string)


```csharp
public void ValidateId(string id)
```


Throws when &lt;code class="paramref"&gt;id&lt;/code&gt; was used or too many commands are pending. Maps to `validateId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L39)
