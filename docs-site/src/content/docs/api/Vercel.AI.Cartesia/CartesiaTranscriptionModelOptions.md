---
title: "CartesiaTranscriptionModelOptions"
description: "Cartesia transcription options. Assign it to ProviderOptions as it is. Maps to CartesiaTranscriptionModelOptions of cartesia-transcription-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cartesia transcription options. Assign it to `ProviderOptions` as it is. Maps to
`CartesiaTranscriptionModelOptions` of `cartesia-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L108)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L111)

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


The language of the audio, as an ISO 639-1 code. Defaults to English.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L114)

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Streaming_"></a>
<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_Streaming"></a>

### Streaming


```csharp
public CartesiaStreamingTranscriptionOptions? Streaming { get; set; }
```


Options for realtime Ink 2 transcription over WebSocket.

**Value:** [CartesiaStreamingTranscriptionOptions](/api/Vercel.AI.Cartesia/CartesiaStreamingTranscriptionOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L120)

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_TimestampGranularities_"></a>
<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_TimestampGranularities"></a>

### TimestampGranularities


```csharp
public IReadOnlyList<CartesiaTimestampGranularity>? TimestampGranularities { get; set; }
```


The timestamp granularities to populate. Currently only `word` is supported.

**Value:** [IReadOnlyList&lt;CartesiaTimestampGranularity&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L117)

## Methods

<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cartesia_CartesiaTranscriptionModelOptions_ToProviderOptions"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaTranscriptionModelOptions.cs#L124)
