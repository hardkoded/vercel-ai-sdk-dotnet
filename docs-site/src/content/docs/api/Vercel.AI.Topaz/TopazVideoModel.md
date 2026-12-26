---
title: "TopazVideoModel"
description: "Topaz video model. DoStartAsync(VideoModelCall, CancellationToken) creates an express request: Topaz fetches URL inputs itself, and file inputs are uploaded..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazVideoModel"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazVideoModel"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazVideoModel : IVideoModel
```


Topaz video model. [DoStartAsync(VideoModelCall, CancellationToken)](#Vercel_AI_Topaz_TopazVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) creates an express request: Topaz fetches URL inputs itself, and
file inputs are uploaded to the returned URL. [DoStatusAsync(VideoModelCall, CancellationToken)](#Vercel_AI_Topaz_TopazVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) polls the request and reports the
download URL Topaz returns. The operation is a JSON object with the `requestId` and the
`outputContainer`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L25)

## Constructors

<a id="Vercel_AI_Topaz_TopazVideoModel__ctor_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel__ctor_Vercel_AI_Topaz_TopazProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `TopazVideoModel(TopazProvider, string, Func<DateTimeOffset>?)`


```csharp
public TopazVideoModel(TopazProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates a model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L105)

## Properties

<a id="Vercel_AI_Topaz_TopazVideoModel_CanGenerate_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_CanGenerate"></a>

### CanGenerate


```csharp
public bool CanGenerate { get; }
```


True when `doGenerate` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L278)

<a id="Vercel_AI_Topaz_TopazVideoModel_CanStart_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_CanStart"></a>

### CanStart


```csharp
public bool CanStart { get; }
```


True when `doStart` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L281)

<a id="Vercel_AI_Topaz_TopazVideoModel_CanStatus_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_CanStatus"></a>

### CanStatus


```csharp
public bool CanStatus { get; }
```


True when `doStatus` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L284)

<a id="Vercel_AI_Topaz_TopazVideoModel_CanWebhook_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_CanWebhook"></a>

### CanWebhook


```csharp
public bool CanWebhook { get; }
```


True when `handleWebhookOption` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L287)

<a id="Vercel_AI_Topaz_TopazVideoModel_MaxVideosPerCall_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_MaxVideosPerCall"></a>

### MaxVideosPerCall


```csharp
public int? MaxVideosPerCall { get; }
```


Topaz enhances one video per call.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L275)

<a id="Vercel_AI_Topaz_TopazVideoModel_ModelId_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L272)

<a id="Vercel_AI_Topaz_TopazVideoModel_Provider_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L269)

<a id="Vercel_AI_Topaz_TopazVideoModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `v4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L266)

## Methods

<a id="Vercel_AI_Topaz_TopazVideoModel_Deserialize_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, string?, HttpMessageHandler?)


```csharp
public static TopazVideoModel Deserialize(SerializedModelOptions serialized, string? apiKey = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_Topaz_TopazVideoModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `apiKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | API key. Overrides the serialized `X-API-Key` header. Defaults to the header, then the `TOPAZ_API_KEY` environment variable. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [TopazVideoModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L169)

<a id="Vercel_AI_Topaz_TopazVideoModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_DoGenerateAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(VideoModelCall, CancellationToken)


```csharp
public Task<VideoModelResult> DoGenerateAsync(VideoModelCall call, CancellationToken cancellationToken)
```


Starts a request and polls it until the enhanced video is ready.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [VideoModelCall](/api/Vercel.AI.Operations/VideoModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L332)

<a id="Vercel_AI_Topaz_TopazVideoModel_DoGenerateAsync_Vercel_AI_Provider_VideoCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(VideoCallOptions, CancellationToken)


```csharp
public Task<VideoResult> DoGenerateAsync(VideoCallOptions options, CancellationToken cancellationToken)
```


Generates a video.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VideoCallOptions](/api/Vercel.AI.Provider/VideoCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L303)

<a id="Vercel_AI_Topaz_TopazVideoModel_DoStartAsync_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L403)

<a id="Vercel_AI_Topaz_TopazVideoModel_DoStatusAsync_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L553)

<a id="Vercel_AI_Topaz_TopazVideoModel_HandleWebhookAsync_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_HandleWebhookAsync_System_Func_System_Threading_Tasks_Task_Vercel_AI_Operations_VideoWebhook___System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L696)

<a id="Vercel_AI_Topaz_TopazVideoModel_ResolveMaxVideosPerCallAsync_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_ResolveMaxVideosPerCallAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L290)

<a id="Vercel_AI_Topaz_TopazVideoModel_ResolveTopazVideoApiModelId_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_ResolveTopazVideoApiModelId_System_String_"></a>

### ResolveTopazVideoApiModelId(string)


```csharp
public static string ResolveTopazVideoApiModelId(string modelId)
```


Maps an AI SDK video model id onto the Topaz API model name used in the `filters[].model` field.
Unknown ids are forwarded unchanged, so a raw Topaz name such as `slp-2.6` also works.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The AI SDK model id. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L121)

<a id="Vercel_AI_Topaz_TopazVideoModel_Serialize_"></a>
<a id="Vercel_AI_Topaz_TopazVideoModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`.
Like upstream, the config carries the resolved request headers, including the `X-API-Key` API key.
An asynchronous API key cannot cross the boundary and throws.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModel.cs#L131)
