---
title: "BrowserRealtimeAudioFactory"
description: "Creates the audio of a session. Maps to new BrowserRealtimeAudio(options)."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeAudioFactory"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeAudioFactory"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public delegate IBrowserRealtimeAudio BrowserRealtimeAudioFactory(BrowserRealtimeAudioOptions options)
```


Creates the audio of a session. Maps to `new BrowserRealtimeAudio(options)`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeAudioOptions](/api/Vercel.AI/BrowserRealtimeAudioOptions/) |  |

**Returns:** [IBrowserRealtimeAudio](/api/Vercel.AI/IBrowserRealtimeAudio/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L80)
