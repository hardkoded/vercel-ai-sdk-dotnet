---
title: "InworldSpeechModel"
description: "Inworld speech model. Maps to InworldSpeechModel in inworld-speech-model.ts. Posts to /tts/v1/voice."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldSpeechModel"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldSpeechModel"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldSpeechModel : ISpeechModel
```


Inworld speech model. Maps to `InworldSpeechModel` in `inworld-speech-model.ts`. Posts to `/tts/v1/voice`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L17)

## Constructors

<a id="Vercel_AI_Inworld_InworldSpeechModel__ctor_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel__ctor_Vercel_AI_Inworld_InworldProvider_System_String_System_Func_System_DateTime__"></a>

### `InworldSpeechModel(InworldProvider, string, Func<DateTime>?)`


```csharp
public InworldSpeechModel(InworldProvider provider, string modelId, Func<DateTime>? clock = null)
```


Creates a speech model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L38)

## Properties

<a id="Vercel_AI_Inworld_InworldSpeechModel_ModelId_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L56)

<a id="Vercel_AI_Inworld_InworldSpeechModel_Provider_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L53)

<a id="Vercel_AI_Inworld_InworldSpeechModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L50)

## Methods

<a id="Vercel_AI_Inworld_InworldSpeechModel_Deserialize_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, string?, HttpMessageHandler?)


```csharp
public static InworldSpeechModel Deserialize(SerializedModelOptions serialized, string? apiKey = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_Inworld_InworldSpeechModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `apiKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Base64 API key. Defaults to the `INWORLD_API_KEY` environment variable. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [InworldSpeechModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L76)

<a id="Vercel_AI_Inworld_InworldSpeechModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_DoGenerateAsync_Vercel_AI_Operations_SpeechModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechModelCall, CancellationToken)


```csharp
public Task<SpeechModelResult> DoGenerateAsync(SpeechModelCall call, CancellationToken cancellationToken)
```


Synthesizes speech. [GenerateSpeech](/api/Vercel.AI.Operations/GenerateSpeech/) calls the [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) overload.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L108)

<a id="Vercel_AI_Inworld_InworldSpeechModel_DoGenerateAsync_Vercel_AI_Provider_SpeechCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechCallOptions, CancellationToken)


```csharp
public Task<SpeechResult> DoGenerateAsync(SpeechCallOptions options, CancellationToken cancellationToken)
```


Synthesizes speech with the provider-level call settings.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SpeechCallOptions](/api/Vercel.AI.Provider/SpeechCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L87)

<a id="Vercel_AI_Inworld_InworldSpeechModel_Serialize_"></a>
<a id="Vercel_AI_Inworld_InworldSpeechModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`. The API key and
headers are not part of the serialized config. Pass the key to [Deserialize(SerializedModelOptions, string, HttpMessageHandler)](#Vercel_AI_Inworld_InworldSpeechModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModel.cs#L62)
