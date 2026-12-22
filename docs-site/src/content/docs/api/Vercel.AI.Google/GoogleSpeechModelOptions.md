---
title: "GoogleSpeechModelOptions"
description: "Google speech options. Assign it to ProviderOptions as it is. Maps to GoogleSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Google speech options. Assign it to `ProviderOptions` as it is. Maps to `GoogleSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L69)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L72)

<a id="Vercel_AI_Google_GoogleSpeechModelOptions_MultiSpeakerVoiceConfig_"></a>
<a id="Vercel_AI_Google_GoogleSpeechModelOptions_MultiSpeakerVoiceConfig"></a>

### MultiSpeakerVoiceConfig


```csharp
public GoogleSpeechMultiSpeakerVoiceConfig? MultiSpeakerVoiceConfig { get; set; }
```


Multi-speaker configuration. It overrides the voice.

**Value:** [GoogleSpeechMultiSpeakerVoiceConfig](/api/Vercel.AI.Google/GoogleSpeechMultiSpeakerVoiceConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L81)

<a id="Vercel_AI_Google_GoogleSpeechModelOptions_SpeechMetadata_"></a>
<a id="Vercel_AI_Google_GoogleSpeechModelOptions_SpeechMetadata"></a>

### SpeechMetadata


```csharp
public GoogleSpeechMetadata? SpeechMetadata { get; set; }
```


Turn-level directions for the top-level text, for Gemini 3.8 TTS.

**Value:** [GoogleSpeechMetadata](/api/Vercel.AI.Google/GoogleSpeechMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L75)

<a id="Vercel_AI_Google_GoogleSpeechModelOptions_Turns_"></a>
<a id="Vercel_AI_Google_GoogleSpeechModelOptions_Turns"></a>

### Turns


```csharp
public IReadOnlyList<GoogleSpeechTurn>? Turns { get; set; }
```


Structured transcript for Gemini 3.8 TTS. It replaces the top-level text.

**Value:** [IReadOnlyList&lt;GoogleSpeechTurn&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L78)

## Methods

<a id="Vercel_AI_Google_GoogleSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A speaker or the turns are empty. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechModelOptions.cs#L85)
