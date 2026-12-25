---
title: "FishAudioSpeechCapabilities"
description: "Speech capabilities of a Fish Audio model. Maps to the speech section of getFishAudioSpeechModelEntry."
editUrl: false
prev: false
next: false
sidebar:
  label: "FishAudioSpeechCapabilities"
  hidden: true
---

<a id="Vercel_AI_FishAudio_FishAudioSpeechCapabilities"></a>

Namespace: [Vercel.AI.FishAudio](/api/Vercel.AI.FishAudio/)


```csharp
public sealed class FishAudioSpeechCapabilities : SpeechCapabilities
```


Speech capabilities of a Fish Audio model. Maps to the `speech` section of `getFishAudioSpeechModelEntry`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SpeechCapabilities](/api/Vercel.AI/SpeechCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioModelCatalog.cs#L24)

## Properties

<a id="Vercel_AI_FishAudio_FishAudioSpeechCapabilities_MultiSpeaker_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechCapabilities_MultiSpeaker"></a>

### MultiSpeaker


```csharp
public ModelCapability MultiSpeaker { get; init; }
```


Upstream `multiSpeaker`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioModelCatalog.cs#L27)

<a id="Vercel_AI_FishAudio_FishAudioSpeechCapabilities_NormalizeLoudness_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechCapabilities_NormalizeLoudness"></a>

### NormalizeLoudness


```csharp
public ModelCapability NormalizeLoudness { get; init; }
```


Upstream `normalizeLoudness`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioModelCatalog.cs#L30)
