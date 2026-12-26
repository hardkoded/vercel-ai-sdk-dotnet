---
title: "DeepgramFeatureUsage"
description: "Usage that Deepgram reports for one audio intelligence feature (metadata.summary_info, topics_info, intents_info, sentiment_info). Counts are copied as Deepg..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramFeatureUsage"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramFeatureUsage
```


Usage that Deepgram reports for one audio intelligence feature (`metadata.summary_info`,
`topics_info`, `intents_info`, `sentiment_info`). Counts are copied as Deepgram reports them; a
count Deepgram does not report as a non-negative integer is left out. Maps to `DeepgramFeatureUsage`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L18)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_InputTokens_"></a>
<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_InputTokens"></a>

### InputTokens


```csharp
public long? InputTokens { get; set; }
```


Input tokens.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L24)

<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_ModelUuid_"></a>
<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_ModelUuid"></a>

### ModelUuid


```csharp
public string? ModelUuid { get; set; }
```


The model that ran the feature.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L21)

<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_OutputTokens_"></a>
<a id="Vercel_AI_Deepgram_DeepgramFeatureUsage_OutputTokens"></a>

### OutputTokens


```csharp
public long? OutputTokens { get; set; }
```


Output tokens.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L27)
