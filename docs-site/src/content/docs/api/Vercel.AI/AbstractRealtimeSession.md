---
title: "AbstractRealtimeSession"
description: "A realtime session over a model. Maps to AbstractRealtimeSession."
editUrl: false
prev: false
next: false
sidebar:
  label: "AbstractRealtimeSession"
  hidden: true
---

<a id="Vercel_AI_AbstractRealtimeSession"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public abstract class AbstractRealtimeSession : IDisposable
```


A realtime session over a model. Maps to `AbstractRealtimeSession`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L163)

## Constructors

<a id="Vercel_AI_AbstractRealtimeSession__ctor_"></a>
<a id="Vercel_AI_AbstractRealtimeSession__ctor_Vercel_AI_RealtimeSessionOptions_"></a>

### AbstractRealtimeSession(RealtimeSessionOptions)


```csharp
protected AbstractRealtimeSession(RealtimeSessionOptions options)
```


Creates a session.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [RealtimeSessionOptions](/api/Vercel.AI/RealtimeSessionOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L189)

## Properties

<a id="Vercel_AI_AbstractRealtimeSession_MaxEvents_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_MaxEvents"></a>

### MaxEvents


```csharp
protected int MaxEvents { get; set; }
```


The bound on retained events. Maps to `maxEvents`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L252)

<a id="Vercel_AI_AbstractRealtimeSession_OnError_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Receives errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L245)

<a id="Vercel_AI_AbstractRealtimeSession_OnEvent_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_OnEvent"></a>

### OnEvent


```csharp
public Action<RealtimeModelV4ServerEvent>? OnEvent { get; set; }
```


Receives each server event. Maps to `onEvent`.

**Value:** [Action&lt;RealtimeModelV4ServerEvent&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L239)

<a id="Vercel_AI_AbstractRealtimeSession_OnEventAsync_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_OnEventAsync"></a>

### OnEventAsync


```csharp
public Func<RealtimeModelV4ServerEvent, Task>? OnEventAsync { get; set; }
```


Receives each server event; see [OnEventAsync](/api/Vercel.AI/RealtimeSessionOptions/#Vercel_AI_RealtimeSessionOptions_OnEventAsync).

**Value:** [Func&lt;RealtimeModelV4ServerEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L242)

<a id="Vercel_AI_AbstractRealtimeSession_OnToolCall_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_OnToolCall"></a>

### OnToolCall


```csharp
public Func<RealtimeToolCallArgs, Task<JsonElement?>>? OnToolCall { get; set; }
```


Handles tool calls. Maps to `onToolCall`.

**Value:** [Func&lt;RealtimeToolCallArgs, Task&lt;JsonElement?&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L236)

<a id="Vercel_AI_AbstractRealtimeSession_State_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_State"></a>

### State


```csharp
protected RealtimeState State { get; }
```


The current state. Maps to `state`.

**Value:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L248)

## Methods

<a id="Vercel_AI_AbstractRealtimeSession_AddToolOutput_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_AddToolOutput_System_String_System_Text_Json_JsonElement_"></a>

### AddToolOutput(string, JsonElement)


```csharp
public void AddToolOutput(string callId, JsonElement result)
```


Submits the result of a tool call. Maps to `addToolOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `callId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `result` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1088)

<a id="Vercel_AI_AbstractRealtimeSession_CancelResponse_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_CancelResponse"></a>

### CancelResponse()


```csharp
public void CancelResponse()
```


Cancels the current response. Maps to `cancelResponse`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1084)

<a id="Vercel_AI_AbstractRealtimeSession_ClearAudioBuffer_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_ClearAudioBuffer"></a>

### ClearAudioBuffer()


```csharp
public void ClearAudioBuffer()
```


Clears the input audio buffer. Maps to `clearAudioBuffer`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1066)

<a id="Vercel_AI_AbstractRealtimeSession_Close_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_Close_System_String_"></a>

### Close(string?)


```csharp
public Task Close(string? eventId = null)
```


Waits for provider cleanup or supported session-close finalization. Maps to `close`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `eventId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L854)

<a id="Vercel_AI_AbstractRealtimeSession_CommitAudio_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_CommitAudio"></a>

### CommitAudio()


```csharp
public void CommitAudio()
```


Commits the input audio buffer. Maps to `commitAudio`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1062)

<a id="Vercel_AI_AbstractRealtimeSession_Connect_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_Connect_Vercel_AI_RealtimeConnectOptions_"></a>

### Connect(RealtimeConnectOptions?)


```csharp
public Task Connect(RealtimeConnectOptions? connectOptions = null)
```


Opens the connection. Maps to `connect`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `connectOptions` | [RealtimeConnectOptions](/api/Vercel.AI/RealtimeConnectOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L255)

<a id="Vercel_AI_AbstractRealtimeSession_Disconnect_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_Disconnect"></a>

### Disconnect()


```csharp
public void Disconnect()
```


Closes the session without waiting. Maps to `disconnect`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L755)

<a id="Vercel_AI_AbstractRealtimeSession_Dispose_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Releases the session. Maps to `dispose`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1386)

<a id="Vercel_AI_AbstractRealtimeSession_RequestResponse_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_RequestResponse_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `RequestResponse(IReadOnlyList<string>?)`


```csharp
public void RequestResponse(IReadOnlyList<string>? modalities = null)
```


Requests a response. Maps to `requestResponse`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modalities` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1070)

<a id="Vercel_AI_AbstractRealtimeSession_ResumeAudioCapture_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_ResumeAudioCapture"></a>

### ResumeAudioCapture()


```csharp
public Task ResumeAudioCapture()
```


Resumes capturing. Maps to `resumeAudioCapture`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1175)

<a id="Vercel_AI_AbstractRealtimeSession_ResumePlayback_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_ResumePlayback"></a>

### ResumePlayback()


```csharp
public Task ResumePlayback()
```


Resumes playback. Maps to `resumePlayback`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1365)

<a id="Vercel_AI_AbstractRealtimeSession_SendAudio_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_SendAudio_System_String_"></a>

### SendAudio(string)


```csharp
public void SendAudio(string audio)
```


Appends base64 audio to the input buffer. Maps to `sendAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `audio` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1041)

<a id="Vercel_AI_AbstractRealtimeSession_SendEvent_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_SendEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_"></a>

### SendEvent(RealtimeModelV4ClientEvent)


```csharp
public Task SendEvent(RealtimeModelV4ClientEvent clientEvent)
```


Sends a client event. Maps to `sendEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L962)

<a id="Vercel_AI_AbstractRealtimeSession_SendTextMessage_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_SendTextMessage_System_String_"></a>

### SendTextMessage(string)


```csharp
public void SendTextMessage(string text)
```


Sends a user text message and requests a response. Maps to `sendTextMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1015)

<a id="Vercel_AI_AbstractRealtimeSession_SetState_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_SetState_System_String_System_Object_"></a>

### SetState(string, object?)


```csharp
protected abstract void SetState(string key, object? value)
```


Publishes a changed state member. Maps to the abstract `setState`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1389)

<a id="Vercel_AI_AbstractRealtimeSession_StartAudioCapture_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_StartAudioCapture_Vercel_AI_Provider_RealtimeModelV4MediaStream_"></a>

### StartAudioCapture(RealtimeModelV4MediaStream)


```csharp
public void StartAudioCapture(RealtimeModelV4MediaStream stream)
```


Starts capturing a stream. Maps to `startAudioCapture`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [RealtimeModelV4MediaStream](/api/Vercel.AI.Provider/RealtimeModelV4MediaStream/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1132)

<a id="Vercel_AI_AbstractRealtimeSession_StopAudioCapture_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_StopAudioCapture"></a>

### StopAudioCapture()


```csharp
public void StopAudioCapture()
```


Stops capturing. Maps to `stopAudioCapture`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1291)

<a id="Vercel_AI_AbstractRealtimeSession_StopPlayback_"></a>
<a id="Vercel_AI_AbstractRealtimeSession_StopPlayback"></a>

### StopPlayback()


```csharp
public void StopPlayback()
```


Stops playback. Maps to `stopPlayback`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L1344)
