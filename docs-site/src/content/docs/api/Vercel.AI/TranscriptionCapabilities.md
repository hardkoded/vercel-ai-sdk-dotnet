---
title: "TranscriptionCapabilities"
description: "Upstream ModelCapabilities.transcription. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_TranscriptionCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class TranscriptionCapabilities
```


Upstream `ModelCapabilities.transcription`. Not sealed: a provider derives its own type to expose the extra
fields its catalog declares, and its lookup returns that instance, so a caller reads them with a cast.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [CohereTranscriptionCapabilities](/api/Vercel.AI.Cohere/CohereTranscriptionCapabilities/), [MistralTranscriptionCapabilities](/api/Vercel.AI.Mistral/MistralTranscriptionCapabilities/), [OpenAITranscriptionCapabilities](/api/Vercel.AI.OpenAI/OpenAITranscriptionCapabilities/), [XaiTranscriptionCapabilities](/api/Vercel.AI.Xai/XaiTranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L337)

## Properties

<a id="Vercel_AI_TranscriptionCapabilities_Duration_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_Duration"></a>

### Duration


```csharp
public ModelCapability Duration { get; init; }
```


Upstream `duration`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L346)

<a id="Vercel_AI_TranscriptionCapabilities_Language_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_Language"></a>

### Language


```csharp
public ModelCapability Language { get; init; }
```


Upstream `language`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L352)

<a id="Vercel_AI_TranscriptionCapabilities_Segments_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_Segments"></a>

### Segments


```csharp
public ModelCapability Segments { get; init; }
```


Upstream `segments`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L349)

<a id="Vercel_AI_TranscriptionCapabilities_Streaming_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_Streaming"></a>

### Streaming


```csharp
public ModelCapability Streaming { get; init; }
```


Upstream `streaming`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L343)

<a id="Vercel_AI_TranscriptionCapabilities_StreamingDelay_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_StreamingDelay"></a>

### StreamingDelay


```csharp
public ModelCapability? StreamingDelay { get; init; }
```


Upstream `streamingDelay`. Null when omitted.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L355)

<a id="Vercel_AI_TranscriptionCapabilities_Transcription_"></a>
<a id="Vercel_AI_TranscriptionCapabilities_Transcription"></a>

### Transcription


```csharp
public ModelCapability Transcription { get; init; }
```


Upstream `transcription`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L340)
