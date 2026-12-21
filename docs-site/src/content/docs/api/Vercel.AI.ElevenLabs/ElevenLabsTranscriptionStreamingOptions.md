---
title: "ElevenLabsTranscriptionStreamingOptions"
description: "Options for realtime transcription. Maps to streaming of ElevenLabsTranscriptionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsTranscriptionStreamingOptions"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsTranscriptionStreamingOptions
```


Options for realtime transcription. Maps to `streaming` of `ElevenLabsTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L46)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_CommitStrategy_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_CommitStrategy"></a>

### CommitStrategy


```csharp
public ElevenLabsCommitStrategy? CommitStrategy { get; set; }
```


When the transcript is committed.

**Value:** `ElevenLabsCommitStrategy?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L49)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EnableLogging_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EnableLogging"></a>

### EnableLogging


```csharp
public bool? EnableLogging { get; set; }
```


Whether ElevenLabs logs the session.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L52)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_FilterBackgroundAudio_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_FilterBackgroundAudio"></a>

### FilterBackgroundAudio


```csharp
public bool? FilterBackgroundAudio { get; set; }
```


Whether background audio is filtered out.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L55)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeLanguageDetection_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeLanguageDetection"></a>

### IncludeLanguageDetection


```csharp
public bool? IncludeLanguageDetection { get; set; }
```


Whether the detected language is returned.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L58)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeTimestamps_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeTimestamps"></a>

### IncludeTimestamps


```csharp
public bool? IncludeTimestamps { get; set; }
```


Whether word timestamps are returned.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L61)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Keyterms_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Keyterms"></a>

### Keyterms


```csharp
public IReadOnlyList<string>? Keyterms { get; set; }
```


Up to 50 key terms of at most 20 characters each.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L64)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSilenceDurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSilenceDurationMs"></a>

### MinSilenceDurationMs


```csharp
public int? MinSilenceDurationMs { get; set; }
```


Silence in milliseconds (50 to 2000) that commits a transcript.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L67)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSpeechDurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSpeechDurationMs"></a>

### MinSpeechDurationMs


```csharp
public int? MinSpeechDurationMs { get; set; }
```


Speech in milliseconds (50 to 2000) that counts as speech.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L70)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_NoVerbatim_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_NoVerbatim"></a>

### NoVerbatim


```csharp
public bool? NoVerbatim { get; set; }
```


Whether disfluencies are left out.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L73)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_PreviousText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_PreviousText"></a>

### PreviousText


```csharp
public string? PreviousText { get; set; }
```


The text that came before the audio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L76)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_SecondaryLanguages_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_SecondaryLanguages"></a>

### SecondaryLanguages


```csharp
public IReadOnlyList<string>? SecondaryLanguages { get; set; }
```


Other languages the speaker may use.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L79)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadSilenceThresholdSecs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadSilenceThresholdSecs"></a>

### VadSilenceThresholdSecs


```csharp
public double? VadSilenceThresholdSecs { get; set; }
```


Seconds of silence (0.3 to 3) that commit a transcript with voice activity detection.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L82)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadThreshold_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadThreshold"></a>

### VadThreshold


```csharp
public double? VadThreshold { get; set; }
```


Voice activity threshold, between 0.1 and 0.9.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L85)
