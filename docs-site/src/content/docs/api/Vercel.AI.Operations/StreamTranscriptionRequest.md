---
title: "StreamTranscriptionRequest"
description: "Options for CancellationToken)."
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
public class StreamTranscriptionRequest : OperationRequest
```


Options for `CancellationToken)`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OperationRequest](/api/Vercel.AI.Operations/OperationRequest/)

**Derived:** [StreamTranscribeRequest](/api/Vercel.AI.Operations/StreamTranscribeRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L753)

## Properties

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Audio_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Audio"></a>

### Audio


```csharp
public AudioChunkStream? Audio { get; set; }
```


Audio stream.

**Value:** [AudioChunkStream](/api/Vercel.AI.Operations/AudioChunkStream/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L762)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_IncludeRawChunks_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_IncludeRawChunks"></a>

### IncludeRawChunks


```csharp
public bool? IncludeRawChunks { get; set; }
```


Requests raw provider chunks.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L768)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_InputAudioFormat_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_InputAudioFormat"></a>

### InputAudioFormat


```csharp
public AudioFormat InputAudioFormat { get; set; }
```


Input audio format.

**Value:** [AudioFormat](/api/Vercel.AI.Operations/AudioFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L765)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Model_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Model"></a>

### Model


```csharp
public ITranscriptionCaller? Model { get; set; }
```


Model instance. Takes precedence over [ModelId](#Vercel_AI_Operations_StreamTranscriptionRequest_ModelId).

**Value:** [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L756)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelId_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Model id resolved through the default provider, or Gateway when none is set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L759)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelWasString_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_ModelWasString"></a>

### ModelWasString


```csharp
public bool ModelWasString { get; set; }
```


True when the model was resolved from [ModelId](#Vercel_AI_Operations_StreamTranscriptionRequest_ModelId).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L771)

<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Telemetry_"></a>
<a id="Vercel_AI_Operations_StreamTranscriptionRequest_Telemetry"></a>

### Telemetry


```csharp
public TelemetryOptions? Telemetry { get; set; }
```


Telemetry callbacks.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L774)
