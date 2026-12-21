---
title: "XaiTranscriptionCapabilities"
description: "Transcription capabilities of an xAI model. Maps to TranscriptionCapabilities of xai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiTranscriptionCapabilities"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiTranscriptionCapabilities : TranscriptionCapabilities
```


Transcription capabilities of an xAI model. Maps to `TranscriptionCapabilities` of `xai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TranscriptionCapabilities](/api/Vercel.AI/TranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L133)

## Properties

<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_Diarization_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_Diarization"></a>

### Diarization


```csharp
public ModelCapability Diarization { get; }
```


Whether speaker diarization is supported.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L155)

<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_Multichannel_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_Multichannel"></a>

### Multichannel


```csharp
public ModelCapability Multichannel { get; }
```


Whether multichannel transcription is supported.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L158)

<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_WordTimestamps_"></a>
<a id="Vercel_AI_Xai_XaiTranscriptionCapabilities_WordTimestamps"></a>

### WordTimestamps


```csharp
public ModelCapability WordTimestamps { get; }
```


Whether the result carries word timestamps.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L152)
