---
title: "ElevenLabsCommittedTranscriptLanguage"
description: "The language of one committed transcript. An entry of committedTranscriptsWithTimestamps."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsCommittedTranscriptLanguage"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptLanguage"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsCommittedTranscriptLanguage
```


The language of one committed transcript. An entry of `committedTranscriptsWithTimestamps`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L43)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptLanguage_LanguageCode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptLanguage_LanguageCode"></a>

### LanguageCode


```csharp
[JsonPropertyName("language_code")]
public string? LanguageCode { get; set; }
```


The detected language, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L50)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptLanguage_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptLanguage_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The committed text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L46)
