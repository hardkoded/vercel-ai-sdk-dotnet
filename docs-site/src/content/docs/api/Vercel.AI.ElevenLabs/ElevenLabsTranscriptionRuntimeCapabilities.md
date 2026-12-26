---
title: "ElevenLabsTranscriptionRuntimeCapabilities"
description: "Transcription capabilities the ElevenLabs catalog declares beyond TranscriptionCapabilities. Upstream capabilities.transcription.timestamps, capabilities.tra..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsTranscriptionRuntimeCapabilities"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsTranscriptionRuntimeCapabilities
```


Transcription capabilities the ElevenLabs catalog declares beyond [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/).
Upstream `capabilities.transcription.timestamps`, `capabilities.transcription.languageDetection` and
`capabilities.transcription.turnPrediction`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L28)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_LanguageDetection_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_LanguageDetection"></a>

### LanguageDetection


```csharp
public ModelCapability LanguageDetection { get; init; }
```


Upstream `languageDetection`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L34)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_Timestamps_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_Timestamps"></a>

### Timestamps


```csharp
public ModelCapability Timestamps { get; init; }
```


Upstream `timestamps`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L31)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_TurnPrediction_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRuntimeCapabilities_TurnPrediction"></a>

### TurnPrediction


```csharp
public ModelCapability TurnPrediction { get; init; }
```


Upstream `turnPrediction`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L37)
