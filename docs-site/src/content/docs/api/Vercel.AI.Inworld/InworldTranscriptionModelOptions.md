---
title: "InworldTranscriptionModelOptions"
description: "Inworld transcription options. Assign it to ProviderOptions as it is. Maps to InworldTranscriptionModelOptions of inworld-transcription-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Inworld transcription options. Assign it to `ProviderOptions` as it is. Maps to
`InworldTranscriptionModelOptions` of `inworld-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L76)

## Properties

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_AudioEncoding_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_AudioEncoding"></a>

### AudioEncoding


```csharp
public InworldAudioEncoding? AudioEncoding { get; set; }
```


Audio encoding sent in `transcribeConfig.audioEncoding`. Defaults to `AUTO_DETECT`. The synchronous
endpoint requires a container format; wrap headerless PCM in a WAV header.

**Value:** `InworldAudioEncoding?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L85)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L79)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_IncludeWordTimestamps_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_IncludeWordTimestamps"></a>

### IncludeWordTimestamps


```csharp
public bool? IncludeWordTimestamps { get; set; }
```


Whether to include per-word timing. Defaults to true in this provider so that segments are populated.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L100)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language hint in ISO 639-1 or BCP-47 format, such as `en` or `en-US`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L88)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_NumberOfChannels_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_NumberOfChannels"></a>

### NumberOfChannels


```csharp
public int? NumberOfChannels { get; set; }
```


Number of audio channels. Optional for container formats that carry it in the header.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L94)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Prompts_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_Prompts"></a>

### Prompts


```csharp
public IReadOnlyList<string>? Prompts { get; set; }
```


Custom vocabulary terms (names, jargon, acronyms) that softly bias recognition, up to 100 per request.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L97)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_SampleRate_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; set; }
```


Sample rate of the audio in Hz. Optional for container formats that carry it in the header.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L91)

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_VoiceProfile_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_VoiceProfile"></a>

### VoiceProfile


```csharp
public InworldVoiceProfileOptions? VoiceProfile { get; set; }
```


Voice profile detection configuration.

**Value:** [InworldVoiceProfileOptions](/api/Vercel.AI.Inworld/InworldVoiceProfileOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L103)

## Methods

<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModelOptions_ToProviderOptions"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModelOptions.cs#L107)
