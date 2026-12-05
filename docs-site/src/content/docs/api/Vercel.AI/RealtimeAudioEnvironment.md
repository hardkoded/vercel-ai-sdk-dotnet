---
title: "RealtimeAudioEnvironment"
description: "The browser audio APIs BrowserRealtimeAudio and BrowserRealtimeLiveWebSocket use: new AudioContext({ sampleRate }) and navigator.mediaDevices.getUserMedia({..."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeAudioEnvironment"
  hidden: true
---

<a id="Vercel_AI_RealtimeAudioEnvironment"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeAudioEnvironment
```


The browser audio APIs [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/) and [BrowserRealtimeLiveWebSocket](/api/Vercel.AI/BrowserRealtimeLiveWebSocket/) use:
`new AudioContext({ sampleRate })` and `navigator.mediaDevices.getUserMedia({ audio: true })`. They have no
.NET counterpart, so the host supplies them.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeAudioContext.cs#L109)

## Constructors

<a id="Vercel_AI_RealtimeAudioEnvironment__ctor_"></a>
<a id="Vercel_AI_RealtimeAudioEnvironment__ctor_System_Func_System_Int32_Vercel_AI_IRealtimeAudioContext__System_Func_System_Threading_Tasks_Task_Vercel_AI_IRealtimeMediaStream___"></a>

### `RealtimeAudioEnvironment(Func<int, IRealtimeAudioContext>, Func<Task<IRealtimeMediaStream>>?)`


```csharp
public RealtimeAudioEnvironment(Func<int, IRealtimeAudioContext> createAudioContext, Func<Task<IRealtimeMediaStream>>? getUserMediaAsync = null)
```


Creates the environment.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `createAudioContext` | [Func&lt;int, IRealtimeAudioContext&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `getUserMediaAsync` | [Func&lt;Task&lt;IRealtimeMediaStream&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeAudioContext.cs#L112)

## Properties

<a id="Vercel_AI_RealtimeAudioEnvironment_CreateAudioContext_"></a>
<a id="Vercel_AI_RealtimeAudioEnvironment_CreateAudioContext"></a>

### CreateAudioContext


```csharp
public Func<int, IRealtimeAudioContext> CreateAudioContext { get; }
```


Creates an audio context with a sample rate. Maps to `new AudioContext({ sampleRate })`.

**Value:** [Func&lt;int, IRealtimeAudioContext&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeAudioContext.cs#L123)

<a id="Vercel_AI_RealtimeAudioEnvironment_GetUserMediaAsync_"></a>
<a id="Vercel_AI_RealtimeAudioEnvironment_GetUserMediaAsync"></a>

### GetUserMediaAsync


```csharp
public Func<Task<IRealtimeMediaStream>>? GetUserMediaAsync { get; }
```


Opens the microphone. Maps to `navigator.mediaDevices.getUserMedia({ audio: true })`.

**Value:** [Func&lt;Task&lt;IRealtimeMediaStream&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeAudioContext.cs#L126)
