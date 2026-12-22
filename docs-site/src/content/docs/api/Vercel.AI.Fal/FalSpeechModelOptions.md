---
title: "FalSpeechModelOptions"
description: "fal speech options. Assign it to ProviderOptions as it is. Maps to FalSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FalSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fal_FalSpeechModelOptions"></a>

Namespace: [Vercel.AI.Fal](/api/Vercel.AI.Fal/)


```csharp
public sealed class FalSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


fal speech options. Assign it to `ProviderOptions` as it is. Maps to `FalSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L140)

## Properties

<a id="Vercel_AI_Fal_FalSpeechModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L158)

<a id="Vercel_AI_Fal_FalSpeechModelOptions_AudioSetting_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_AudioSetting"></a>

### AudioSetting


```csharp
public IReadOnlyDictionary<string, JsonElement>? AudioSetting { get; set; }
```


Audio settings.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L149)

<a id="Vercel_AI_Fal_FalSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L143)

<a id="Vercel_AI_Fal_FalSpeechModelOptions_LanguageBoost_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_LanguageBoost"></a>

### LanguageBoost


```csharp
public FalLanguageBoost? LanguageBoost { get; set; }
```


Language to boost.

**Value:** `FalLanguageBoost?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L152)

<a id="Vercel_AI_Fal_FalSpeechModelOptions_PronunciationDict_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_PronunciationDict"></a>

### PronunciationDict


```csharp
public IReadOnlyDictionary<string, string>? PronunciationDict { get; set; }
```


Pronunciations by phrase.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L155)

<a id="Vercel_AI_Fal_FalSpeechModelOptions_VoiceSetting_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_VoiceSetting"></a>

### VoiceSetting


```csharp
public FalVoiceSettingOptions? VoiceSetting { get; set; }
```


Voice settings.

**Value:** [FalVoiceSettingOptions](/api/Vercel.AI.Fal/FalVoiceSettingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L146)

## Methods

<a id="Vercel_AI_Fal_FalSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fal_FalSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fal`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalSpeechModelOptions.cs#L161)
