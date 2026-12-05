---
title: "AzureTranscriptionModelOptions"
description: "The azure provider options of a transcription call, such as microsoft/mai-transcribe-2.5 through AI Gateway or the Azure provider. Maps to AzureTranscription..."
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
public sealed class AzureTranscriptionModelOptions
```


The `azure` provider options of a transcription call, such as `microsoft/mai-transcribe-2.5` through AI
Gateway or the Azure provider. Maps to `AzureTranscriptionModelOptions`. Raw JSON provider options keep working
for keys this type does not cover.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L138)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Api_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Api"></a>

### Api


```csharp
public AzureTranscriptionApi? Api { get; set; }
```


API to use. Defaults to Speech for MAI-Transcribe models, MAI for MAI-Transcribe-2-Streaming, and OpenAI otherwise.

**Value:** `AzureTranscriptionApi?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L143)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Diarization_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Diarization"></a>

### Diarization


```csharp
public AzureTranscriptionDiarization? Diarization { get; set; }
```


Speaker diarization. Speaker IDs are available in provider metadata.

**Value:** [AzureTranscriptionDiarization](/api/Vercel.AI.Azure/AzureTranscriptionDiarization/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L158)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Language_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


Language hint for streaming transcription, for example `en`. Omit for automatic language detection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L146)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Locales_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Locales"></a>

### Locales


```csharp
public IReadOnlyList<string>? Locales { get; set; }
```


Forces a single language, for example `["en"]`. Exactly one code.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L155)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_PhraseList_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_PhraseList"></a>

### PhraseList


```csharp
public AzureTranscriptionPhraseList? PhraseList { get; set; }
```


Keyword biasing for names and domain terminology.

**Value:** [AzureTranscriptionPhraseList](/api/Vercel.AI.Azure/AzureTranscriptionPhraseList/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L161)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Timestamps_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_Timestamps"></a>

### Timestamps


```csharp
public AzureTranscriptionTimestamps? Timestamps { get; set; }
```


Timing granularity. Defaults to `segment` (Azure's own default is `none`).

**Value:** `AzureTranscriptionTimestamps?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L149)

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_TranscribeStyle_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_TranscribeStyle"></a>

### TranscribeStyle


```csharp
public AzureTranscriptionStyle? TranscribeStyle { get; set; }
```


`verbatim` keeps fillers and false starts, `clean` removes them. Azure defaults to `verbatim`.

**Value:** `AzureTranscriptionStyle?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L152)

## Methods

<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionModelOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public JsonElement ToProviderOptions(string providerOptionsName = "azure")
```


Validates the options and returns them as call provider options under &lt;code class="paramref"&gt;providerOptionsName&lt;/code&gt;
(`azure` by default), ready for `TranscribeRequest.ProviderOptions`. .NET-only.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionModelOptions.cs#L168)
