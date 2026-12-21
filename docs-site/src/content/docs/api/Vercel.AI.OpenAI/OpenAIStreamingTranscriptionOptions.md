---
title: "OpenAIStreamingTranscriptionOptions"
description: "Options for streaming transcription models such as gpt-live-transcribe. Maps to streaming."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIStreamingTranscriptionOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIStreamingTranscriptionOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIStreamingTranscriptionOptions
```


Options for streaming transcription models such as `gpt-live-transcribe`. Maps to `streaming`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L81)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIStreamingTranscriptionOptions_Delay_"></a>
<a id="Vercel_AI_OpenAI_OpenAIStreamingTranscriptionOptions_Delay"></a>

### Delay


```csharp
public OpenAITranscriptionDelay? Delay { get; set; }
```


Latency and accuracy tradeoff for realtime transcription.

**Value:** `OpenAITranscriptionDelay?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L84)

<a id="Vercel_AI_OpenAI_OpenAIStreamingTranscriptionOptions_Include_"></a>
<a id="Vercel_AI_OpenAI_OpenAIStreamingTranscriptionOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<string>? Include { get; set; }
```


Additional fields to include in realtime transcription events.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L87)
