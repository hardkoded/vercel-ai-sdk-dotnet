---
title: "XaiTranscriptionModelOptions"
description: "xAI transcription options, read from providerOptions.xai. Assign it to ProviderOptions as it is. Maps to XaiTranscriptionModelOptions of xai-transcription-mo..."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


xAI transcription options, read from `providerOptions.xai`. Assign it to
`ProviderOptions` as it is. Maps to `XaiTranscriptionModelOptions` of
`xai-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L34)

## Properties

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_AudioFormat_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_AudioFormat"></a>

### AudioFormat


```csharp
public string? AudioFormat { get; set; }
```


Input audio encoding for raw, headerless audio: `pcm`, `mulaw`, or `alaw`. Container formats such as
Ogg/Opus are auto-detected, so do not set this for them. `opus` is for streaming only, with one raw Opus packet per chunk.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L46)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Channels_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Channels"></a>

### Channels


```csharp
public int? Channels { get; set; }
```


Number of interleaved audio channels. Between 2 and 8.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L61)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Diarize_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Diarize"></a>

### Diarize


```csharp
public bool? Diarize { get; set; }
```


Enable speaker diarization.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L64)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L39)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_FillerWords_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_FillerWords"></a>

### FillerWords


```csharp
public bool? FillerWords { get; set; }
```


Include filler words such as "uh" and "um" in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L70)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Format_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Format"></a>

### Format


```csharp
public bool? Format { get; set; }
```


Enable inverse text normalization. Requires [Language](#Vercel_AI_Xai_XaiTranscriptionModelOptions_Language).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L55)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Keyterm_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Keyterm"></a>

### Keyterm


```csharp
public IReadOnlyList<string>? Keyterm { get; set; }
```


Terms to bias transcription toward.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L67)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language code used for inverse text normalization.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L52)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Multichannel_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Multichannel"></a>

### Multichannel


```csharp
public bool? Multichannel { get; set; }
```


Enable per-channel transcription for multichannel audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L58)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_SampleRate_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; set; }
```


Sample rate of the input audio in Hz.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L49)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Streaming_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_Streaming"></a>

### Streaming


```csharp
public XaiTranscriptionStreamingOptions? Streaming { get; set; }
```


Options for streaming speech-to-text over WebSocket.

**Value:** [XaiTranscriptionStreamingOptions](/api/Vercel.AI.Xai/XaiTranscriptionStreamingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L76)

<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_VadThreshold_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionModelOptions_VadThreshold"></a>

### VadThreshold


```csharp
public double? VadThreshold { get; set; }
```


Voice activity detection threshold between 0 and 1. Defaults to 0.5 for `transcribe` and 0.08 for streaming. 0 disables the filter.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiTranscriptionModelOptions.cs#L73)
