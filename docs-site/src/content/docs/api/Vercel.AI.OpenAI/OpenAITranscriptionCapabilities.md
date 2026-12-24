---
title: "OpenAITranscriptionCapabilities"
description: "Transcription capabilities of an OpenAI model. Maps to OpenAITranscriptionCapabilities of openai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAITranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAITranscriptionCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAITranscriptionCapabilities : TranscriptionCapabilities
```


Transcription capabilities of an OpenAI model. Maps to `OpenAITranscriptionCapabilities` of
`openai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L118)

## Properties

<a id="Vercel_AI_OpenAI_OpenAITranscriptionCapabilities_StreamingKeywords_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionCapabilities_StreamingKeywords"></a>

### StreamingKeywords


```csharp
public ModelCapability StreamingKeywords { get; init; }
```


Maps to `streamingKeywords`: the realtime session accepts `keywords`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L121)

<a id="Vercel_AI_OpenAI_OpenAITranscriptionCapabilities_StreamingPrompt_"></a>
<a id="Vercel_AI_OpenAI_OpenAITranscriptionCapabilities_StreamingPrompt"></a>

### StreamingPrompt


```csharp
public ModelCapability StreamingPrompt { get; init; }
```


Maps to `streamingPrompt`: the realtime session accepts a `prompt`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L124)
