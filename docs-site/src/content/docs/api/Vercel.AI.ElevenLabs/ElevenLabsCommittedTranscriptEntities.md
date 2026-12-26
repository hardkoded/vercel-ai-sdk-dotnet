---
title: "ElevenLabsCommittedTranscriptEntities"
description: "The entities of one committed transcript. An entry of committedTranscriptEntities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsCommittedTranscriptEntities"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptEntities"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsCommittedTranscriptEntities
```


The entities of one committed transcript. An entry of `committedTranscriptEntities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L91)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptEntities_Entities_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptEntities_Entities"></a>

### Entities


```csharp
[JsonPropertyName("entities")]
public IReadOnlyList<ElevenLabsTranscriptEntity> Entities { get; set; }
```


The detected entities.

**Value:** [IReadOnlyList&lt;ElevenLabsTranscriptEntity&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L98)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptEntities_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCommittedTranscriptEntities_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The committed text, as ElevenLabs sent it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L94)
