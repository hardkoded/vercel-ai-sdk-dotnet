---
title: "CartesiaSpeechModelOptions"
description: "Cartesia speech options. Assign it to ProviderOptions as it is. Maps to CartesiaSpeechModelOptions of cartesia-speech-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cartesia speech options. Assign it to `ProviderOptions` as it is. Maps to `CartesiaSpeechModelOptions` of
`cartesia-speech-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L222)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_BitRate_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_BitRate"></a>

### BitRate


```csharp
public int? BitRate { get; set; }
```


Bit rate of mp3 output in bits per second: 32000, 64000, 96000, 128000 or 192000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L241)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Container_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Container"></a>

### Container


```csharp
public CartesiaSpeechContainer? Container { get; set; }
```


Container format of the output audio.

**Value:** `CartesiaSpeechContainer?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L232)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Emotion_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Emotion"></a>

### Emotion


```csharp
public CartesiaSpeechEmotion? Emotion { get; set; }
```


Emotion of the generated speech. Beta, works best with English. Sonic 3 and newer.

**Value:** `CartesiaSpeechEmotion?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L250)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Encoding_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Encoding"></a>

### Encoding


```csharp
public CartesiaSpeechEncoding? Encoding { get; set; }
```


Encoding of the audio output.

**Value:** `CartesiaSpeechEncoding?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L235)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L229)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Language_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


The language to generate speech in, as an ISO 639-1 code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L253)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Locale_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Locale"></a>

### Locale


```csharp
public string? Locale { get; set; }
```


The regional locale code to generate speech in, such as `en-GB`. Sonic 3.6 and later.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L256)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Normalization_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Normalization"></a>

### Normalization


```csharp
public string? Normalization { get; set; }
```


Controls text normalization: `auto`, `off`, or a language or locale code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L259)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_PronunciationDictionaryId_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_PronunciationDictionaryId"></a>

### PronunciationDictionaryId


```csharp
public string? PronunciationDictionaryId { get; set; }
```


ID of a pronunciation dictionary created with the Cartesia API. Sonic 3 and newer.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L262)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_SampleRate_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; set; }
```


Sample rate of the output audio in Hz: 8000, 16000, 22050, 24000, 44100 or 48000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L238)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Speed_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Speed"></a>

### Speed


```csharp
public double? Speed { get; set; }
```


The speed of the generated speech, between 0.6 and 1.5.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L244)

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Volume_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_Volume"></a>

### Volume


```csharp
public double? Volume { get; set; }
```


The volume of the generated speech, between 0.5 and 2. Sonic 3 and newer.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L247)

## Methods

<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cartesia_CartesiaSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `cartesia`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Cartesia does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaSpeechModelOptions.cs#L266)
