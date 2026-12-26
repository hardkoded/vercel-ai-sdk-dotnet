---
title: "HeyGenVideoModel"
description: "HeyGen video model. DoStartAsync(VideoModelCall, CancellationToken) submits a job and DoStatusAsync(VideoModelCall, CancellationToken) reads it. The operatio..."
editUrl: false
prev: false
next: false
sidebar:
  label: "HeyGenVideoModel"
  hidden: true
---

<a id="Vercel_AI_HeyGen_HeyGenVideoModel"></a>

Namespace: [Vercel.AI.HeyGen](/api/Vercel.AI.HeyGen/)


```csharp
public sealed class HeyGenVideoModel : IVideoModel
```


HeyGen video model. [DoStartAsync(VideoModelCall, CancellationToken)](#Vercel_AI_HeyGen_HeyGenVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) submits a job and [DoStatusAsync(VideoModelCall, CancellationToken)](#Vercel_AI_HeyGen_HeyGenVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) reads it.
The operation is a JSON object with `videoId`, `mode` and `resolution`.
The result is the signed video URL. The bytes are not downloaded.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L19)

## Constructors

<a id="Vercel_AI_HeyGen_HeyGenVideoModel__ctor_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel__ctor_Vercel_AI_HeyGen_HeyGenProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `HeyGenVideoModel(HeyGenProvider, string, Func<DateTimeOffset>?)`


```csharp
public HeyGenVideoModel(HeyGenProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates a model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [HeyGenProvider](/api/Vercel.AI.HeyGen/HeyGenProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L63)

## Properties

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanGenerate_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanGenerate"></a>

### CanGenerate


```csharp
public bool CanGenerate { get; }
```


True when `doGenerate` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L165)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanStart_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanStart"></a>

### CanStart


```csharp
public bool CanStart { get; }
```


True when `doStart` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L168)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanStatus_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanStatus"></a>

### CanStatus


```csharp
public bool CanStatus { get; }
```


True when `doStatus` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L171)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanWebhook_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_CanWebhook"></a>

### CanWebhook


```csharp
public bool CanWebhook { get; }
```


False. HeyGen is polled.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L174)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_MaxVideosPerCall_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_MaxVideosPerCall"></a>

### MaxVideosPerCall


```csharp
public int? MaxVideosPerCall { get; }
```


HeyGen creates one video per call.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L162)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_ModelId_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L159)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Provider_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L156)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_SpecificationVersion_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `v4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L153)

## Methods

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Deserialize_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, HttpMessageHandler?)


```csharp
public static HeyGenVideoModel Deserialize(SerializedModelOptions options, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_HeyGen_HeyGenVideoModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [HeyGenVideoModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L101)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoGenerateAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(VideoModelCall, CancellationToken)


```csharp
public Task<VideoModelResult> DoGenerateAsync(VideoModelCall call, CancellationToken cancellationToken)
```


Generates videos in one call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [VideoModelCall](/api/Vercel.AI.Operations/VideoModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L204)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoGenerateAsync_Vercel_AI_Provider_VideoCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(VideoCallOptions, CancellationToken)


```csharp
public Task<VideoResult> DoGenerateAsync(VideoCallOptions options, CancellationToken cancellationToken)
```


Starts a job and polls it until the video is ready.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VideoCallOptions](/api/Vercel.AI.Provider/VideoCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L183)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoStartAsync_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

### DoStartAsync(VideoModelCall, CancellationToken)


```csharp
public Task<VideoStartResult> DoStartAsync(VideoModelCall call, CancellationToken cancellationToken)
```


Starts an asynchronous generation.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [VideoModelCall](/api/Vercel.AI.Operations/VideoModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoStartResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L222)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoStatusAsync_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

### DoStatusAsync(VideoModelCall, CancellationToken)


```csharp
public Task<VideoStatusResult> DoStatusAsync(VideoModelCall call, CancellationToken cancellationToken)
```


Reads operation status.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [VideoModelCall](/api/Vercel.AI.Operations/VideoModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoStatusResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L274)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_HandleWebhookAsync_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_HandleWebhookAsync_System_Func_System_Threading_Tasks_Task_Vercel_AI_Operations_VideoWebhook___System_Threading_CancellationToken_"></a>

### `HandleWebhookAsync(Func<Task<VideoWebhook>>, CancellationToken)`


```csharp
public Task<VideoWebhook> HandleWebhookAsync(Func<Task<VideoWebhook>> webhook, CancellationToken cancellationToken)
```


Turns a webhook factory into a URL and a received task.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `webhook` | [Func&lt;Task&lt;VideoWebhook&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoWebhook&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L213)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_ResolveMaxVideosPerCallAsync_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_ResolveMaxVideosPerCallAsync_System_Threading_CancellationToken_"></a>

### ResolveMaxVideosPerCallAsync(CancellationToken)


```csharp
public Task<int?> ResolveMaxVideosPerCallAsync(CancellationToken cancellationToken)
```


Resolves a functional limit. The default is [MaxVideosPerCall](/api/Vercel.AI.Provider/IVideoModel/#Vercel_AI_Provider_IVideoModel_MaxVideosPerCall).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;int?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L177)

<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Serialize_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id, the endpoint, and the resolved request headers (including the API key) for a workflow boundary.
Maps to `[WORKFLOW_SERIALIZE]`. The HTTP handler and the clock are not serialized.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModel.cs#L78)
