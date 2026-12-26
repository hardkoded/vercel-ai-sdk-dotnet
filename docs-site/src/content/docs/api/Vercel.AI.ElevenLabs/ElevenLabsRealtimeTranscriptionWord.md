---
title: "ElevenLabsRealtimeTranscriptionWord"
description: "A word of a realtime transcript, with ElevenLabs' field names (as in the batch words metadata). ElevenLabs sends no per-character timing on diarized words, s..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsRealtimeTranscriptionWord"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsRealtimeTranscriptionWord
```


A word of a realtime transcript, with ElevenLabs' field names (as in the batch `words` metadata). ElevenLabs sends
no per-character timing on diarized words, so the field is not kept. Maps to
`ElevenLabsRealtimeTranscriptionWord`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L15)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_End_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_End"></a>

### End


```csharp
[JsonPropertyName("end")]
public double? End { get; set; }
```


End, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L26)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Logprob_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Logprob"></a>

### Logprob


```csharp
[JsonPropertyName("logprob")]
public double? Logprob { get; set; }
```


The log of the probability with which the token was predicted.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L38)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_SpeakerId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_SpeakerId"></a>

### SpeakerId


```csharp
[JsonPropertyName("speaker_id")]
public string? SpeakerId { get; set; }
```


`speaker_0`, `speaker_1` and so on, or null when no speaker is identified.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L34)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Start_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Start"></a>

### Start


```csharp
[JsonPropertyName("start")]
public double? Start { get; set; }
```


Start, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L22)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string? Text { get; set; }
```


The word.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L18)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Type_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRealtimeTranscriptionWord_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string? Type { get; set; }
```


The kind of token, such as `word` or `spacing`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L30)
