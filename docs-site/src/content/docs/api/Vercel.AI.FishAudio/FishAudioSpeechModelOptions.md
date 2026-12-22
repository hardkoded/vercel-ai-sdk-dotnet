---
title: "FishAudioSpeechModelOptions"
description: "Fish Audio speech options. Assign it to ProviderOptions as it is. Maps to FishAudioSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FishAudioSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions"></a>

Namespace: [Vercel.AI.FishAudio](/api/Vercel.AI.FishAudio/)


```csharp
public sealed class FishAudioSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Fish Audio speech options. Assign it to `ProviderOptions` as it is. Maps to `FishAudioSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L27)

## Properties

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ChunkLength_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ChunkLength"></a>

### ChunkLength


```csharp
public int? ChunkLength { get; set; }
```


Text segment size, 100 to 300.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L60)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ConditionOnPreviousChunks_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ConditionOnPreviousChunks"></a>

### ConditionOnPreviousChunks


```csharp
public bool? ConditionOnPreviousChunks { get; set; }
```


Reuses earlier audio as context.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L75)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_EarlyStopThreshold_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_EarlyStopThreshold"></a>

### EarlyStopThreshold


```csharp
public double? EarlyStopThreshold { get; set; }
```


Early-stop threshold of batch processing, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L78)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L30)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Features_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Features"></a>

### Features


```csharp
public IReadOnlyList<string>? Features { get; set; }
```


Flags passed to the inference backend.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L81)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Latency_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Latency"></a>

### Latency


```csharp
public FishAudioLatency? Latency { get; set; }
```


Latency and quality tradeoff.

**Value:** `FishAudioLatency?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L45)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_MaxNewTokens_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_MaxNewTokens"></a>

### MaxNewTokens


```csharp
public int? MaxNewTokens { get; set; }
```


Maximum audio tokens per chunk.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L69)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_MinChunkLength_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_MinChunkLength"></a>

### MinChunkLength


```csharp
public int? MinChunkLength { get; set; }
```


Minimum characters of a chunk, 0 to 100.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L63)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Mp3Bitrate_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Mp3Bitrate"></a>

### Mp3Bitrate


```csharp
public int? Mp3Bitrate { get; set; }
```


mp3 bitrate in kbps: 64, 128 or 192.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L39)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Normalize_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Normalize"></a>

### Normalize


```csharp
public bool? Normalize { get; set; }
```


Text normalization for English and Chinese.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L66)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_NormalizeLoudness_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_NormalizeLoudness"></a>

### NormalizeLoudness


```csharp
public bool? NormalizeLoudness { get; set; }
```


Loudness normalization of the S2 family.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L51)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_OpusBitrate_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_OpusBitrate"></a>

### OpusBitrate


```csharp
public int? OpusBitrate { get; set; }
```


opus bitrate in bps: -1000 (automatic), 24000, 32000, 48000 or 64000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L42)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ReferenceId_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ReferenceId"></a>

### ReferenceId


```csharp
public IReadOnlyList<string>? ReferenceId { get; set; }
```


Voice model ids. One id is one speaker; several enable multi-speaker dialogue. Wins over the top-level voice.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L33)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_RepetitionPenalty_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_RepetitionPenalty"></a>

### RepetitionPenalty


```csharp
public double? RepetitionPenalty { get; set; }
```


Values above 1 discourage repetition.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L72)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_SampleRate_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; set; }
```


Output sample rate in Hz.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L36)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Temperature_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Expressiveness, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L54)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_TopP_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_TopP"></a>

### TopP


```csharp
public double? TopP { get; set; }
```


Nucleus sampling, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L57)

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Volume_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_Volume"></a>

### Volume


```csharp
public double? Volume { get; set; }
```


Volume offset in dB.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L48)

## Methods

<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_FishAudio_FishAudioSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fishAudio`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioSpeechModelOptions.cs#L84)
