---
title: "ElevenLabsDialogueOptions"
description: "Options for streaming a dialogue between several voices. Maps to dialogue."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsDialogueOptions"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsDialogueOptions"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsDialogueOptions
```


Options for streaming a dialogue between several voices. Maps to `dialogue`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L82)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsDialogueOptions_VoiceSettings_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsDialogueOptions_VoiceSettings"></a>

### VoiceSettings


```csharp
public ElevenLabsDialogueVoiceSettings? VoiceSettings { get; set; }
```


Voice settings shared by the speakers.

**Value:** [ElevenLabsDialogueVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueVoiceSettings/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L88)

<a id="Vercel_AI_ElevenLabs_ElevenLabsDialogueOptions_Voices_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsDialogueOptions_Voices"></a>

### Voices


```csharp
public IReadOnlyList<string> Voices { get; set; }
```


The voice IDs of the speakers, one to ten.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L85)
