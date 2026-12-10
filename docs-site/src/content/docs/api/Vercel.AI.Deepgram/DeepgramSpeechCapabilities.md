---
title: "DeepgramSpeechCapabilities"
description: "Request configuration of a Deepgram speech model id."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramSpeechCapabilities"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramSpeechCapabilities
```


Request configuration of a Deepgram speech model id.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L28)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Flux_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_Flux"></a>

### Flux


```csharp
public bool Flux { get; }
```


True for Flux voices (`flux-<voice>-<language>`), served only by `/v2/speak`. Aura voices are served only by `/v1/speak`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L40)

<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_VoiceFamily_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechCapabilities_VoiceFamily"></a>

### VoiceFamily


```csharp
public bool VoiceFamily { get; }
```


True for a bare family id (`aura`, `aura-2`, `flux`) that composes the model id from the voice and language.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L37)
