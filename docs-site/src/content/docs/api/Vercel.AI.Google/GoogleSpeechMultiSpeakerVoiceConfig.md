---
title: "GoogleSpeechMultiSpeakerVoiceConfig"
description: "Multi-speaker configuration of dialogue audio. Maps to multiSpeakerVoiceConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechMultiSpeakerVoiceConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechMultiSpeakerVoiceConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechMultiSpeakerVoiceConfig
```


Multi-speaker configuration of dialogue audio. Maps to `multiSpeakerVoiceConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L60)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechMultiSpeakerVoiceConfig_SpeakerVoiceConfigs_"></a>
<a id="Vercel_AI_Google_GoogleSpeechMultiSpeakerVoiceConfig_SpeakerVoiceConfigs"></a>

### SpeakerVoiceConfigs


```csharp
public IReadOnlyList<GoogleSpeechSpeakerVoiceConfig> SpeakerVoiceConfigs { get; set; }
```


The speakers. Gemini supports up to two.

**Value:** [IReadOnlyList&lt;GoogleSpeechSpeakerVoiceConfig&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L63)
