---
title: "DeepgramTranscriptionCapabilities"
description: "Capabilities of a Deepgram transcription model."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramTranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramTranscriptionCapabilities
```


Capabilities of a Deepgram transcription model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L8)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Flux_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Flux"></a>

### Flux


```csharp
public bool Flux { get; }
```


True for Flux models, which only the turn-based `/v2/listen` WebSocket serves. Maps to `requestConfig.transcription.flux`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L18)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_MipOptOut_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_MipOptOut"></a>

### MipOptOut


```csharp
public bool MipOptOut { get; }
```


True when the model lists `mipOptOut` as a supported transcription option.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L21)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Streaming_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Streaming"></a>

### Streaming


```csharp
public bool Streaming { get; }
```


True when the model streams: Nova models over `/v1/listen` and Flux models over `/v2/listen`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L24)
