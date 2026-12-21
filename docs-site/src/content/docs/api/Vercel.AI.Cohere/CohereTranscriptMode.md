---
title: "CohereTranscriptMode"
description: "Whether the transcript keeps disfluencies. Maps to the transcriptMode enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereTranscriptMode"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereTranscriptMode"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public enum CohereTranscriptMode
```


Whether the transcript keeps disfluencies. Maps to the `transcriptMode` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L15)

## Fields

<a id="Vercel_AI_Cohere_CohereTranscriptMode_Clean"></a>

### Clean


```csharp
Clean = 1
```


`clean`: removes disfluencies such as filler words and repetitions.

**Value:** [CohereTranscriptMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L21)

<a id="Vercel_AI_Cohere_CohereTranscriptMode_Verbatim"></a>

### Verbatim


```csharp
Verbatim = 0
```


`verbatim`: the transcript as spoken.

**Value:** [CohereTranscriptMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModelOptions.cs#L18)
