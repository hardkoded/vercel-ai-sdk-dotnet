---
title: "DeepgramSpeechModelOptions"
description: "Deepgram speech options. Assign it to ProviderOptions as it is. Maps to DeepgramSpeechModelOptions of deepgram-speech-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Deepgram speech options. Assign it to `ProviderOptions` as it is. Maps to `DeepgramSpeechModelOptions` of
`deepgram-speech-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L27)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_BitRate_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_BitRate"></a>

### BitRate


```csharp
public string? BitRate { get; set; }
```


Bit rate of the audio in bits per second, as a number or a predefined value such as `32000`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L33)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Callback_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Callback"></a>

### Callback


```csharp
public string? Callback { get; set; }
```


URL to which Deepgram would deliver the audio asynchronously. Deprecated upstream: speech generation does not support it and rejects it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L47)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_CallbackMethod_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_CallbackMethod"></a>

### CallbackMethod


```csharp
public DeepgramCallbackMethod? CallbackMethod { get; set; }
```


HTTP method of the callback request. Deprecated upstream: it is ignored with a warning.

**Value:** `DeepgramCallbackMethod?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L50)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Container_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Container"></a>

### Container


```csharp
public string? Container { get; set; }
```


Container format for the output audio, such as `wav`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L36)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Encoding_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Encoding"></a>

### Encoding


```csharp
public string? Encoding { get; set; }
```


Encoding of the audio output, such as `linear16`, `mulaw` or `alaw`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L39)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L30)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Expressivity_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Expressivity"></a>

### Expressivity


```csharp
public int? Expressivity { get; set; }
```


Flux TTS only (beta): delivery register from -2 (calm) to 2 (animated). Defaults to 0.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L53)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_MipOptOut_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_MipOptOut"></a>

### MipOptOut


```csharp
public bool? MipOptOut { get; set; }
```


Opts out requests from the Deepgram Model Improvement Program.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L56)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_SampleRate_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_SampleRate"></a>

### SampleRate


```csharp
public double? SampleRate { get; set; }
```


Sample rate of the output audio in Hz.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L42)

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Tag_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_Tag"></a>

### Tag


```csharp
public IReadOnlyList<string>? Tag { get; set; }
```


Labels the requests for identification during usage reporting.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L59)

## Methods

<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `deepgram`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value Deepgram does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramSpeechModelOptions.cs#L63)
