---
title: "ElevenLabsRedactedTranscript"
description: "The redaction of one committed transcript. An entry of redactedTranscripts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsRedactedTranscript"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsRedactedTranscript"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsRedactedTranscript
```


The redaction of one committed transcript. An entry of `redactedTranscripts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L103)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsRedactedTranscript_RedactedText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRedactedTranscript_RedactedText"></a>

### RedactedText


```csharp
[JsonPropertyName("redacted_text")]
public string RedactedText { get; set; }
```


The text with entities redacted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L110)

<a id="Vercel_AI_ElevenLabs_ElevenLabsRedactedTranscript_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsRedactedTranscript_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The committed text, as ElevenLabs sent it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L106)
