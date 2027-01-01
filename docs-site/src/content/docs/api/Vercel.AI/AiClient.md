---
title: "AiClient"
description: "Default IAiClient. String model ids are resolved by the AI Gateway."
editUrl: false
prev: false
next: false
sidebar:
  label: "AiClient"
  hidden: true
---

<a id="Vercel_AI_AiClient"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class AiClient : IAiClient
```


Default [IAiClient](/api/Vercel.AI/IAiClient/). String model ids are resolved by the AI Gateway.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IAiClient](/api/Vercel.AI/IAiClient/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L138)

## Constructors

<a id="Vercel_AI_AiClient__ctor_"></a>
<a id="Vercel_AI_AiClient__ctor_Vercel_AI_Gateway_GatewayProvider_Vercel_AI_IAiTelemetry_"></a>

### AiClient(GatewayProvider, IAiTelemetry?)


```csharp
public AiClient(GatewayProvider gateway, IAiTelemetry? telemetry = null)
```


Creates a client.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `gateway` | [GatewayProvider](/api/Vercel.AI.Gateway/GatewayProvider/) |  |
| `telemetry` | [IAiTelemetry](/api/Vercel.AI/IAiTelemetry/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L144)

## Methods

<a id="Vercel_AI_AiClient_EmbedAsync_"></a>
<a id="Vercel_AI_AiClient_EmbedAsync_Vercel_AI_EmbedOptions_System_Threading_CancellationToken_"></a>

### EmbedAsync(EmbedOptions, CancellationToken)


```csharp
public Task<float[]> EmbedAsync(EmbedOptions options, CancellationToken cancellationToken = default)
```


Embeds one value. Maps to `embed`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [EmbedOptions](/api/Vercel.AI/EmbedOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;float\[\]&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L616)

<a id="Vercel_AI_AiClient_EmbedManyAsync_"></a>
<a id="Vercel_AI_AiClient_EmbedManyAsync_Vercel_AI_EmbedOptions_System_Threading_CancellationToken_"></a>

### EmbedManyAsync(EmbedOptions, CancellationToken)


```csharp
public Task<EmbeddingResult> EmbedManyAsync(EmbedOptions options, CancellationToken cancellationToken = default)
```


Embeds many values. Maps to `embedMany`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [EmbedOptions](/api/Vercel.AI/EmbedOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L631)

<a id="Vercel_AI_AiClient_EvaluateAsync_"></a>
<a id="Vercel_AI_AiClient_EvaluateAsync_Vercel_AI_EvaluateOptions_System_Threading_CancellationToken_"></a>

### EvaluateAsync(EvaluateOptions, CancellationToken)


```csharp
public Task<RubricResult> EvaluateAsync(EvaluateOptions options, CancellationToken cancellationToken = default)
```


Scores a candidate against a rubric. Uses [RubricModel](/api/Vercel.AI/EvaluateOptions/#Vercel_AI_EvaluateOptions_RubricModel) or a language model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [EvaluateOptions](/api/Vercel.AI/EvaluateOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;RubricResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L844)

<a id="Vercel_AI_AiClient_GenerateImageAsync_"></a>
<a id="Vercel_AI_AiClient_GenerateImageAsync_Vercel_AI_GenerateImageOptions_System_Threading_CancellationToken_"></a>

### GenerateImageAsync(GenerateImageOptions, CancellationToken)


```csharp
public Task<GenerateImageResult> GenerateImageAsync(GenerateImageOptions options, CancellationToken cancellationToken = default)
```


Generates images. Maps to `generateImage`: [Count](/api/Vercel.AI/GenerateImageOptions/#Vercel_AI_GenerateImageOptions_Count) is split by the model's
`maxImagesPerCall`, and a call that returns no images is retried unless the model marks it not retryable.
The result is that of [GenerateImageAsync(GenerateImageRequest, CancellationToken)](/api/Vercel.AI.Operations/GenerateImage/#Vercel_AI_Operations_GenerateImage_GenerateImageAsync_Vercel_AI_Operations_GenerateImageRequest_System_Threading_CancellationToken_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateImageOptions](/api/Vercel.AI/GenerateImageOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateImageResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [NoImageGeneratedException](/api/Vercel.AI.Operations/NoImageGeneratedException/) | No call produced an image. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L685)

<a id="Vercel_AI_AiClient_GenerateObjectAsync_"></a>
<a id="Vercel_AI_AiClient_GenerateObjectAsync__1_Vercel_AI_GenerateObject_GenerateObjectOptions___0__System_Threading_CancellationToken_"></a>

### `GenerateObjectAsync<T>(GenerateObjectOptions<T>, CancellationToken)`


```csharp
public Task<GenerateObjectResult<T>> GenerateObjectAsync<T>(GenerateObjectOptions<T> options, CancellationToken cancellationToken = default)
```


Generates a typed object. Maps to the deprecated `generateObject`.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | `GenerateObjectOptions&lt;T&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateObjectResult&lt;T&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L187)

<a id="Vercel_AI_AiClient_GenerateSpeechAsync_"></a>
<a id="Vercel_AI_AiClient_GenerateSpeechAsync_Vercel_AI_GenerateSpeechOptions_System_Threading_CancellationToken_"></a>

### GenerateSpeechAsync(GenerateSpeechOptions, CancellationToken)


```csharp
public Task<SpeechResult> GenerateSpeechAsync(GenerateSpeechOptions options, CancellationToken cancellationToken = default)
```


Generates speech. Maps to `generateSpeech`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateSpeechOptions](/api/Vercel.AI/GenerateSpeechOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L735)

<a id="Vercel_AI_AiClient_GenerateTextAsync_"></a>
<a id="Vercel_AI_AiClient_GenerateTextAsync_Vercel_AI_GenerateTextOptions_System_Threading_CancellationToken_"></a>

### GenerateTextAsync(GenerateTextOptions, CancellationToken)


```csharp
public Task<GenerateTextResult<string>> GenerateTextAsync(GenerateTextOptions options, CancellationToken cancellationToken = default)
```


Generates text and runs tools. Without [Output](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_Output), the output is the text, like the default
`Output.text()`. Maps to `generateText`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateTextOptions](/api/Vercel.AI/GenerateTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateTextResult&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L151)

<a id="Vercel_AI_AiClient_GenerateTextAsync__1_Vercel_AI_GenerateTextOptions_Vercel_AI_OutputSpec___0__System_Threading_CancellationToken_"></a>

### `GenerateTextAsync<TOutput>(GenerateTextOptions, OutputSpec<TOutput>, CancellationToken)`


```csharp
public Task<GenerateTextResult<TOutput>> GenerateTextAsync<TOutput>(GenerateTextOptions options, OutputSpec<TOutput> output, CancellationToken cancellationToken = default)
```


Generates text whose output is typed by `output`. It replaces [Output](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_Output).
Maps to `generateText` with `output`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateTextOptions](/api/Vercel.AI/GenerateTextOptions/) |  |
| `output` | `OutputSpec&lt;TOutput&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GenerateTextResult&lt;TOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L535)

<a id="Vercel_AI_AiClient_GenerateVideoAsync_"></a>
<a id="Vercel_AI_AiClient_GenerateVideoAsync_Vercel_AI_GenerateVideoOptions_System_Threading_CancellationToken_"></a>

### GenerateVideoAsync(GenerateVideoOptions, CancellationToken)


```csharp
public Task<VideoResult> GenerateVideoAsync(GenerateVideoOptions options, CancellationToken cancellationToken = default)
```


Generates video. Maps to `generateVideo`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GenerateVideoOptions](/api/Vercel.AI/GenerateVideoOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L821)

<a id="Vercel_AI_AiClient_RerankAsync_"></a>
<a id="Vercel_AI_AiClient_RerankAsync_Vercel_AI_RerankOptions_System_Threading_CancellationToken_"></a>

### RerankAsync(RerankOptions, CancellationToken)


```csharp
public Task<RerankResult> RerankAsync(RerankOptions options, CancellationToken cancellationToken = default)
```


Reranks documents. Maps to `rerank`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [RerankOptions](/api/Vercel.AI/RerankOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;RerankResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L658)

<a id="Vercel_AI_AiClient_StreamObjectAsync_"></a>
<a id="Vercel_AI_AiClient_StreamObjectAsync__1_Vercel_AI_GenerateObject_StreamObjectOptions___0__System_Threading_CancellationToken_"></a>

### `StreamObjectAsync<T>(StreamObjectOptions<T>, CancellationToken)`


```csharp
public StreamObjectResult<T> StreamObjectAsync<T>(StreamObjectOptions<T> options, CancellationToken cancellationToken = default)
```


Streams a typed object. Maps to the deprecated `streamObject`.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | `StreamObjectOptions&lt;T&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** `StreamObjectResult&lt;T&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L468)

<a id="Vercel_AI_AiClient_StreamTextAsync_"></a>
<a id="Vercel_AI_AiClient_StreamTextAsync_Vercel_AI_StreamTextOptions_System_Threading_CancellationToken_"></a>

### StreamTextAsync(StreamTextOptions, CancellationToken)


```csharp
public StreamTextResult StreamTextAsync(StreamTextOptions options, CancellationToken cancellationToken = default)
```


Streams text and runs tools. Maps to `streamText`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTextResult](/api/Vercel.AI/StreamTextResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L513)

<a id="Vercel_AI_AiClient_StreamTextAsync__1_Vercel_AI_StreamTextOptions_Vercel_AI_OutputSpec___0__System_Threading_CancellationToken_"></a>

### `StreamTextAsync<TOutput>(StreamTextOptions, OutputSpec<TOutput>, CancellationToken)`


```csharp
public StreamTextResult<TOutput> StreamTextAsync<TOutput>(StreamTextOptions options, OutputSpec<TOutput> output, CancellationToken cancellationToken = default)
```


Streams text whose output is typed by `output`. It replaces [Output](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_Output).
Maps to `streamText` with `output`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `output` | `OutputSpec&lt;TOutput&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** `StreamTextResult&lt;TOutput&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L569)

<a id="Vercel_AI_AiClient_StreamTextLowMemoryAsync_"></a>
<a id="Vercel_AI_AiClient_StreamTextLowMemoryAsync_Vercel_AI_StreamTextOptions_System_Threading_CancellationToken_"></a>

### StreamTextLowMemoryAsync(StreamTextOptions, CancellationToken)


```csharp
public StreamTextSingleConsumerResult StreamTextLowMemoryAsync(StreamTextOptions options, CancellationToken cancellationToken = default)
```


Streams text with a single consumer, without replay or final content members. It accepts the same options as
[StreamTextAsync(StreamTextOptions, CancellationToken)](#Vercel_AI_AiClient_StreamTextAsync_Vercel_AI_StreamTextOptions_System_Threading_CancellationToken_). Maps to `streamTextLowMemory`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StreamTextOptions](/api/Vercel.AI/StreamTextOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTextSingleConsumerResult](/api/Vercel.AI/StreamTextSingleConsumerResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L594)

<a id="Vercel_AI_AiClient_TranscribeAsync_"></a>
<a id="Vercel_AI_AiClient_TranscribeAsync_Vercel_AI_TranscribeOptions_System_Threading_CancellationToken_"></a>

### TranscribeAsync(TranscribeOptions, CancellationToken)


```csharp
public Task<TranscriptionResult> TranscribeAsync(TranscribeOptions options, CancellationToken cancellationToken = default)
```


Transcribes audio. Maps to `transcribe`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [TranscribeOptions](/api/Vercel.AI/TranscribeOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L772)

<a id="Vercel_AI_AiClient_TranslateAsync_"></a>
<a id="Vercel_AI_AiClient_TranslateAsync_Vercel_AI_TranslateOptions_System_Threading_CancellationToken_"></a>

### TranslateAsync(TranslateOptions, CancellationToken)


```csharp
public Task<TranscriptionResult> TranslateAsync(TranslateOptions options, CancellationToken cancellationToken = default)
```


Translates speech to text. Maps to `translate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [TranslateOptions](/api/Vercel.AI/TranslateOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L803)

<a id="Vercel_AI_AiClient_UploadFileAsync_"></a>
<a id="Vercel_AI_AiClient_UploadFileAsync_Vercel_AI_Provider_IFileStore_System_String_System_Byte___System_String_System_Threading_CancellationToken_"></a>

### UploadFileAsync(IFileStore, string, byte[], string, CancellationToken)


```csharp
public Task<UploadedFile> UploadFileAsync(IFileStore store, string fileName, byte[] data, string mediaType, CancellationToken cancellationToken = default)
```


Uploads a file through `store`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `store` | [IFileStore](/api/Vercel.AI.Provider/IFileStore/) |  |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadedFile&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L909)

<a id="Vercel_AI_AiClient_UploadSkillAsync_"></a>
<a id="Vercel_AI_AiClient_UploadSkillAsync_Vercel_AI_Operations_UploadSkillRequest_System_Threading_CancellationToken_"></a>

### UploadSkillAsync(UploadSkillRequest, CancellationToken)


```csharp
public Task<UploadSkillResult> UploadSkillAsync(UploadSkillRequest request, CancellationToken cancellationToken = default)
```


Uploads a skill. Calls [UploadSkillAsync(UploadSkillRequest, CancellationToken)](/api/Vercel.AI.Operations/UploadSkill/#Vercel_AI_Operations_UploadSkill_UploadSkillAsync_Vercel_AI_Operations_UploadSkillRequest_System_Threading_CancellationToken_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `request` | [UploadSkillRequest](/api/Vercel.AI.Operations/UploadSkillRequest/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;UploadSkillResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L926)
