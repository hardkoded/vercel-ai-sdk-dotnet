---
title: "CohereTranscriptionCapabilities"
description: "Transcription capabilities of a Cohere model. Upstream TranscriptionCapabilities of cohere-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereTranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereTranscriptionCapabilities : TranscriptionCapabilities
```


Transcription capabilities of a Cohere model. Upstream `TranscriptionCapabilities` of `cohere-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L86)

## Properties

<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_CleanTranscripts_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_CleanTranscripts"></a>

### CleanTranscripts


```csharp
public ModelCapability CleanTranscripts { get; init; }
```


Upstream `cleanTranscripts`: removes disfluencies when `transcriptMode` is `clean`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L95)

<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_LanguageDetection_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_LanguageDetection"></a>

### LanguageDetection


```csharp
public ModelCapability LanguageDetection { get; init; }
```


Upstream `languageDetection`: detects the spoken language when `language` is `auto`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L89)

<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_WordTimestamps_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionCapabilities_WordTimestamps"></a>

### WordTimestamps


```csharp
public ModelCapability WordTimestamps { get; init; }
```


Upstream `wordTimestamps`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCatalog.cs#L92)
