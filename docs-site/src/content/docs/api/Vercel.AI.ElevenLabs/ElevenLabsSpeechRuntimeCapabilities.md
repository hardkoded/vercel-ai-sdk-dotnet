---
title: "ElevenLabsSpeechRuntimeCapabilities"
description: "Speech capabilities the ElevenLabs catalog declares beyond SpeechCapabilities. Upstream capabilities.speech.speech and capabilities.speech.streaming."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsSpeechRuntimeCapabilities"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsSpeechRuntimeCapabilities
```


Speech capabilities the ElevenLabs catalog declares beyond [SpeechCapabilities](/api/Vercel.AI/SpeechCapabilities/). Upstream
`capabilities.speech.speech` and `capabilities.speech.streaming`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L14)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities_Speech_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities_Speech"></a>

### Speech


```csharp
public bool Speech { get; init; }
```


Upstream `speech`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L17)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities_Streaming_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechRuntimeCapabilities_Streaming"></a>

### Streaming


```csharp
public ModelCapability Streaming { get; init; }
```


Upstream `streaming`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L20)
