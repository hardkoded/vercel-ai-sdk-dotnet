---
title: "DeepgramModelCatalog"
description: "Deepgram model catalog. Maps to deepgram-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramModelCatalog"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramModelCatalog"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public static class DeepgramModelCatalog
```


Deepgram model catalog. Maps to `deepgram-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L144)

## Methods

<a id="Vercel_AI_Deepgram_DeepgramModelCatalog_GetDeepgramSpeechModelEntry_"></a>
<a id="Vercel_AI_Deepgram_DeepgramModelCatalog_GetDeepgramSpeechModelEntry_System_String_"></a>

### GetDeepgramSpeechModelEntry(string)


```csharp
public static DeepgramSpeechCapabilities GetDeepgramSpeechModelEntry(string modelId)
```


Returns the request configuration of a speech model id. Maps to `getDeepgramSpeechModelEntry`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [DeepgramSpeechCapabilities](/api/Vercel.AI.Deepgram/DeepgramSpeechCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L189)

<a id="Vercel_AI_Deepgram_DeepgramModelCatalog_GetDeepgramTranscriptionModelEntry_"></a>
<a id="Vercel_AI_Deepgram_DeepgramModelCatalog_GetDeepgramTranscriptionModelEntry_System_String_"></a>

### GetDeepgramTranscriptionModelEntry(string)


```csharp
public static DeepgramTranscriptionCapabilities GetDeepgramTranscriptionModelEntry(string modelId)
```


Returns the capabilities of a transcription model id. Maps to `getDeepgramTranscriptionModelEntry`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [DeepgramTranscriptionCapabilities](/api/Vercel.AI.Deepgram/DeepgramTranscriptionCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCatalog.cs#L218)
