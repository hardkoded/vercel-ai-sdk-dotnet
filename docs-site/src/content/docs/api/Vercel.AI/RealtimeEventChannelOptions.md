---
title: "RealtimeEventChannelOptions"
description: "The options of a RealtimeEventChannel. Maps to the constructor options of RealtimeEventChannel."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeEventChannelOptions"
  hidden: true
---

<a id="Vercel_AI_RealtimeEventChannelOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeEventChannelOptions
```


The options of a [RealtimeEventChannel](/api/Vercel.AI/RealtimeEventChannel/). Maps to the constructor options of `RealtimeEventChannel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L13)

## Constructors

<a id="Vercel_AI_RealtimeEventChannelOptions__ctor_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions__ctor_Vercel_AI_Provider_IClientRealtimeModel_System_Action_System_Text_Json_Nodes_JsonNode__System_Func_Vercel_AI_Provider_RealtimeModelV4ServerEvent_System_Threading_Tasks_Task__System_Action_System_Exception__"></a>

### `RealtimeEventChannelOptions(IClientRealtimeModel, Action<JsonNode?>, Func<RealtimeModelV4ServerEvent, Task>, Action<Exception>)`


```csharp
public RealtimeEventChannelOptions(IClientRealtimeModel model, Action<JsonNode?> send, Func<RealtimeModelV4ServerEvent, Task> onEvent, Action<Exception> onError)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/) |  |
| `send` | [Action&lt;JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `onEvent` | [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `onError` | [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L16)

## Properties

<a id="Vercel_AI_RealtimeEventChannelOptions_MaxPending_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_MaxPending"></a>

### MaxPending


```csharp
public int? MaxPending { get; init; }
```


The queue bound. Defaults to 512.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L45)

<a id="Vercel_AI_RealtimeEventChannelOptions_MaxPendingBytes_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_MaxPendingBytes"></a>

### MaxPendingBytes


```csharp
public int? MaxPendingBytes { get; init; }
```


The bound on the bytes of pending incoming messages. Defaults to 8 MiB.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L48)

<a id="Vercel_AI_RealtimeEventChannelOptions_Model_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_Model"></a>

### Model


```csharp
public IClientRealtimeModel Model { get; }
```


The model whose codec the channel uses.

**Value:** [IClientRealtimeModel](/api/Vercel.AI.Provider/IClientRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L30)

<a id="Vercel_AI_RealtimeEventChannelOptions_OnError_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_OnError"></a>

### OnError


```csharp
public Action<Exception> OnError { get; }
```


Receives recoverable errors.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L39)

<a id="Vercel_AI_RealtimeEventChannelOptions_OnEvent_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_OnEvent"></a>

### OnEvent


```csharp
public Func<RealtimeModelV4ServerEvent, Task> OnEvent { get; }
```


Receives each normalized server event.

**Value:** [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L36)

<a id="Vercel_AI_RealtimeEventChannelOptions_OnFatalError_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_OnFatalError"></a>

### OnFatalError


```csharp
public Action<Exception>? OnFatalError { get; init; }
```


Receives errors after which the input protocol cannot continue.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L42)

<a id="Vercel_AI_RealtimeEventChannelOptions_Send_"></a>
<a id="Vercel_AI_RealtimeEventChannelOptions_Send"></a>

### Send


```csharp
public Action<JsonNode?> Send { get; }
```


Writes a serialized message to the connection.

**Value:** [Action&lt;JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventChannel.cs#L33)
