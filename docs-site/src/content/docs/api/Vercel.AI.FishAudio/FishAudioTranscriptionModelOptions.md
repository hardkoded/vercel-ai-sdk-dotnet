---
title: "FishAudioTranscriptionModelOptions"
description: "Fish Audio transcription options. Assign it to ProviderOptions as it is. Maps to FishAudioTranscriptionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FishAudioTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.FishAudio](/api/Vercel.AI.FishAudio/)


```csharp
public sealed class FishAudioTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Fish Audio transcription options. Assign it to `ProviderOptions` as it is. Maps to `FishAudioTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioTranscriptionModelOptions.cs#L14)

## Properties

<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioTranscriptionModelOptions.cs#L17)

<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_IgnoreTimestamps_"></a>
<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_IgnoreTimestamps"></a>

### IgnoreTimestamps


```csharp
public bool? IgnoreTimestamps { get; set; }
```


Skips precise timestamps. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioTranscriptionModelOptions.cs#L23)

<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language hint. Auto-detection overrides it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioTranscriptionModelOptions.cs#L20)

## Methods

<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_FishAudio_FishAudioTranscriptionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fishAudio`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioTranscriptionModelOptions.cs#L26)
