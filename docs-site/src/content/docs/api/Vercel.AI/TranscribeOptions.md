---
title: "TranscribeOptions"
description: "Transcription options."
editUrl: false
prev: false
next: false
sidebar:
  label: "TranscribeOptions"
  hidden: true
---

<a id="Vercel_AI_TranscribeOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class TranscribeOptions
```


Transcription options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1073)

## Properties

<a id="Vercel_AI_TranscribeOptions_Audio_"></a>
<a id="Vercel_AI_TranscribeOptions_Audio"></a>

### Audio


```csharp
public AudioInput Audio { get; set; }
```


Audio.

**Value:** [AudioInput](/api/Vercel.AI.Provider/AudioInput/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1082)

<a id="Vercel_AI_TranscribeOptions_MaxRetries_"></a>
<a id="Vercel_AI_TranscribeOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum number of retries. Set to 0 to disable retries. The default is 2. Maps to `maxRetries`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1087)

<a id="Vercel_AI_TranscribeOptions_Model_"></a>
<a id="Vercel_AI_TranscribeOptions_Model"></a>

### Model


```csharp
public ITranscriptionModel? Model { get; set; }
```


Transcription model.

**Value:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1076)

<a id="Vercel_AI_TranscribeOptions_ModelId_"></a>
<a id="Vercel_AI_TranscribeOptions_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Gateway transcription model id. Used when [Model](#Vercel_AI_TranscribeOptions_Model) is not set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1079)
