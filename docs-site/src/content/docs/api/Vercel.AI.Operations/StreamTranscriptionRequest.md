---
title: "StreamTranscriptionRequest"
description: "Options for Start(StreamTranscriptionRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "StreamTranscriptionRequest"
  hidden: true
---

<a id="Vercel_AI_Operations_StreamTranscriptionRequest"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class StreamTranscriptionRequest : OperationRequest
```


Options for [Start(StreamTranscriptionRequest, CancellationToken)](/api/Vercel.AI.Operations/StreamTranscription/#Vercel_AI_Operations_StreamTranscription_Start_Vercel_AI_Operations_StreamTranscriptionRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OperationRequest](/api/Vercel.AI.Operations/OperationRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L752)

## Properties

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Audio_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Audio"></a>

### Audio


```csharp
public AudioChunkStream? Audio { get; set; }
```


Audio stream.

**Value:** [AudioChunkStream](/api/Vercel.AI.Operations/AudioChunkStream/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L761)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_IncludeRawChunks_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_IncludeRawChunks"></a>

### IncludeRawChunks


```csharp
public bool? IncludeRawChunks { get; set; }
```


Requests raw provider chunks.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L767)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_InputAudioFormat_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_InputAudioFormat"></a>

### InputAudioFormat


```csharp
public AudioFormat InputAudioFormat { get; set; }
```


Input audio format.

**Value:** [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L764)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Model_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Model"></a>

### Model


```csharp
public ITranscriptionCaller? Model { get; set; }
```


Model instance. Takes precedence over [ModelId](#Vercel_AI_Operations_StreamTranscriptionRequest_ModelId).

**Value:** [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L755)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelId_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Model id resolved through the default provider, or Gateway when none is set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L758)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelWasString_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelWasString"></a>

### ModelWasString


```csharp
public bool ModelWasString { get; set; }
```


True when the model was resolved from [ModelId](#Vercel_AI_Operations_StreamTranscriptionRequest_ModelId).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L770)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Telemetry_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Telemetry"></a>

### Telemetry


```csharp
public TelemetryOptions? Telemetry { get; set; }
```


Telemetry callbacks.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L773)
