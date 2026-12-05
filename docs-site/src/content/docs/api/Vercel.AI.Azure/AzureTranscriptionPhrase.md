---
title: "AzureTranscriptionPhrase"
description: "A transcribed phrase. Maps to phrases items of AzureTranscriptionProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureTranscriptionPhrase"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureTranscriptionPhrase
```


A transcribed phrase. Maps to `phrases` items of `AzureTranscriptionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L23)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Confidence_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Confidence"></a>

### Confidence


```csharp
public double? Confidence { get; set; }
```


Recognition confidence.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L41)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_DurationMilliseconds_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_DurationMilliseconds"></a>

### DurationMilliseconds


```csharp
public double? DurationMilliseconds { get; set; }
```


Length of the phrase in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L32)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Locale_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Locale"></a>

### Locale


```csharp
public string? Locale { get; set; }
```


Locale of the phrase, for example `en-US`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L35)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_OffsetMilliseconds_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_OffsetMilliseconds"></a>

### OffsetMilliseconds


```csharp
public double? OffsetMilliseconds { get; set; }
```


Start of the phrase in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L29)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Speaker_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Speaker"></a>

### Speaker


```csharp
public double? Speaker { get; set; }
```


Speaker ID, when diarization is enabled.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L38)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Text_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The phrase text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L26)

<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Words_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionPhrase_Words"></a>

### Words


```csharp
public IReadOnlyList<AzureTranscriptionWord>? Words { get; set; }
```


Word timing, when requested with `timestamps: word`.

**Value:** [IReadOnlyList&lt;AzureTranscriptionWord&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L44)
