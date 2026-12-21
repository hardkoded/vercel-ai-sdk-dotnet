---
title: "DeepgramTranscriptionCapabilities"
description: "Capabilities of a Deepgram transcription model. Maps to getDeepgramTranscriptionModelEntry's result."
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


Capabilities of a Deepgram transcription model. Maps to `getDeepgramTranscriptionModelEntry`'s result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L88)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Capabilities_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Capabilities"></a>

### Capabilities


```csharp
public TranscriptionCapabilities Capabilities { get; }
```


Upstream `capabilities.transcription`.

**Value:** [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L113)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Flux_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Flux"></a>

### Flux


```csharp
public bool Flux { get; }
```


True for Flux models, which only the turn-based `/v2/listen` WebSocket serves. Maps to `requestConfig.transcription.flux`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L104)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_MipOptOut_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_MipOptOut"></a>

### MipOptOut


```csharp
public bool MipOptOut { get; }
```


True when the model lists `mipOptOut` as a supported transcription option.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L107)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_ProviderOptions_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, ModelCapability> ProviderOptions { get; }
```


Upstream `providerOptions.transcription`, keyed by the options of [Transcription](/api/Vercel.AI.Deepgram/DeepgramProviderOptions/#Vercel_AI_Deepgram_DeepgramProviderOptions_Transcription).

**Value:** [IReadOnlyDictionary&lt;string, ModelCapability&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L116)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Streaming_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionCapabilities_Streaming"></a>

### Streaming


```csharp
public bool Streaming { get; }
```


True when the model streams: Nova models over `/v1/listen` and Flux models over `/v2/listen`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L110)
