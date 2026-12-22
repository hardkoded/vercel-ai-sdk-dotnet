---
title: "MistralSpeechModelOptions"
description: "Mistral speech options. Maps to mistralSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Mistral speech options. Maps to `mistralSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L13)

## Properties

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L16)

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Expressiveness_"></a>
<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Expressiveness"></a>

### Expressiveness


```csharp
public double? Expressiveness { get; init; }
```


How expressive the speech is, from 1 to 5. Supported by Voxtral 3.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L45)

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_PhonemeHints_"></a>
<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_PhonemeHints"></a>

### PhonemeHints


```csharp
public IReadOnlyDictionary<string, IReadOnlyList<string>>? PhonemeHints { get; init; }
```


Pronunciation hints mapping words to lists of IPA phonemes. Supported by Voxtral 3.

**Value:** [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L48)

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_RefAudio_"></a>
<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_RefAudio"></a>

### RefAudio


```csharp
public string? RefAudio { get; init; }
```


Base64-encoded reference audio for one-off voice cloning. It takes precedence over the standard voice option.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L42)

## Methods

<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Parse_"></a>
<a id="Vercel_AI_Mistral_MistralSpeechModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static MistralSpeechModelOptions? Parse(JsonElement providerOptions)
```


Parses `providerOptions.mistral`. Maps to `parseProviderOptions` with the speech schema.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MistralSpeechModelOptions](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong shape or is out of range. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralSpeechModelOptions.cs#L52)
