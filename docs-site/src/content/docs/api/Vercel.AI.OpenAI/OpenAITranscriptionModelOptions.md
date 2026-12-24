---
title: "OpenAITranscriptionModelOptions"
description: "OpenAI transcription options. Assign it to ProviderOptions as it is. Routers that also call the OpenAI transcription API, such as Azure, accept these options..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAITranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAITranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI transcription options. Assign it to `ProviderOptions` as it is. Routers that also call the OpenAI
transcription API, such as Azure, accept these options under their own providerOptions key. Maps to
`OpenAITranscriptionModelOptions` of `openai-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L95)

## Properties

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ChunkingStrategy_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ChunkingStrategy"></a>

### ChunkingStrategy


```csharp
public OpenAIChunkingStrategy? ChunkingStrategy { get; set; }
```


Controls how the audio is split into chunks before transcription.

**Value:** [OpenAIChunkingStrategy](/api/Vercel.AI.OpenAI/OpenAIChunkingStrategy/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L125)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L98)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Include_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<string>? Include { get; set; }
```


Additional information to include in the transcription response.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L101)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Keywords_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Keywords"></a>

### Keywords


```csharp
public IReadOnlyList<string>? Keywords { get; set; }
```


Vocabulary hints such as names or technical terms. For streaming, supported by `gpt-live-transcribe` and `gpt-transcribe`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L110)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


The language of the input audio in ISO-639-1 format.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L104)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Languages_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Languages"></a>

### Languages


```csharp
public IReadOnlyList<string>? Languages { get; set; }
```


Expected languages for REST transcription, for example with `gpt-transcribe`. Use this instead of [Language](#Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Language).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L107)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Prompt_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; set; }
```


Context about the audio, the desired style, or a previous segment. Not supported by `gpt-realtime-whisper`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L113)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ResponseFormat_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ResponseFormat"></a>

### ResponseFormat


```csharp
public OpenAITranscriptionResponseFormat? ResponseFormat { get; set; }
```


The format of the transcription response.

**Value:** `OpenAITranscriptionResponseFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L122)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Streaming_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Streaming"></a>

### Streaming


```csharp
public OpenAIStreamingTranscriptionOptions? Streaming { get; set; }
```


Options for streaming transcription models such as `gpt-live-transcribe`.

**Value:** [OpenAIStreamingTranscriptionOptions](/api/Vercel.AI.OpenAI/OpenAIStreamingTranscriptionOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L128)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Temperature_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


The sampling temperature, between 0 and 1. Defaults to 0.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L116)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_TimestampGranularities_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_TimestampGranularities"></a>

### TimestampGranularities


```csharp
public IReadOnlyList<OpenAITimestampGranularity>? TimestampGranularities { get; set; }
```


The timestamp granularities to populate. Defaults to `segment` when the response format is `verbose_json`.

**Value:** [IReadOnlyList&lt;OpenAITimestampGranularity&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L119)

## Methods

<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `openai`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value OpenAI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L132)
