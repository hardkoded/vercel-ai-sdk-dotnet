---
title: "RevAITranscriptionModelOptions"
description: "Rev.ai transcription options. Assign it to ProviderOptions as it is. Maps to RevaiTranscriptionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAITranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAITranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Rev.ai transcription options. Assign it to `ProviderOptions` as it is. Maps to
`RevaiTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L220)

## Properties

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_CustomVocabularies_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_CustomVocabularies"></a>

### CustomVocabularies


```csharp
public IReadOnlyList<RevAICustomVocabulary>? CustomVocabularies { get; set; }
```


Custom vocabularies.

**Value:** [IReadOnlyList&lt;RevAICustomVocabulary&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L283)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_CustomVocabularyId_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_CustomVocabularyId"></a>

### CustomVocabularyId


```csharp
public string? CustomVocabularyId { get; set; }
```


Id of a custom vocabulary.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L280)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_DeleteAfterSeconds_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_DeleteAfterSeconds"></a>

### DeleteAfterSeconds


```csharp
public double? DeleteAfterSeconds { get; set; }
```


Deletes the job after this many seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L235)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_DiarizationType_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_DiarizationType"></a>

### DiarizationType


```csharp
public RevAIDiarizationType? DiarizationType { get; set; }
```


Type of diarization.

**Value:** `RevAIDiarizationType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L277)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L223)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_FilterProfanity_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_FilterProfanity"></a>

### FilterProfanity


```csharp
public bool? FilterProfanity { get; set; }
```


Filters profanity.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L268)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_ForcedAlignment_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_ForcedAlignment"></a>

### ForcedAlignment


```csharp
public bool? ForcedAlignment { get; set; }
```


Performs forced alignment.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L298)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language of the audio. Defaults to `en`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L295)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Metadata_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Metadata"></a>

### Metadata


```csharp
public string? Metadata { get; set; }
```


Metadata of the job.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L229)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_NotificationConfig_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_NotificationConfig"></a>

### NotificationConfig


```csharp
public RevAINotificationConfig? NotificationConfig { get; set; }
```


Webhook notification.

**Value:** [RevAINotificationConfig](/api/Vercel.AI.RevAI/RevAINotificationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L232)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public int? PollTimeoutMs { get; set; }
```


Polling timeout in milliseconds. Defaults to 60000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L226)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_RemoveAtmospherics_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_RemoveAtmospherics"></a>

### RemoveAtmospherics


```csharp
public bool? RemoveAtmospherics { get; set; }
```


Removes atmospheric sounds.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L265)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_RemoveDisfluencies_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_RemoveDisfluencies"></a>

### RemoveDisfluencies


```csharp
public bool? RemoveDisfluencies { get; set; }
```


Removes disfluencies.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L262)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Rush_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Rush"></a>

### Rush


```csharp
public bool? Rush { get; set; }
```


Prioritizes the job.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L241)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SegmentsToTranscribe_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SegmentsToTranscribe"></a>

### SegmentsToTranscribe


```csharp
public IReadOnlyList<RevAISegment>? SegmentsToTranscribe { get; set; }
```


Segments to transcribe.

**Value:** [IReadOnlyList&lt;RevAISegment&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L247)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipDiarization_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipDiarization"></a>

### SkipDiarization


```csharp
public bool? SkipDiarization { get; set; }
```


Skips diarization.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L253)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipPostprocessing_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipPostprocessing"></a>

### SkipPostprocessing


```csharp
public bool? SkipPostprocessing { get; set; }
```


Skips post-processing.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L256)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipPunctuation_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SkipPunctuation"></a>

### SkipPunctuation


```csharp
public bool? SkipPunctuation { get; set; }
```


Skips punctuation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L259)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakerChannelsCount_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakerChannelsCount"></a>

### SpeakerChannelsCount


```csharp
public int? SpeakerChannelsCount { get; set; }
```


Number of speaker channels.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L271)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakerNames_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakerNames"></a>

### SpeakerNames


```csharp
public IReadOnlyList<RevAISpeakerName>? SpeakerNames { get; set; }
```


Names of the speakers.

**Value:** [IReadOnlyList&lt;RevAISpeakerName&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L250)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakersCount_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SpeakersCount"></a>

### SpeakersCount


```csharp
public int? SpeakersCount { get; set; }
```


Expected number of speakers.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L274)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_StrictCustomVocabulary_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_StrictCustomVocabulary"></a>

### StrictCustomVocabulary


```csharp
public bool? StrictCustomVocabulary { get; set; }
```


Strictly enforces the custom vocabulary.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L286)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SummarizationConfig_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_SummarizationConfig"></a>

### SummarizationConfig


```csharp
public RevAISummarizationConfig? SummarizationConfig { get; set; }
```


Summary of the transcription.

**Value:** [RevAISummarizationConfig](/api/Vercel.AI.RevAI/RevAISummarizationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L289)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_TestMode_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_TestMode"></a>

### TestMode


```csharp
public bool? TestMode { get; set; }
```


Runs the job in test mode.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L244)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_TranslationConfig_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_TranslationConfig"></a>

### TranslationConfig


```csharp
public RevAITranslationConfig? TranslationConfig { get; set; }
```


Translation of the transcription.

**Value:** [RevAITranslationConfig](/api/Vercel.AI.RevAI/RevAITranslationConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L292)

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Verbatim_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_Verbatim"></a>

### Verbatim


```csharp
public bool? Verbatim { get; set; }
```


Includes filler words and false starts.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L238)

## Methods

<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_RevAI_RevAITranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `revai`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L301)
