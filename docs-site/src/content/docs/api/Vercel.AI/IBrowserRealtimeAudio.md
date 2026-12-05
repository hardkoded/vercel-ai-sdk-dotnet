---
title: "IBrowserRealtimeAudio"
description: "Microphone capture and speaker playback. Maps to BrowserRealtimeAudio. .NET has no browser audio stack, so the host supplies the implementation through Audio..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IBrowserRealtimeAudio"
  hidden: true
---

<a id="Vercel_AI_IBrowserRealtimeAudio"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public interface IBrowserRealtimeAudio : IDisposable
```


Microphone capture and speaker playback. Maps to `BrowserRealtimeAudio`. .NET has no browser audio stack, so
the host supplies the implementation through [AudioFactory](/api/Vercel.AI/RealtimeSessionOptions/#Vercel_AI_RealtimeSessionOptions_AudioFactory).

**Derived:** [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L45)
