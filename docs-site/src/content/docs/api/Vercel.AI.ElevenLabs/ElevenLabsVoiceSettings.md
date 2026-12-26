---
title: "ElevenLabsVoiceSettings"
description: "Voice settings of a speech request. Maps to voiceSettings."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsVoiceSettings"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsVoiceSettings
```


Voice settings of a speech request. Maps to `voiceSettings`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L27)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_SimilarityBoost_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_SimilarityBoost"></a>

### SimilarityBoost


```csharp
public double? SimilarityBoost { get; set; }
```


Similarity boost, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L33)

<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_Stability_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_Stability"></a>

### Stability


```csharp
public double? Stability { get; set; }
```


Stability of the voice, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L30)

<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_Style_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_Style"></a>

### Style


```csharp
public double? Style { get; set; }
```


Style exaggeration, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L36)

<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_UseSpeakerBoost_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsVoiceSettings_UseSpeakerBoost"></a>

### UseSpeakerBoost


```csharp
public bool? UseSpeakerBoost { get; set; }
```


Whether to boost the similarity to the speaker.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L39)
