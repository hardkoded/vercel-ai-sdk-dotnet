---
title: "RealtimeEventChannel"
description: "One codec queue per connection; retired connections cannot deliver late work. Maps to RealtimeEventChannel."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeEventChannel"
  hidden: true
---

<a id="Vercel_AI_RealtimeEventChannel"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeEventChannel
```


One codec queue per connection; retired connections cannot deliver late work. Maps to `RealtimeEventChannel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L72)

## Constructors

<a id="Vercel_AI_RealtimeEventChannel__ctor_"></a>
<a id="Vercel_AI_RealtimeEventChannel__ctor_Vercel_AI_RealtimeEventChannelOptions_"></a>

### RealtimeEventChannel(RealtimeEventChannelOptions)


```csharp
public RealtimeEventChannel(RealtimeEventChannelOptions options)
```


Creates a channel over one connection.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [RealtimeEventChannelOptions](/api/Vercel.AI/RealtimeEventChannelOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L86)

## Properties

<a id="Vercel_AI_RealtimeEventChannel_HasPendingIncoming_"></a>
<a id="Vercel_AI_RealtimeEventChannel_HasPendingIncoming"></a>

### HasPendingIncoming


```csharp
public bool HasPendingIncoming { get; }
```


Whether incoming messages are still waiting. Maps to `hasPendingIncoming`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L109)

## Methods

<a id="Vercel_AI_RealtimeEventChannel_Dispose_"></a>
<a id="Vercel_AI_RealtimeEventChannel_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Retires the channel. Maps to `dispose`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L121)

<a id="Vercel_AI_RealtimeEventChannel_FinishAsync_"></a>
<a id="Vercel_AI_RealtimeEventChannel_FinishAsync"></a>

### FinishAsync()


```csharp
public Task FinishAsync()
```


Stops accepting messages, but delivers already received terminal events. Maps to `finish`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L127)

<a id="Vercel_AI_RealtimeEventChannel_Receive_"></a>
<a id="Vercel_AI_RealtimeEventChannel_Receive_System_Byte___"></a>

### Receive(byte[])


```csharp
public void Receive(byte[] data)
```


Queues a binary message from the connection. Maps to `receive`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L199)

<a id="Vercel_AI_RealtimeEventChannel_Receive_System_String_"></a>

### Receive(string)


```csharp
public void Receive(string data)
```


Queues a text message from the connection. Maps to `receive`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L193)

<a id="Vercel_AI_RealtimeEventChannel_Receive_Vercel_AI_RealtimeBlob_"></a>

### Receive(RealtimeBlob)


```csharp
public void Receive(RealtimeBlob data)
```


Queues a blob message from the connection. Maps to `receive`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `data` | [RealtimeBlob](/api/Vercel.AI/RealtimeBlob/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L205)

<a id="Vercel_AI_RealtimeEventChannel_Send_"></a>
<a id="Vercel_AI_RealtimeEventChannel_Send_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Func_System_Boolean__"></a>

### `Send(RealtimeModelV4ClientEvent, Func<bool>?)`


```csharp
public Task Send(RealtimeModelV4ClientEvent clientEvent, Func<bool>? shouldSend = null)
```


Serializes and sends a client event in order. Maps to `send`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `shouldSend` | [Func&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L169)

<a id="Vercel_AI_RealtimeEventChannel_StopWriting_"></a>
<a id="Vercel_AI_RealtimeEventChannel_StopWriting"></a>

### StopWriting()


```csharp
public void StopWriting()
```


Stops accepting outgoing and incoming messages. Maps to `stopWriting`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L163)

<a id="Vercel_AI_RealtimeEventChannel_WhenIncomingProcessedAsync_"></a>
<a id="Vercel_AI_RealtimeEventChannel_WhenIncomingProcessedAsync"></a>

### WhenIncomingProcessedAsync()


```csharp
public Task WhenIncomingProcessedAsync()
```


Waits until every message received so far has been processed. A .NET-only concern: the incoming queue runs on the thread pool,
while upstream's promise chain settles within the microtasks that follow the open event.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L144)
