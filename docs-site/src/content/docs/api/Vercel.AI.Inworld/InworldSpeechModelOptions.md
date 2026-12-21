---
title: "InworldSpeechModelOptions"
description: "Inworld speech options. Assign it to ProviderOptions as it is. Maps to InworldSpeechModelOptions of inworld-speech-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Inworld speech options. Assign it to `ProviderOptions` as it is. Maps to `InworldSpeechModelOptions` of
`inworld-speech-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L104)

## Properties

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_ApplyTextNormalization_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_ApplyTextNormalization"></a>

### ApplyTextNormalization


```csharp
public InworldTextNormalization? ApplyTextNormalization { get; set; }
```


Automatic text normalization for numbers, dates, times and abbreviations.

**Value:** `InworldTextNormalization?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L125)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_BitRate_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_BitRate"></a>

### BitRate


```csharp
public int? BitRate { get; set; }
```


Bit rate in bits per second for compressed formats (`MP3`, `OGG_OPUS`). Defaults to 128000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L113)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_DeliveryMode_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_DeliveryMode"></a>

### DeliveryMode


```csharp
public InworldDeliveryMode? DeliveryMode { get; set; }
```


How varied the output is. Only supported by `inworld-tts-2`; ignored on other models.

**Value:** `InworldDeliveryMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L116)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_EnableCustomPronunciation_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_EnableCustomPronunciation"></a>

### EnableCustomPronunciation


```csharp
public bool? EnableCustomPronunciation { get; set; }
```


Applies workspace pronunciations saved on the Portal Custom Pronunciations page. Requires `inworld-tts-2`
and a matching language. Do not combine with [PronunciationDictionarySettings](#Vercel_AI_Inworld_InworldSpeechModelOptions_PronunciationDictionarySettings).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L137)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_EnhanceGeneration_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_EnhanceGeneration"></a>

### EnhanceGeneration


```csharp
public bool? EnhanceGeneration { get; set; }
```


Applies denoising to the synthesized audio to reduce background noise and artifacts.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L128)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L107)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_LipsyncConfig_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_LipsyncConfig"></a>

### LipsyncConfig


```csharp
public InworldLipsyncConfig? LipsyncConfig { get; set; }
```


Requests viseme timing for lip-sync in `timestampInfo.lipsyncAlignment`.

**Value:** [InworldLipsyncConfig](/api/Vercel.AI.Inworld/InworldLipsyncConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L146)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_PronunciationDictionarySettings_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_PronunciationDictionarySettings"></a>

### PronunciationDictionarySettings


```csharp
public InworldPronunciationDictionarySettings? PronunciationDictionarySettings { get; set; }
```


Selects saved pronunciation dictionaries in priority order. Requires `inworld-tts-2` and an explicit
language. Do not combine with [EnableCustomPronunciation](#Vercel_AI_Inworld_InworldSpeechModelOptions_EnableCustomPronunciation).

**Value:** [InworldPronunciationDictionarySettings](/api/Vercel.AI.Inworld/InworldPronunciationDictionarySettings/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L143)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_SampleRate_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; set; }
```


Synthesis sample rate in Hz, from 8000 to 48000. Mapped to `audioConfig.sampleRateHertz`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L110)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_SynthesisContext_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_SynthesisContext"></a>

### SynthesisContext


```csharp
public InworldSynthesisContext? SynthesisContext { get; set; }
```


Context from earlier requests in the session and optional reasoning configuration for `inworld-tts-2`.

**Value:** [InworldSynthesisContext](/api/Vercel.AI.Inworld/InworldSynthesisContext/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L131)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_Temperature_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Sampling temperature between 0 and 2 (default 1.0). Ignored on `inworld-tts-2`, use [DeliveryMode](#Vercel_AI_Inworld_InworldSpeechModelOptions_DeliveryMode).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L119)

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_TimestampType_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_TimestampType"></a>

### TimestampType


```csharp
public InworldTimestampType? TimestampType { get; set; }
```


The timestamp alignment metadata returned with the audio.

**Value:** `InworldTimestampType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L122)

## Methods

<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `inworld`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | An option has a value Inworld does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L150)
