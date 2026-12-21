---
title: "AzureTranscriptionModelOptions"
description: "The azure provider options of a transcription call, such as microsoft/mai-transcribe-2.5 through AI Gateway or the Azure provider. Assign it to ProviderOptio..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureTranscriptionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureTranscriptionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `azure` provider options of a transcription call, such as `microsoft/mai-transcribe-2.5` through AI
Gateway or the Azure provider. Assign it to `ProviderOptions` as it is. Maps to
`AzureTranscriptionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L139)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Api_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Api"></a>

### Api


```csharp
public AzureTranscriptionApi? Api { get; set; }
```


API to use. Defaults to Speech for MAI-Transcribe models, MAI for MAI-Transcribe-2-Streaming, and OpenAI otherwise.

**Value:** `AzureTranscriptionApi?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L147)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Diarization_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Diarization"></a>

### Diarization


```csharp
public AzureTranscriptionDiarization? Diarization { get; set; }
```


Speaker diarization. Speaker IDs are available in provider metadata.

**Value:** [AzureTranscriptionDiarization](/api/Vercel.AI.Azure/AzureTranscriptionDiarization/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L162)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Entries_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L142)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language hint for streaming transcription, for example `en`. Omit for automatic language detection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L150)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Locales_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Locales"></a>

### Locales


```csharp
public IReadOnlyList<string>? Locales { get; set; }
```


Forces a single language, for example `["en"]`. Exactly one code.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L159)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_PhraseList_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_PhraseList"></a>

### PhraseList


```csharp
public AzureTranscriptionPhraseList? PhraseList { get; set; }
```


Keyword biasing for names and domain terminology.

**Value:** [AzureTranscriptionPhraseList](/api/Vercel.AI.Azure/AzureTranscriptionPhraseList/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L165)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Timestamps_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Timestamps"></a>

### Timestamps


```csharp
public AzureTranscriptionTimestamps? Timestamps { get; set; }
```


Timing granularity. Defaults to `segment` (Azure's own default is `none`).

**Value:** `AzureTranscriptionTimestamps?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L153)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_TranscribeStyle_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_TranscribeStyle"></a>

### TranscribeStyle


```csharp
public AzureTranscriptionStyle? TranscribeStyle { get; set; }
```


`verbatim` keeps fillers and false starts, `clean` removes them. Azure defaults to `verbatim`.

**Value:** `AzureTranscriptionStyle?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L156)

## Methods

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "azure")
```


Validates the options and returns them under `providerOptionsName` (`azure` by default).
Options that are not set are omitted.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L172)
