---
title: "AzureTranscriptionWord"
description: "A word of a transcribed phrase. Maps to words items of AzureTranscriptionProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureTranscriptionWord"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureTranscriptionWord"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureTranscriptionWord
```


A word of a transcribed phrase. Maps to `words` items of `AzureTranscriptionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L10)

## Properties

<a id="Vercel_AI_Azure_AzureTranscriptionWord_DurationMilliseconds_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionWord_DurationMilliseconds"></a>

### DurationMilliseconds


```csharp
public double? DurationMilliseconds { get; set; }
```


Length of the word in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L19)

<a id="Vercel_AI_Azure_AzureTranscriptionWord_OffsetMilliseconds_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionWord_OffsetMilliseconds"></a>

### OffsetMilliseconds


```csharp
public double? OffsetMilliseconds { get; set; }
```


Start of the word in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L16)

<a id="Vercel_AI_Azure_AzureTranscriptionWord_Text_"></a>
<a id="Vercel_AI_Azure_AzureTranscriptionWord_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The word.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureTranscriptionProviderMetadata.cs#L13)
