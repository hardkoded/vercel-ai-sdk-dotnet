---
title: "AzureTranscriptionModelSpeechOptions"
description: "Options of the Azure Speech transcription API. Maps to AzureTranscriptionModelSpeechOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureTranscriptionModelSpeechOptions"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureTranscriptionModelSpeechOptions
```


Options of the Azure Speech transcription API. Maps to `AzureTranscriptionModelSpeechOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L82)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Diarization_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Diarization"></a>

### Diarization


```csharp
public AzureTranscriptionDiarization? Diarization { get; set; }
```


Speaker diarization. Speaker IDs are available in provider metadata.

**Value:** [AzureTranscriptionDiarization](/api/Vercel.AI.Azure/AzureTranscriptionDiarization/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L94)

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Locales_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Locales"></a>

### Locales


```csharp
public IReadOnlyList<string>? Locales { get; set; }
```


Forces a single language, for example `["en"]`. Omit for automatic language detection and code switching. Exactly one code.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L91)

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_PhraseList_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_PhraseList"></a>

### PhraseList


```csharp
public AzureTranscriptionPhraseList? PhraseList { get; set; }
```


Keyword biasing for names and domain terminology.

**Value:** [AzureTranscriptionPhraseList](/api/Vercel.AI.Azure/AzureTranscriptionPhraseList/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L97)

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Timestamps_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_Timestamps"></a>

### Timestamps


```csharp
public AzureTranscriptionTimestamps? Timestamps { get; set; }
```


Timing granularity. Defaults to `segment` so results include timed segments (Azure's own default is `none`).

**Value:** `AzureTranscriptionTimestamps?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L85)

<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_TranscribeStyle_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelSpeechOptions_TranscribeStyle"></a>

### TranscribeStyle


```csharp
public AzureTranscriptionStyle? TranscribeStyle { get; set; }
```


`verbatim` keeps fillers and false starts, `clean` removes them. Azure defaults to `verbatim`.

**Value:** `AzureTranscriptionStyle?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechTranscriptionModelOptions.cs#L88)
