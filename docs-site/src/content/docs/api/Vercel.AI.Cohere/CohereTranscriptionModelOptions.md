---
title: "CohereTranscriptionModelOptions"
description: "Cohere transcription options, read from providerOptions.cohere. Maps to CohereTranscriptionModelOptions of cohere-transcription-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereTranscriptionModelOptions
```


Cohere transcription options, read from `providerOptions.cohere`. Maps to `CohereTranscriptionModelOptions` of
`cohere-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


The language of the audio as an ISO-639-1 code, such as `en`, or `auto` to let the model detect it.
Cohere requires a language for every request. Transcribe 2 models default to `auto`. Earlier models do not
detect the language, so this option is required for them.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L21)

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Temperature_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


The sampling temperature, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L24)

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_TranscriptMode_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_TranscriptMode"></a>

### TranscriptMode


```csharp
public string? TranscriptMode { get; set; }
```


`verbatim` keeps the transcript as spoken. `clean` removes disfluencies such as filler words and
repetitions. Only Transcribe 2 models support `clean`. Defaults to `verbatim`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L30)
