---
title: "ElevenLabsCommitStrategy"
description: "When the realtime transcript is committed. Maps to the commitStrategy enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsCommitStrategy"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommitStrategy"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public enum ElevenLabsCommitStrategy
```


When the realtime transcript is committed. Maps to the `commitStrategy` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L37)

## Fields

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommitStrategy_Manual"></a>

### Manual


```csharp
Manual = 0
```


`manual`.

**Value:** [ElevenLabsCommitStrategy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L40)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommitStrategy_TurnPrediction"></a>

### TurnPrediction


```csharp
TurnPrediction = 2
```


`turn_prediction`: the model predicts that the speaker has finished their turn. `scribe_v3_live` only.

**Value:** [ElevenLabsCommitStrategy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L46)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCommitStrategy_Vad"></a>

### Vad


```csharp
Vad = 1
```


`vad`: voice activity detection.

**Value:** [ElevenLabsCommitStrategy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionModelOptions.cs#L43)
