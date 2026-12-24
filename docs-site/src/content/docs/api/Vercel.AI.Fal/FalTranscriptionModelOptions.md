---
title: "FalTranscriptionModelOptions"
description: "fal transcription options. Assign it to ProviderOptions as it is. Maps to FalTranscriptionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FalTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Fal](/api/Vercel.AI.Fal/)


```csharp
public sealed class FalTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


fal transcription options. Assign it to `ProviderOptions` as it is. Maps to `FalTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L24)

## Properties

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSize_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSize"></a>

### BatchSize


```csharp
public int? BatchSize { get; set; }
```


Batch size. Defaults to 64. Set [BatchSizeIsNull](#Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSizeIsNull) to leave it out of the request.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L62)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSizeIsNull_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSizeIsNull"></a>

### BatchSizeIsNull


```csharp
public bool BatchSizeIsNull { get; set; }
```


Sends `batchSize: null` (upstream's nullable), which leaves the batch size out of the request, when
[BatchSize](#Vercel_AI_Fal_FalTranscriptionModelOptions_BatchSize) is not set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L68)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevel_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevel"></a>

### ChunkLevel


```csharp
public FalChunkLevel? ChunkLevel { get; set; }
```


Level of the chunks. Defaults to `segment`. Set [ChunkLevelIsNull](#Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevelIsNull) to send an explicit null.

**Value:** `FalChunkLevel?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L44)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevelIsNull_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevelIsNull"></a>

### ChunkLevelIsNull


```csharp
public bool ChunkLevelIsNull { get; set; }
```


Sends `chunkLevel: null` (upstream's nullable), which returns `word` chunks, when
[ChunkLevel](#Vercel_AI_Fal_FalTranscriptionModelOptions_ChunkLevel) is not set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L50)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Diarize_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Diarize"></a>

### Diarize


```csharp
public bool? Diarize { get; set; }
```


Diarizes the audio. Defaults to `true`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L41)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L27)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language of the audio. Defaults to `en`. Set [LanguageIsNull](#Vercel_AI_Fal_FalTranscriptionModelOptions_LanguageIsNull) to detect the language automatically.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L32)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_LanguageIsNull_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_LanguageIsNull"></a>

### LanguageIsNull


```csharp
public bool LanguageIsNull { get; set; }
```


Sends `language: null` (upstream's nullable), which detects the language automatically, when
[Language](#Vercel_AI_Fal_FalTranscriptionModelOptions_Language) is not set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L38)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_NumSpeakers_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_NumSpeakers"></a>

### NumSpeakers


```csharp
public int? NumSpeakers { get; set; }
```


Number of speakers. Detected when not set.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L71)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Version_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_Version"></a>

### Version


```csharp
public string? Version { get; set; }
```


Version of the model. Only `3`, the default. Set [VersionIsNull](#Vercel_AI_Fal_FalTranscriptionModelOptions_VersionIsNull) to leave it out of the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L53)

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_VersionIsNull_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_VersionIsNull"></a>

### VersionIsNull


```csharp
public bool VersionIsNull { get; set; }
```


Sends `version: null` (upstream's nullable), which leaves the version out of the request, when
[Version](#Vercel_AI_Fal_FalTranscriptionModelOptions_Version) is not set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L59)

## Methods

<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fal_FalTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fal`. Options that are not set are omitted, except those whose `IsNull` property is set, which are written as null.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalTranscriptionModelOptions.cs#L74)
