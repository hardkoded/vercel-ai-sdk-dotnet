---
title: "MistralTranscriptionModel"
description: "Mistral speech-to-text model. Maps to MistralTranscriptionModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralTranscriptionModel"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralTranscriptionModel"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralTranscriptionModel : ITranscriptionModel, ITranscriptionCaller
```


Mistral speech-to-text model. Maps to `MistralTranscriptionModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/), [ITranscriptionCaller](/api/Vercel.AI.Operations/ITranscriptionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L17)

## Constructors

<a id="Vercel_AI_Mistral_MistralTranscriptionModel__ctor_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel__ctor_Vercel_AI_Mistral_MistralProvider_System_String_System_Func_System_DateTime__"></a>

### `MistralTranscriptionModel(MistralProvider, string, Func<DateTime>?)`


```csharp
public MistralTranscriptionModel(MistralProvider provider, string modelId, Func<DateTime>? clock = null)
```


Creates a model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [MistralProvider](/api/Vercel.AI.Mistral/MistralProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L23)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel__ctor_Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_System_String_System_Func_System_DateTime__"></a>

### `MistralTranscriptionModel(OpenAICompatibleProvider, string, Func<DateTime>?)`


```csharp
public MistralTranscriptionModel(OpenAICompatibleProvider provider, string modelId, Func<DateTime>? clock = null)
```


Creates a transcription model. `clock` sets the response timestamp and defaults to UTC now. Maps to `_internal.currentDate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L32)

## Properties

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_CanStream_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_CanStream"></a>

### CanStream


```csharp
public bool CanStream { get; }
```


True when [DoStreamAsync(TranscriptionStreamCall, CancellationToken)](/api/Vercel.AI.Operations/ITranscriptionCaller/#Vercel_AI_Operations_ITranscriptionCaller_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_) is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L53)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_ModelId_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L47)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_Provider_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L44)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L50)

## Methods

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoGenerateAsync_Vercel_AI_Operations_TranscriptionModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L97)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoStreamAsync_Vercel_AI_Operations_TranscriptionStreamCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L77)

<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoTranscribeAsync_"></a>
<a id="Vercel_AI_Mistral_MistralTranscriptionModel_DoTranscribeAsync_Vercel_AI_Provider_AudioInput_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralTranscriptionModel.cs#L56)
