---
title: "KlingAIImageModel"
description: "KlingAI image model (Kling Image 4.0). It submits a task, polls GET /tasks and downloads the images. Maps to KlingAIImageModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIImageModel"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIImageModel"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAIImageModel : IImageModel, IImageCaller
```


KlingAI image model (Kling Image 4.0). It submits a task, polls `GET /tasks` and downloads the images.
Maps to `KlingAIImageModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/), [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L20)

## Constructors

<a id="Vercel_AI_KlingAI_KlingAIImageModel__ctor_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel__ctor_Vercel_AI_KlingAI_KlingAIProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `KlingAIImageModel(KlingAIProvider, string, Func<DateTimeOffset>?)`


```csharp
public KlingAIImageModel(KlingAIProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates a model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L42)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIImageModel_MaxImagesPerCall_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_MaxImagesPerCall"></a>

### MaxImagesPerCall


```csharp
public int? MaxImagesPerCall { get; }
```


Images per call. Maps to `maxImagesPerCall`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L63)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_ModelId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L60)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_Provider_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L57)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Maps to `specificationVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L54)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_SupportsFileInputs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_SupportsFileInputs"></a>

### SupportsFileInputs


```csharp
public bool? SupportsFileInputs { get; }
```


True: the model takes reference images. Maps to `supportsFileInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L67)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_SupportsMaskInputs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_SupportsMaskInputs"></a>

### SupportsMaskInputs


```csharp
public bool? SupportsMaskInputs { get; }
```


False: the model takes no mask. Maps to `supportsMaskInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L70)

## Methods

<a id="Vercel_AI_KlingAI_KlingAIImageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_DoGenerateAsync_Vercel_AI_Operations_ImageModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(ImageModelCall, CancellationToken)


```csharp
public Task<ImageModelResult> DoGenerateAsync(ImageModelCall options, CancellationToken cancellationToken)
```


Generates images.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L120)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_DoGenerateAsync_Vercel_AI_Provider_ImageCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(ImageCallOptions, CancellationToken)


```csharp
public Task<ImageGenerationResult> DoGenerateAsync(ImageCallOptions options, CancellationToken cancellationToken)
```


Generates images. Maps to `doGenerate` on an image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ImageCallOptions](/api/Vercel.AI.Provider/ImageCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageGenerationResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L85)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveMaxImagesPerCallAsync_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveMaxImagesPerCallAsync_System_Threading_CancellationToken_"></a>

### ResolveMaxImagesPerCallAsync(CancellationToken)


```csharp
public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken)
```


Resolves a functional per-call limit. The default returns [MaxImagesPerCall](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_MaxImagesPerCall).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;int?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L81)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveSupportsFileInputsAsync_System_Threading_CancellationToken_"></a>

### ResolveSupportsFileInputsAsync(CancellationToken)


```csharp
public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken)
```


Resolves [SupportsFileInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsFileInputs) for models that resolve it asynchronously. The default returns [SupportsFileInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsFileInputs).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;bool?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L73)

<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_KlingAI_KlingAIImageModel_ResolveSupportsMaskInputsAsync_System_Threading_CancellationToken_"></a>

### ResolveSupportsMaskInputsAsync(CancellationToken)


```csharp
public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken)
```


Resolves [SupportsMaskInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsMaskInputs) for models that resolve it asynchronously. The default returns [SupportsMaskInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsMaskInputs).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;bool?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIImageModel.cs#L77)
