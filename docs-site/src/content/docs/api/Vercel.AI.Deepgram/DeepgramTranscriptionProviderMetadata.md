---
title: "DeepgramTranscriptionProviderMetadata"
description: "The providerMetadata.deepgram of a transcription result. Each member is set only when Deepgram returned the matching feature. Maps to DeepgramTranscriptionPr..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramTranscriptionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramTranscriptionProviderMetadata
```


The `providerMetadata.deepgram` of a transcription result. Each member is set only when Deepgram returned the
matching feature. Maps to `DeepgramTranscriptionProviderMetadata['deepgram']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L241)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Entities_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Entities"></a>

### Entities


```csharp
public List<DeepgramEntity>? Entities { get; set; }
```


`detectEntities: true`, for every channel. Empty when a channel returned an empty list and no channel
returned a readable entity.

**Value:** [List&lt;DeepgramEntity&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L259)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Intents_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Intents"></a>

### Intents


```csharp
public DeepgramIntents? Intents { get; set; }
```


`intents: true`.

**Value:** [DeepgramIntents](/api/Vercel.AI.Deepgram/DeepgramIntents/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L250)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Sentiments_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Sentiments"></a>

### Sentiments


```csharp
public DeepgramSentiments? Sentiments { get; set; }
```


`sentiment: true`.

**Value:** [DeepgramSentiments](/api/Vercel.AI.Deepgram/DeepgramSentiments/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L253)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_SpeakerLabels_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_SpeakerLabels"></a>

### SpeakerLabels


```csharp
public List<DeepgramSpeakerLabel>? SpeakerLabels { get; set; }
```


`diarize: true`: every word that carries a speaker, for every channel. Never empty: null both when no
word carries a speaker and when no such word is readable.

**Value:** [List&lt;DeepgramSpeakerLabel&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L265)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Summary_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Summary"></a>

### Summary


```csharp
public DeepgramSummary? Summary { get; set; }
```


`summarize: 'v2'`. Either field may be missing.

**Value:** [DeepgramSummary](/api/Vercel.AI.Deepgram/DeepgramSummary/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L244)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Topics_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Topics"></a>

### Topics


```csharp
public DeepgramTopics? Topics { get; set; }
```


`topics: true`.

**Value:** [DeepgramTopics](/api/Vercel.AI.Deepgram/DeepgramTopics/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L247)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Usage_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Usage"></a>

### Usage


```csharp
public DeepgramUsage? Usage { get; set; }
```


Per-feature usage of the audio intelligence features.

**Value:** [DeepgramUsage](/api/Vercel.AI.Deepgram/DeepgramUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L271)

<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Utterances_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTranscriptionProviderMetadata_Utterances"></a>

### Utterances


```csharp
public List<DeepgramUtterance>? Utterances { get; set; }
```


`utterances: true`.

**Value:** [List&lt;DeepgramUtterance&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L268)
