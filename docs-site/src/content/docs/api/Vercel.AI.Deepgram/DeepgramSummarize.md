---
title: "DeepgramSummarize"
description: "Whether Deepgram summarizes the transcript. Maps to the summarize union 'v2' | false."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramSummarize"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramSummarize"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public enum DeepgramSummarize
```


Whether Deepgram summarizes the transcript. Maps to the `summarize` union `'v2' | false`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L12)

## Fields

<a id="Vercel_AI_Deepgram_DeepgramSummarize_Off"></a>

### Off


```csharp
Off = 1
```


`false`: no summary.

**Value:** [DeepgramSummarize](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L18)

<a id="Vercel_AI_Deepgram_DeepgramSummarize_V2"></a>

### V2


```csharp
V2 = 0
```


`"v2"`: the latest summarization version.

**Value:** [DeepgramSummarize](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionModelOptions.cs#L15)
