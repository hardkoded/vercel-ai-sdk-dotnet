---
title: "CohereTranscriptionModelOptions"
description: "Cohere transcription options, assigned to ProviderOptions as they are or read from providerOptions.cohere. Maps to CohereTranscriptionModelOptions of cohere-..."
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
public sealed class CohereTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cohere transcription options, assigned to `ProviderOptions` as they are or read from `providerOptions.cohere`. Maps to `CohereTranscriptionModelOptions` of
`cohere-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L28)

## Properties

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L31)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L38)

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Temperature_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


The sampling temperature, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L41)

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_TranscriptMode_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_TranscriptMode"></a>

### TranscriptMode


```csharp
public CohereTranscriptMode? TranscriptMode { get; set; }
```


`verbatim` keeps the transcript as spoken. `clean` removes disfluencies such as filler words and
repetitions. Only Transcribe 2 models support `clean`. Defaults to `verbatim`.

**Value:** `CohereTranscriptMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L47)

## Methods

<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `cohere`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Cohere does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L51)
