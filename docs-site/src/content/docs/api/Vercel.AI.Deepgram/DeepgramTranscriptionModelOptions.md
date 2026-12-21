---
title: "DeepgramTranscriptionModelOptions"
description: "Deepgram transcription options. Assign it to ProviderOptions as it is. Maps to DeepgramTranscriptionModelOptions of deepgram-transcription-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Deepgram transcription options. Assign it to `ProviderOptions` as it is. Maps to
`DeepgramTranscriptionModelOptions` of `deepgram-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L180)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_DetectEntities_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_DetectEntities"></a>

### DetectEntities


```csharp
public bool? DetectEntities { get; set; }
```


Whether to detect and tag named entities in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L215)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_DetectLanguage_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_DetectLanguage"></a>

### DetectLanguage


```csharp
public bool? DetectLanguage { get; set; }
```


Whether Deepgram detects the language of the audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L191)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Diarize_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Diarize"></a>

### Diarize


```csharp
public bool? Diarize { get; set; }
```


Whether to identify different speakers in the audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L233)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L183)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_FillerWords_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_FillerWords"></a>

### FillerWords


```csharp
public bool? FillerWords { get; set; }
```


Whether to include filler words such as um and uh in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L242)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Intents_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Intents"></a>

### Intents


```csharp
public bool? Intents { get; set; }
```


Whether to identify intents in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L209)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Keyterm_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Keyterm"></a>

### Keyterm


```csharp
public IReadOnlyList<string>? Keyterm { get; set; }
```


Key terms to boost recognition of. Each entry is sent as a separate `keyterm` parameter. Empty entries are
skipped.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L230)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language of the audio. If not set, Deepgram defaults to English. Use [DetectLanguage](#Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_DetectLanguage) to detect it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L188)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_MipOptOut_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_MipOptOut"></a>

### MipOptOut


```csharp
public bool? MipOptOut { get; set; }
```


Opts out requests from the Deepgram Model Improvement Program.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L245)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Paragraphs_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Paragraphs"></a>

### Paragraphs


```csharp
public bool? Paragraphs { get; set; }
```


Whether to format the transcript into paragraphs.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L200)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Punctuate_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Punctuate"></a>

### Punctuate


```csharp
public bool? Punctuate { get; set; }
```


Whether to add punctuation to the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L197)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Redact_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Redact"></a>

### Redact


```csharp
public IReadOnlyList<string>? Redact { get; set; }
```


Terms or patterns to redact from the transcript.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L218)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_RedactUsage_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_RedactUsage"></a>

### RedactUsage


```csharp
public bool? RedactUsage { get; set; }
```


Stores `[REDACTED]` in Deepgram's usage records in place of the user-supplied text parameters such as
`keyterm`, `replace` and `search`. Does not change the transcription or the response.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L251)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Replace_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Replace"></a>

### Replace


```csharp
public string? Replace { get; set; }
```


Find and replace terms in the transcript, as `find:replacement`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L221)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Search_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Search"></a>

### Search


```csharp
public string? Search { get; set; }
```


Term or phrase to search for in the transcript.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L224)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Sentiment_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Sentiment"></a>

### Sentiment


```csharp
public bool? Sentiment { get; set; }
```


Whether to analyze sentiment in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L212)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_SmartFormat_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_SmartFormat"></a>

### SmartFormat


```csharp
public bool? SmartFormat { get; set; }
```


Whether to format written-out numbers, dates and times.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L194)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Streaming_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Streaming"></a>

### Streaming


```csharp
public DeepgramStreamingOptions? Streaming { get; set; }
```


Options for live transcription.

**Value:** [DeepgramStreamingOptions](/api/Vercel.AI.Deepgram/DeepgramStreamingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L254)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Summarize_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Summarize"></a>

### Summarize


```csharp
public DeepgramSummarize? Summarize { get; set; }
```


Whether to generate a summary of the transcript.

**Value:** `DeepgramSummarize?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L203)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Topics_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Topics"></a>

### Topics


```csharp
public bool? Topics { get; set; }
```


Whether to identify topics in the transcript.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L206)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_UttSplit_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_UttSplit"></a>

### UttSplit


```csharp
public double? UttSplit { get; set; }
```


Minimum duration of silence in seconds that triggers a new utterance.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L239)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Utterances_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_Utterances"></a>

### Utterances


```csharp
public bool? Utterances { get; set; }
```


Whether to segment the transcript into utterances.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L236)

## Methods

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `deepgram`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Deepgram does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L258)
