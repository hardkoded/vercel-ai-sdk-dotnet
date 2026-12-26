---
title: "ElevenLabsProvider.ElevenLabsTranscriptionModel"
description: "ElevenLabs batch speech-to-text model."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsProvider.ElevenLabsTranscriptionModel"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsProvider.ElevenLabsTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
```


ElevenLabs batch speech-to-text model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/), [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2486)

## Constructors

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel__ctor_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel__ctor_Vercel_AI_ElevenLabs_ElevenLabsProvider_System_String_"></a>

### ElevenLabsTranscriptionModel(ElevenLabsProvider, string)


```csharp
public ElevenLabsTranscriptionModel(ElevenLabsProvider provider, string modelId)
```


Creates a transcription model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2491)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_CanStream_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_CanStream"></a>

### CanStream


```csharp
public bool CanStream { get; }
```


True when [DoStreamAsync(TranscriptionStreamCall, CancellationToken)](/api/Vercel.AI.Operations/ITranscriptionCaller/#Vercel_AI_Operations_ITranscriptionCaller_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_) is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2507)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_ModelId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2501)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_Provider_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2498)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2504)

## Methods

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoGenerateAsync_Vercel_AI_Operations_TranscriptionModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(TranscriptionModelCall, CancellationToken)


```csharp
public Task<TranscriptionModelResult> DoGenerateAsync(TranscriptionModelCall call, CancellationToken cancellationToken)
```


Transcribes audio.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [TranscriptionModelCall](/api/Vercel.AI.Operations/TranscriptionModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2526)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoStreamAsync_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_"></a>

### DoStreamAsync(TranscriptionStreamCall, CancellationToken)


```csharp
public Task<TranscriptionStreamStart?> DoStreamAsync(TranscriptionStreamCall call, CancellationToken cancellationToken)
```


Starts a stream, or null when streaming is unsupported.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [TranscriptionStreamCall](/api/Vercel.AI.Operations/TranscriptionStreamCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionStreamStart&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2584)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoTranscribeAsync_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_DoTranscribeAsync_Vercel_AI_Provider_AudioInput_System_Threading_CancellationToken_"></a>

### DoTranscribeAsync(AudioInput, CancellationToken)


```csharp
public Task<TranscriptionResult> DoTranscribeAsync(AudioInput audio, CancellationToken cancellationToken)
```


Transcribes audio.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `audio` | [AudioInput](/api/Vercel.AI.Provider/AudioInput/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2515)

<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_TranscribeAsync_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsProvider_ElevenLabsTranscriptionModel_TranscribeAsync_Vercel_AI_Provider_AudioInput_Vercel_AI_ElevenLabs_ElevenLabsTranscriptionRequest_System_Threading_CancellationToken_"></a>

### TranscribeAsync(AudioInput, ElevenLabsTranscriptionRequest?, CancellationToken)


```csharp
public Task<ElevenLabsTranscriptionResult> TranscribeAsync(AudioInput audio, ElevenLabsTranscriptionRequest? request, CancellationToken cancellationToken)
```


Uploads audio to `/v1/speech-to-text` and reads the transcript.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `audio` | [AudioInput](/api/Vercel.AI.Provider/AudioInput/) |  |
| `request` | [ElevenLabsTranscriptionRequest](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionRequest/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ElevenLabsTranscriptionResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsProvider.cs#L2722)
