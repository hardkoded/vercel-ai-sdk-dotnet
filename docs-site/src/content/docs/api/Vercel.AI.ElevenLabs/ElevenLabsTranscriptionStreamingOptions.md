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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L73)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_CommitStrategy_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_CommitStrategy"></a>

### CommitStrategy


```csharp
public ElevenLabsCommitStrategy? CommitStrategy { get; set; }
```


When the transcript is committed.

**Value:** `ElevenLabsCommitStrategy?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L76)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Diarize_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Diarize"></a>

### Diarize


```csharp
public bool? Diarize { get; set; }
```


Whether each word is labelled with its speaker. `scribe_v3_live` only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L79)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EnableLogging_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EnableLogging"></a>

### EnableLogging


```csharp
public bool? EnableLogging { get; set; }
```


Whether ElevenLabs logs the session.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L82)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityDetection_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityDetection"></a>

### EntityDetection


```csharp
public IReadOnlyList<string>? EntityDetection { get; set; }
```


Entities to detect in each committed transcript: `all`, a category such as `pii`, or entity types such as
`email_address`. `scribe_v3_live` only.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L88)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityRedaction_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityRedaction"></a>

### EntityRedaction


```csharp
public IReadOnlyList<string>? EntityRedaction { get; set; }
```


Entities to redact from each committed transcript. Takes the values of [EntityDetection](#Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityDetection). `scribe_v3_live` only.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L91)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityRedactionMode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_EntityRedactionMode"></a>

### EntityRedactionMode


```csharp
public ElevenLabsEntityRedactionMode? EntityRedactionMode { get; set; }
```


How redacted entities are written.

**Value:** `ElevenLabsEntityRedactionMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L94)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_FilterBackgroundAudio_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_FilterBackgroundAudio"></a>

### FilterBackgroundAudio


```csharp
public bool? FilterBackgroundAudio { get; set; }
```


Whether background audio is filtered out.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L97)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeLanguageDetection_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeLanguageDetection"></a>

### IncludeLanguageDetection


```csharp
public bool? IncludeLanguageDetection { get; set; }
```


Whether the detected language is returned.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L100)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeTimestamps_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_IncludeTimestamps"></a>

### IncludeTimestamps


```csharp
public bool? IncludeTimestamps { get; set; }
```


Whether word timestamps are returned.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L103)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Keyterms_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_Keyterms"></a>

### Keyterms


```csharp
public IReadOnlyList<string>? Keyterms { get; set; }
```


Up to 50 key terms of at most 20 characters each.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L106)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSilenceDurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSilenceDurationMs"></a>

### MinSilenceDurationMs


```csharp
public int? MinSilenceDurationMs { get; set; }
```


Silence in milliseconds (50 to 2000) that commits a transcript.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L109)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSpeechDurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MinSpeechDurationMs"></a>

### MinSpeechDurationMs


```csharp
public int? MinSpeechDurationMs { get; set; }
```


Speech in milliseconds (50 to 2000) that counts as speech.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L112)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MultilangMode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_MultilangMode"></a>

### MultilangMode


```csharp
public bool? MultilangMode { get; set; }
```


Whether to follow speakers who switch languages. `scribe_v3_live` only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L115)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_NoVerbatim_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_NoVerbatim"></a>

### NoVerbatim


```csharp
public bool? NoVerbatim { get; set; }
```


Whether disfluencies are left out.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L118)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_PreviousText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_PreviousText"></a>

### PreviousText


```csharp
public string? PreviousText { get; set; }
```


The text that came before the audio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L121)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_SecondaryLanguages_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_SecondaryLanguages"></a>

### SecondaryLanguages


```csharp
public IReadOnlyList<string>? SecondaryLanguages { get; set; }
```


Other languages the speaker may use.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L124)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_TranscriptEdit_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_TranscriptEdit"></a>

### TranscriptEdit


```csharp
public string? TranscriptEdit { get; set; }
```


An instruction of 1 to 2000 characters that ElevenLabs applies to each committed transcript. `scribe_v3_live` only.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L127)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadSilenceThresholdSecs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadSilenceThresholdSecs"></a>

### VadSilenceThresholdSecs


```csharp
public double? VadSilenceThresholdSecs { get; set; }
```


Seconds of silence (0.3 to 3) that commit a transcript with voice activity detection.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L130)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadThreshold_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionStreamingOptions_VadThreshold"></a>

### VadThreshold


```csharp
public double? VadThreshold { get; set; }
```


Voice activity threshold, between 0.1 and 0.9.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L133)
