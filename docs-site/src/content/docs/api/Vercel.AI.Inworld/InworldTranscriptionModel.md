---
title: "InworldTranscriptionModel"
description: "Inworld transcription model. Maps to InworldTranscriptionModel in inworld-transcription-model.ts. Posts JSON to /stt/v1/transcribe."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldTranscriptionModel"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldTranscriptionModel"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
```


Inworld transcription model. Maps to `InworldTranscriptionModel` in `inworld-transcription-model.ts`. Posts JSON to `/stt/v1/transcribe`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/), [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L15)

## Constructors

<a id="Vercel_AI_Inworld_InworldTranscriptionModel__ctor_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel__ctor_Vercel_AI_Inworld_InworldProvider_System_String_System_Func_System_DateTime__"></a>

### `InworldTranscriptionModel(InworldProvider, string, Func<DateTime>?)`


```csharp
public InworldTranscriptionModel(InworldProvider provider, string modelId, Func<DateTime>? clock = null)
```


Creates a transcription model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L21)

## Properties

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_CanStream_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_CanStream"></a>

### CanStream


```csharp
public bool CanStream { get; }
```


True when [DoStreamAsync(TranscriptionStreamCall, CancellationToken)](/api/Vercel.AI.Operations/ITranscriptionCaller/#Vercel_AI_Operations_ITranscriptionCaller_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_) is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L42)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_ModelId_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L39)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Provider_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L36)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L33)

## Methods

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Deserialize_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, string?, HttpMessageHandler?)


```csharp
public static InworldTranscriptionModel Deserialize(SerializedModelOptions serialized, string? apiKey = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_Inworld_InworldTranscriptionModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `apiKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Base64 API key. Defaults to the `INWORLD_API_KEY` environment variable. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [InworldTranscriptionModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L62)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoGenerateAsync_Vercel_AI_Operations_TranscriptionModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L100)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L183)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoTranscribeAsync_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_DoTranscribeAsync_Vercel_AI_Provider_AudioInput_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L78)

<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Serialize_"></a>
<a id="Vercel_AI_Inworld_InworldTranscriptionModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`. The API key and
headers are not part of the serialized config. Pass the key to [Deserialize(SerializedModelOptions, string, HttpMessageHandler)](#Vercel_AI_Inworld_InworldTranscriptionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldTranscriptionModel.cs#L48)
