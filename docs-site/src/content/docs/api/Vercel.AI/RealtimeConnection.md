---
title: "RealtimeConnection"
description: "A server-owned realtime connection opened by ConnectAsync(ConnectRealtimeOptions). Maps to RealtimeConnection."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeConnection"
  hidden: true
---

<a id="Vercel_AI_RealtimeConnection"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeConnection : IAsyncDisposable
```


A server-owned realtime connection opened by [ConnectAsync(ConnectRealtimeOptions)](/api/Vercel.AI/ConnectRealtime/#Vercel_AI_ConnectRealtime_ConnectAsync_Vercel_AI_ConnectRealtimeOptions_). Maps to `RealtimeConnection`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L59)

## Properties

<a id="Vercel_AI_RealtimeConnection_Events_"></a>
<a id="Vercel_AI_RealtimeConnection_Events"></a>

### Events


```csharp
public IAsyncEnumerable<RealtimeModelV4ServerEvent> Events { get; }
```


Normalized server events in arrival order. Iterate once. Iteration ends when the socket closes and throws when
it closes abnormally or a frame cannot be parsed. Stopping the iteration early closes the connection.

**Value:** [IAsyncEnumerable&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L82)

## Methods

<a id="Vercel_AI_RealtimeConnection_CloseAsync_"></a>
<a id="Vercel_AI_RealtimeConnection_CloseAsync_Vercel_AI_RealtimeConnectionCloseOptions_"></a>

### CloseAsync(RealtimeConnectionCloseOptions?)


```csharp
public Task CloseAsync(RealtimeConnectionCloseOptions? options = null)
```


Ends the session. Models that finalize with `session-close` receive it first. Waits up to
[TimeoutMs](/api/Vercel.AI/RealtimeConnectionCloseOptions/#Vercel_AI_RealtimeConnectionCloseOptions_TimeoutMs), including queued sends. The first close call sets the
deadline. On failure or timeout, requests socket closure and reports the error through [Events](#Vercel_AI_RealtimeConnection_Events).
Maps to `close`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [RealtimeConnectionCloseOptions](/api/Vercel.AI/RealtimeConnectionCloseOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L106)

<a id="Vercel_AI_RealtimeConnection_DisposeAsync_"></a>
<a id="Vercel_AI_RealtimeConnection_DisposeAsync"></a>

### DisposeAsync()


```csharp
public ValueTask DisposeAsync()
```


Closes the connection. A .NET-only disposal hook that calls [CloseAsync(RealtimeConnectionCloseOptions)](#Vercel_AI_RealtimeConnection_CloseAsync_Vercel_AI_RealtimeConnectionCloseOptions_).

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L109)

<a id="Vercel_AI_RealtimeConnection_SendAsync_"></a>
<a id="Vercel_AI_RealtimeConnection_SendAsync_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### SendAsync(RealtimeModelV4ClientEvent)


```csharp
public Task SendAsync(RealtimeModelV4ClientEvent clientEvent)
```


Serializes a normalized client event with the model and sends it. Events are sent in call order. Events the
model serializes to `null` are skipped. Maps to `send`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L88)
