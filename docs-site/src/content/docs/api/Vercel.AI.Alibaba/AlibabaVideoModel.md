---
title: "AlibabaVideoModel"
description: "Alibaba (DashScope) Wan video model. DoStartAsync(VideoModelCall, CancellationToken) creates a task and DoStatusAsync(VideoModelCall, CancellationToken) read..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaVideoModel"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaVideoModel"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaVideoModel : IVideoModel
```


Alibaba (DashScope) Wan video model. [DoStartAsync(VideoModelCall, CancellationToken)](#Vercel_AI_Alibaba_AlibabaVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) creates a task and [DoStatusAsync(VideoModelCall, CancellationToken)](#Vercel_AI_Alibaba_AlibabaVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_) reads it.
The operation is a JSON object with the `taskId`. Maps to `AlibabaVideoModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L52)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaVideoModel__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel__ctor_System_String_Vercel_AI_Alibaba_AlibabaVideoModelConfig_"></a>

### AlibabaVideoModel(string, AlibabaVideoModelConfig)


```csharp
public AlibabaVideoModel(string modelId, AlibabaVideoModelConfig config)
```


Creates a model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [AlibabaVideoModelConfig](/api/Vercel.AI.Alibaba/AlibabaVideoModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L100)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanGenerate_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanGenerate"></a>

### CanGenerate


```csharp
public bool CanGenerate { get; }
```


True when `doGenerate` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L119)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanStart_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanStart"></a>

### CanStart


```csharp
public bool CanStart { get; }
```


True when `doStart` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L122)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanStatus_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanStatus"></a>

### CanStatus


```csharp
public bool CanStatus { get; }
```


True when `doStatus` exists.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L125)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanWebhook_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_CanWebhook"></a>

### CanWebhook


```csharp
public bool CanWebhook { get; }
```


False. Alibaba does not send webhooks to this model.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L128)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_MaxVideosPerCall_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_MaxVideosPerCall"></a>

### MaxVideosPerCall


```csharp
public int? MaxVideosPerCall { get; }
```


Alibaba creates one video per task.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L116)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_ModelId_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L113)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_Provider_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L110)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `v4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L107)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoGenerateAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L158)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoGenerateAsync_Vercel_AI_Provider_VideoCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(VideoCallOptions, CancellationToken)


```csharp
public Task<VideoResult> DoGenerateAsync(VideoCallOptions options, CancellationToken cancellationToken)
```


Starts a task and polls it until the video is ready.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VideoCallOptions](/api/Vercel.AI.Provider/VideoCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;VideoResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L137)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoStartAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoStartAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L176)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoStatusAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_DoStatusAsync_Vercel_AI_Operations_VideoModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L234)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_HandleWebhookAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_HandleWebhookAsync_System_Func_System_Threading_Tasks_Task_Vercel_AI_Operations_VideoWebhook___System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L167)

<a id="Vercel_AI_Alibaba_AlibabaVideoModel_ResolveMaxVideosPerCallAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModel_ResolveMaxVideosPerCallAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModel.cs#L131)
