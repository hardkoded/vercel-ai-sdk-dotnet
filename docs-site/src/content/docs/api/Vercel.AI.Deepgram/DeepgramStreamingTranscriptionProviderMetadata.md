---
title: "DeepgramStreamingTranscriptionProviderMetadata"
description: "The providerMetadata.deepgram of a live Nova transcript-partial or transcript-final part. SpeechFinal is Deepgram's speech_final flag (an utterance boundary)..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramStreamingTranscriptionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramStreamingTranscriptionProviderMetadata
```


The `providerMetadata.deepgram` of a live Nova `transcript-partial` or `transcript-final` part.
[SpeechFinal](#Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeechFinal) is Deepgram's `speech_final` flag (an utterance boundary). Final parts also carry
the [SpeakerLabels](#Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeakerLabels) and [Entities](#Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_Entities) of their `Results` message, when Deepgram returned
them. Maps to `DeepgramStreamingTranscriptionProviderMetadata['deepgram']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L290)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_Entities_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_Entities"></a>

### Entities


```csharp
public List<DeepgramEntity>? Entities { get; set; }
```


The entities of the message.

**Value:** [List&lt;DeepgramEntity&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L296)

<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeakerLabels_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeakerLabels"></a>

### SpeakerLabels


```csharp
public List<DeepgramSpeakerLabel>? SpeakerLabels { get; set; }
```


The speaker labels of the message.

**Value:** [List&lt;DeepgramSpeakerLabel&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L299)

<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeechFinal_"></a>
<a id="Vercel_AI_Deepgram_DeepgramStreamingTranscriptionProviderMetadata_SpeechFinal"></a>

### SpeechFinal


```csharp
public bool SpeechFinal { get; set; }
```


Deepgram's `speech_final` flag.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L293)
