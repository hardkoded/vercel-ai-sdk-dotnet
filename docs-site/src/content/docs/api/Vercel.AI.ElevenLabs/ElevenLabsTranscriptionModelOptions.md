---
title: "ElevenLabsTranscriptionModelOptions"
description: "ElevenLabs transcription options. Assign it to ProviderOptions as it is. Maps to ElevenLabsTranscriptionModelOptions of elevenlabs-transcription-model-option..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


ElevenLabs transcription options. Assign it to `ProviderOptions` as it is. Maps to
`ElevenLabsTranscriptionModelOptions` of `elevenlabs-transcription-model-options.ts`. Explicit
`null` values of a raw dictionary count as absent, like `nullish()`. Unknown keys are ignored, like zod.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L141)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Diarize_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Diarize"></a>

### Diarize


```csharp
public bool? Diarize { get; set; }
```


Whether speakers are identified. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L159)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L144)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_FileFormat_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_FileFormat"></a>

### FileFormat


```csharp
public ElevenLabsFileFormat? FileFormat { get; set; }
```


The format of the audio file. Defaults to `other`.

**Value:** `ElevenLabsFileFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L162)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_LanguageCode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_LanguageCode"></a>

### LanguageCode


```csharp
public string? LanguageCode { get; set; }
```


The language of the audio, as an ISO 639-1 or ISO 639-3 code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L147)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_NumSpeakers_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_NumSpeakers"></a>

### NumSpeakers


```csharp
public int? NumSpeakers { get; set; }
```


The number of speakers in the audio, between 1 and 32.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L153)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_NumbersFormat_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_NumbersFormat"></a>

### NumbersFormat


```csharp
public ElevenLabsNumbersFormat? NumbersFormat { get; set; }
```


How numbers are written in the transcript. `scribe_v3` only.

**Value:** `ElevenLabsNumbersFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L168)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_SecondaryLanguageCodes_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_SecondaryLanguageCodes"></a>

### SecondaryLanguageCodes


```csharp
public IReadOnlyList<string>? SecondaryLanguageCodes { get; set; }
```


ISO 639-1 or ISO 639-3 codes of other languages that may be spoken. `scribe_v3` only.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L171)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_SourceUrl_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_SourceUrl"></a>

### SourceUrl


```csharp
public string? SourceUrl { get; set; }
```


The URL of the audio to transcribe, instead of the uploaded audio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L165)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Streaming_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_Streaming"></a>

### Streaming


```csharp
public ElevenLabsTranscriptionStreamingOptions? Streaming { get; set; }
```


Options for realtime transcription.

**Value:** [ElevenLabsTranscriptionStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionStreamingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L174)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_TagAudioEvents_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_TagAudioEvents"></a>

### TagAudioEvents


```csharp
public bool? TagAudioEvents { get; set; }
```


Whether audio events such as laughter are tagged. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L150)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_TimestampsGranularity_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_TimestampsGranularity"></a>

### TimestampsGranularity


```csharp
public ElevenLabsTimestampsGranularity? TimestampsGranularity { get; set; }
```


The granularity of timestamps. Defaults to `word`.

**Value:** `ElevenLabsTimestampsGranularity?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L156)

## Methods

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `elevenlabs`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | An option has the wrong shape or is out of range. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L178)
