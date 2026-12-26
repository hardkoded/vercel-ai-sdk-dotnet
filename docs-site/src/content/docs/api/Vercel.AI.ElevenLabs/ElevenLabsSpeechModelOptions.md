---
title: "ElevenLabsSpeechModelOptions"
description: "ElevenLabs speech options. Assign it to ProviderOptions as it is. Maps to ElevenLabsSpeechModelOptions of elevenlabs-speech-model-options.ts. Unknown keys of..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsSpeechModelOptions"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsSpeechModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


ElevenLabs speech options. Assign it to `ProviderOptions` as it is. Maps to `ElevenLabsSpeechModelOptions` of
`elevenlabs-speech-model-options.ts`. Unknown keys of a raw dictionary are ignored when validating, like zod.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L333)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ApplyLanguageTextNormalization_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ApplyLanguageTextNormalization"></a>

### ApplyLanguageTextNormalization


```csharp
public bool? ApplyLanguageTextNormalization { get; set; }
```


Whether the text is normalized for its language.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L369)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ApplyTextNormalization_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ApplyTextNormalization"></a>

### ApplyTextNormalization


```csharp
public ElevenLabsTextNormalization? ApplyTextNormalization { get; set; }
```


Whether the text is normalized before it is spoken.

**Value:** `ElevenLabsTextNormalization?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L366)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_CompositionPlan_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_CompositionPlan"></a>

### CompositionPlan


```csharp
public ElevenLabsCompositionPlan? CompositionPlan { get; set; }
```


A composition plan sent in place of the prompt.

**Value:** [ElevenLabsCompositionPlan](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionPlan/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L390)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Dialogue_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Dialogue"></a>

### Dialogue


```csharp
public ElevenLabsDialogueOptions? Dialogue { get; set; }
```


Options for streaming a dialogue between several voices.

**Value:** [ElevenLabsDialogueOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsDialogueOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L378)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_DurationSeconds_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_DurationSeconds"></a>

### DurationSeconds


```csharp
public double? DurationSeconds { get; set; }
```


The duration of a sound effect in seconds, between 0.5 and 30.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L393)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_EnableLogging_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_EnableLogging"></a>

### EnableLogging


```csharp
public bool? EnableLogging { get; set; }
```


Whether ElevenLabs logs the request. Disable it for zero retention.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L372)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Entries_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L336)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ForceInstrumental_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ForceInstrumental"></a>

### ForceInstrumental


```csharp
public bool? ForceInstrumental { get; set; }
```


Whether generated music has no vocals.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L387)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Inputs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Inputs"></a>

### Inputs


```csharp
public IReadOnlyList<ElevenLabsDialogueInput>? Inputs { get; set; }
```


The lines of a dialogue, each with its own voice.

**Value:** [IReadOnlyList&lt;ElevenLabsDialogueInput&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L381)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_LanguageCode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_LanguageCode"></a>

### LanguageCode


```csharp
public string? LanguageCode { get; set; }
```


The language of the text, as an ISO 639-1 code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L342)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Loop_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Loop"></a>

### Loop


```csharp
public bool? Loop { get; set; }
```


Whether a sound effect loops smoothly.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L399)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_MusicLengthMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_MusicLengthMs"></a>

### MusicLengthMs


```csharp
public int? MusicLengthMs { get; set; }
```


The length of generated music in milliseconds, between 3000 and 600000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L384)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_NextRequestIds_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_NextRequestIds"></a>

### NextRequestIds


```csharp
public IReadOnlyList<string>? NextRequestIds { get; set; }
```


Up to three request IDs of the audio that comes after.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L363)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_NextText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_NextText"></a>

### NextText


```csharp
public string? NextText { get; set; }
```


The text that comes after this request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L357)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PreviousRequestIds_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PreviousRequestIds"></a>

### PreviousRequestIds


```csharp
public IReadOnlyList<string>? PreviousRequestIds { get; set; }
```


Up to three request IDs of the audio that came before.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L360)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PreviousText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PreviousText"></a>

### PreviousText


```csharp
public string? PreviousText { get; set; }
```


The text that came before this request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L354)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PromptInfluence_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PromptInfluence"></a>

### PromptInfluence


```csharp
public double? PromptInfluence { get; set; }
```


How closely a sound effect follows the prompt, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L396)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PronunciationDictionaryLocators_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_PronunciationDictionaryLocators"></a>

### PronunciationDictionaryLocators


```csharp
public IReadOnlyList<ElevenLabsPronunciationDictionaryLocator>? PronunciationDictionaryLocators { get; set; }
```


Up to three pronunciation dictionaries to apply.

**Value:** [IReadOnlyList&lt;ElevenLabsPronunciationDictionaryLocator&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L348)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Seed_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Seed"></a>

### Seed


```csharp
public long? Seed { get; set; }
```


The seed for deterministic output, between 0 and 4294967295.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L351)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Streaming_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_Streaming"></a>

### Streaming


```csharp
public ElevenLabsSpeechStreamingOptions? Streaming { get; set; }
```


Options for streaming speech over the WebSocket.

**Value:** [ElevenLabsSpeechStreamingOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechStreamingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L375)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_VoiceSettings_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_VoiceSettings"></a>

### VoiceSettings


```csharp
public ElevenLabsVoiceSettings? VoiceSettings { get; set; }
```


Voice settings of the request.

**Value:** [ElevenLabsVoiceSettings](/api/Vercel.AI.ElevenLabs/ElevenLabsVoiceSettings/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L345)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_WithTimestamps_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_WithTimestamps"></a>

### WithTimestamps


```csharp
public bool? WithTimestamps { get; set; }
```


Returns speech character alignment or music lyric word timestamps.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L339)

## Methods

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `elevenlabs`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | An option has the wrong shape or is out of range. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L403)
