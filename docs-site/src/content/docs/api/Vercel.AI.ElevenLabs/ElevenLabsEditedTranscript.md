---
title: "ElevenLabsEditedTranscript"
description: "The edit of one committed transcript. An entry of editedTranscripts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsEditedTranscript"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsEditedTranscript"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsEditedTranscript
```


The edit of one committed transcript. An entry of `editedTranscripts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L115)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsEditedTranscript_EditedText_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsEditedTranscript_EditedText"></a>

### EditedText


```csharp
[JsonPropertyName("edited_text")]
public string EditedText { get; set; }
```


The edited text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L122)

<a id="Vercel_AI_ElevenLabs_ElevenLabsEditedTranscript_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsEditedTranscript_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The committed text, as ElevenLabs sent it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L118)
