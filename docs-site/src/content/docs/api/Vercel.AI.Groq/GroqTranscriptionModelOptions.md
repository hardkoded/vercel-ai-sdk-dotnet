---
title: "GroqTranscriptionModelOptions"
description: "Groq transcription options. Assign it to ProviderOptions as it is. Maps to GroqTranscriptionModelOptions of groq-transcription-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Groq transcription options. Assign it to `ProviderOptions` as it is. Maps to `GroqTranscriptionModelOptions` of
`groq-transcription-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L18)

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language of the input audio, as an ISO-639-1 code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L22)

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Prompt_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; set; }
```


Text to guide the model's style or to continue an earlier segment.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L25)

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_ResponseFormat_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_ResponseFormat"></a>

### ResponseFormat


```csharp
public string? ResponseFormat { get; set; }
```


Response format, such as `json`, `text` or `verbose_json`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L28)

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Temperature_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Sampling temperature between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L31)

<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_TimestampGranularities_"></a>
<a id="Vercel_AI_Groq_GroqTranscriptionModelOptions_TimestampGranularities"></a>

### TimestampGranularities


```csharp
public IReadOnlyList<string>? TimestampGranularities { get; set; }
```


Timestamp granularities, such as `word` or `segment`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqTranscriptionModelOptions.cs#L34)
