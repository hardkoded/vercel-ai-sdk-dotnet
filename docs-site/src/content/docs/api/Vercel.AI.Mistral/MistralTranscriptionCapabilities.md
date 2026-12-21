---
title: "MistralTranscriptionCapabilities"
description: "Transcription capabilities of a Mistral model. Maps to the catalog's TranscriptionCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralTranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralTranscriptionCapabilities : TranscriptionCapabilities
```


Transcription capabilities of a Mistral model. Maps to the catalog's `TranscriptionCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L119)

## Properties

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_ContextBias_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_ContextBias"></a>

### ContextBias


```csharp
public ModelCapability ContextBias { get; init; }
```


Upstream `contextBias`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L131)

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_Diarization_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_Diarization"></a>

### Diarization


```csharp
public ModelCapability Diarization { get; init; }
```


Upstream `diarization`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L128)

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_LanguageWithTimestamps_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_LanguageWithTimestamps"></a>

### LanguageWithTimestamps


```csharp
public bool LanguageWithTimestamps { get; init; }
```


Whether a pinned language can be combined with timestamps.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L122)

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_TimestampGranularities_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_TimestampGranularities"></a>

### TimestampGranularities


```csharp
public IReadOnlyList<string>? TimestampGranularities { get; init; }
```


Upstream `timestampGranularities`: the granularities verified by the audit. Null when not declared.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L134)

<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_Timestamps_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionCapabilities_Timestamps"></a>

### Timestamps


```csharp
public ModelCapability Timestamps { get; init; }
```


Upstream `timestamps`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L125)
