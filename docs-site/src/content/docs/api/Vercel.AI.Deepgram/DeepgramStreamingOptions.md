---
title: "DeepgramStreamingOptions"
description: "Options for live transcription. Nova models use the /v1/listen WebSocket and Flux models the turn-based /v2/listen WebSocket; each option applies to one of t..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramStreamingOptions"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramStreamingOptions
```


Options for live transcription. Nova models use the `/v1/listen` WebSocket and Flux models the turn-based
`/v2/listen` WebSocket; each option applies to one of the two and is ignored with a warning on the other. Maps
to `streaming` of `DeepgramTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L26)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Channels_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Channels"></a>

### Channels


```csharp
public int? Channels { get; set; }
```


Number of interleaved input audio channels. Defaults to one.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L38)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_DisableEndpointing_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_DisableEndpointing"></a>

### DisableEndpointing


```csharp
public bool? DisableEndpointing { get; set; }
```


Disables endpointing. Maps to `endpointing: false`. Cannot be combined with [Endpointing](#Vercel_AI_Deepgram_DeepgramStreamingOptions_Endpointing).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L35)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EagerEotThreshold_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EagerEotThreshold"></a>

### EagerEotThreshold


```csharp
public double? EagerEotThreshold { get; set; }
```


Flux: confidence required for an early `EagerEndOfTurn` event (0.3 to 0.9). Enables `EagerEndOfTurn`
and `TurnResumed` events.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L56)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Endpointing_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Endpointing"></a>

### Endpointing


```csharp
public int? Endpointing { get; set; }
```


Silence duration in milliseconds that ends a segment. Maps to `endpointing` as a number.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L32)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EotThreshold_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EotThreshold"></a>

### EotThreshold


```csharp
public double? EotThreshold { get; set; }
```


Flux: confidence required to end a turn (0.5 to 1, default 0.7).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L50)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EotTimeoutMs_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_EotTimeoutMs"></a>

### EotTimeoutMs


```csharp
public int? EotTimeoutMs { get; set; }
```


Flux: silence in milliseconds (500 to 60000) that forces the end of a turn.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L59)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_InterimResults_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_InterimResults"></a>

### InterimResults


```csharp
public bool? InterimResults { get; set; }
```


Returns revisable transcripts before a segment is finalized.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L29)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_LanguageHints_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_LanguageHints"></a>

### LanguageHints


```csharp
public IReadOnlyList<string>? LanguageHints { get; set; }
```


Flux Multilingual (`flux-general-multi`): language codes that bias detection. Without hints the language
is auto-detected.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L65)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Multichannel_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_Multichannel"></a>

### Multichannel


```csharp
public bool? Multichannel { get; set; }
```


Transcribes each input channel independently.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L41)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_UtteranceEndMs_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_UtteranceEndMs"></a>

### UtteranceEndMs


```csharp
public int? UtteranceEndMs { get; set; }
```


Silence duration in milliseconds (at least 1000) before an utterance-end event.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L47)

<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_VadEvents_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingOptions_VadEvents"></a>

### VadEvents


```csharp
public bool? VadEvents { get; set; }
```


Emits speech-start events in raw chunks.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L44)
