---
title: "CohereTranscriptionModel"
description: "Cohere speech-to-text model, over POST /v2/audio/transcriptions. Maps to CohereTranscriptionModel. Cohere's documented API has no audio URL parameter and no..."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereTranscriptionModel"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereTranscriptionModel"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
```


Cohere speech-to-text model, over `POST /v2/audio/transcriptions`. Maps to `CohereTranscriptionModel`. Cohere's
documented API has no audio URL parameter and no streaming transcription, so neither is implemented.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/), [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L19)

## Constructors

<a id="Vercel_AI_Cohere_CohereTranscriptionModel__ctor_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel__ctor_Vercel_AI_Cohere_CohereProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `CohereTranscriptionModel(CohereProvider, string, Func<DateTimeOffset>?)`


```csharp
public CohereTranscriptionModel(CohereProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates a transcription model. `clock` sets the response timestamp (upstream
`_internal.currentDate`) and defaults to UTC now.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L28)

## Properties

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_CanStream_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_CanStream"></a>

### CanStream


```csharp
public bool CanStream { get; }
```


True when [DoStreamAsync(TranscriptionStreamCall, CancellationToken)](/api/Vercel.AI.Operations/ITranscriptionCaller/#Vercel_AI_Operations_ITranscriptionCaller_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_) is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L49)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_ModelId_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L43)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Provider_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L40)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L46)

## Methods

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Deserialize_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, string?, HttpMessageHandler?)


```csharp
public static CohereTranscriptionModel Deserialize(SerializedModelOptions serialized, string? apiKey = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_Cohere_CohereTranscriptionModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `apiKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | API key. Defaults to the `COHERE_API_KEY` environment variable. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [CohereTranscriptionModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L69)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoGenerateAsync_Vercel_AI_Operations_TranscriptionModelCall_System_Threading_CancellationToken_"></a>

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

Maps to `doGenerate`, https://docs.cohere.com/reference/create-audio-transcription.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L118)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L227)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoTranscribeAsync_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_DoTranscribeAsync_Vercel_AI_Provider_AudioInput_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L96)

<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Serialize_"></a>
<a id="Vercel_AI_Cohere_CohereTranscriptionModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`. The API key and
headers are not part of the serialized config. Pass the key to [Deserialize(SerializedModelOptions, string, HttpMessageHandler)](#Vercel_AI_Cohere_CohereTranscriptionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereTranscriptionModel.cs#L55)
