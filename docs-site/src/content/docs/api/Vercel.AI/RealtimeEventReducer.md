---
title: "RealtimeEventReducer"
description: "Folds normalized server events into UI messages. Maps to RealtimeEventReducer."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeEventReducer"
  hidden: true
---

<a id="Vercel_AI_RealtimeEventReducer"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeEventReducer
```


Folds normalized server events into UI messages. Maps to `RealtimeEventReducer`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L143)

## Constructors

<a id="Vercel_AI_RealtimeEventReducer__ctor_"></a>
<a id="Vercel_AI_RealtimeEventReducer__ctor_System_Int32_"></a>

### RealtimeEventReducer(int)


```csharp
public RealtimeEventReducer(int maxEvents = 500)
```


Creates a reducer that keeps &lt;code class="paramref"&gt;maxEvents&lt;/code&gt; events.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxEvents` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L157)

## Methods

<a id="Vercel_AI_RealtimeEventReducer_AddToolOutput_"></a>
<a id="Vercel_AI_RealtimeEventReducer_AddToolOutput_Vercel_AI_RealtimeState_System_String_System_Text_Json_JsonElement_"></a>

### AddToolOutput(RealtimeState, string, JsonElement)


```csharp
public RealtimeToolOutputResult AddToolOutput(RealtimeState state, string callId, JsonElement result)
```


Marks a tool call as answered. Maps to `addToolOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `callId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `result` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [RealtimeToolOutputResult](/api/Vercel.AI/RealtimeToolOutputResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L197)

<a id="Vercel_AI_RealtimeEventReducer_AddUserTextMessage_"></a>
<a id="Vercel_AI_RealtimeEventReducer_AddUserTextMessage_Vercel_AI_RealtimeState_System_String_"></a>

### AddUserTextMessage(RealtimeState, string)


```csharp
public RealtimeState AddUserTextMessage(RealtimeState state, string text)
```


Adds a user text message. Maps to `addUserTextMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L187)

<a id="Vercel_AI_RealtimeEventReducer_CreateInitialRealtimeState_"></a>
<a id="Vercel_AI_RealtimeEventReducer_CreateInitialRealtimeState"></a>

### CreateInitialRealtimeState()


```csharp
public static RealtimeState CreateInitialRealtimeState()
```


Creates the initial state. Maps to `createInitialRealtimeState`.

**Returns:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L163)

<a id="Vercel_AI_RealtimeEventReducer_ReduceServerEventAsync_"></a>
<a id="Vercel_AI_RealtimeEventReducer_ReduceServerEventAsync_Vercel_AI_RealtimeState_Vercel_AI_Provider_RealtimeModelV4ServerEvent_"></a>

### ReduceServerEventAsync(RealtimeState, RealtimeModelV4ServerEvent)


```csharp
public Task<RealtimeReduction> ReduceServerEventAsync(RealtimeState state, RealtimeModelV4ServerEvent serverEvent)
```


Folds a server event into the state. Maps to `reduceServerEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `serverEvent` | [RealtimeModelV4ServerEvent](/api/Vercel.AI.Provider/RealtimeModelV4ServerEvent/) |  |

**Returns:** [Task&lt;RealtimeReduction&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L214)

<a id="Vercel_AI_RealtimeEventReducer_SetCapturing_"></a>
<a id="Vercel_AI_RealtimeEventReducer_SetCapturing_Vercel_AI_RealtimeState_System_Boolean_"></a>

### SetCapturing(RealtimeState, bool)


```csharp
public RealtimeState SetCapturing(RealtimeState state, bool isCapturing)
```


Sets whether the microphone captures. Maps to `setCapturing`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `isCapturing` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L173)

<a id="Vercel_AI_RealtimeEventReducer_SetPlaying_"></a>
<a id="Vercel_AI_RealtimeEventReducer_SetPlaying_Vercel_AI_RealtimeState_System_Boolean_"></a>

### SetPlaying(RealtimeState, bool)


```csharp
public RealtimeState SetPlaying(RealtimeState state, bool isPlaying)
```


Sets whether audio plays. Maps to `setPlaying`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `isPlaying` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L180)

<a id="Vercel_AI_RealtimeEventReducer_SetStatus_"></a>
<a id="Vercel_AI_RealtimeEventReducer_SetStatus_Vercel_AI_RealtimeState_Vercel_AI_RealtimeStatus_"></a>

### SetStatus(RealtimeState, RealtimeStatus)


```csharp
public RealtimeState SetStatus(RealtimeState state, RealtimeStatus status)
```


Sets the status. Maps to `setStatus`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `status` | [RealtimeStatus](/api/Vercel.AI/RealtimeStatus/) |  |

**Returns:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L166)
