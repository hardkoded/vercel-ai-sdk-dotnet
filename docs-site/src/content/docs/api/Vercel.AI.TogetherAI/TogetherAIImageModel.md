---
title: "TogetherAIImageModel"
description: "Together image generation. Posts /images/generations with width, height, and base64 output."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIImageModel"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIImageModel : IImageModel
```


Together image generation. Posts `/images/generations` with width, height, and base64 output.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L15)

## Constructors

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel__ctor_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel__ctor_Vercel_AI_TogetherAI_TogetherAIProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `TogetherAIImageModel(TogetherAIProvider, string, Func<DateTimeOffset>?)`


```csharp
public TogetherAIImageModel(TogetherAIProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates an image model. `clock` sets the response timestamp and defaults to UTC now.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [TogetherAIProvider](/api/Vercel.AI.TogetherAI/TogetherAIProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L30)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_MaxImagesPerCall_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_MaxImagesPerCall"></a>

### MaxImagesPerCall


```csharp
public int MaxImagesPerCall { get; }
```


Together accepts one image per call. Maps to `maxImagesPerCall`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L48)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ModelId_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L45)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_Provider_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L42)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_SupportsFileInputs_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_SupportsFileInputs"></a>

### SupportsFileInputs


```csharp
public bool? SupportsFileInputs { get; }
```


True when the model takes input images, false when it does not, null when unknown. Maps to `supportsFileInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L54)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_SupportsMaskInputs_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_SupportsMaskInputs"></a>

### SupportsMaskInputs


```csharp
public bool? SupportsMaskInputs { get; }
```


Null when the file input support is unknown, otherwise false. Maps to `supportsMaskInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L62)

## Methods

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_DoGenerateAsync_Vercel_AI_Operations_ImageModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(ImageModelCall, CancellationToken)


```csharp
public Task<ImageModelResult> DoGenerateAsync(ImageModelCall call, CancellationToken cancellationToken)
```


Generates images. Maps to `doGenerate` on an image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L79)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_DoGenerateAsync_Vercel_AI_Provider_ImageCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(ImageCallOptions, CancellationToken)


```csharp
public Task<ImageGenerationResult> DoGenerateAsync(ImageCallOptions options, CancellationToken cancellationToken)
```


**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ImageCallOptions](/api/Vercel.AI.Provider/ImageCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageGenerationResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L88)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveMaxImagesPerCallAsync_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveMaxImagesPerCallAsync_System_Threading_CancellationToken_"></a>

### ResolveMaxImagesPerCallAsync(CancellationToken)


```csharp
public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken)
```


Resolves a functional per-call limit. The default returns [MaxImagesPerCall](/api/Vercel.AI.Provider/IImageModel/#Vercel_AI_Provider_IImageModel_MaxImagesPerCall).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;int?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L75)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveSupportsFileInputsAsync_System_Threading_CancellationToken_"></a>

### ResolveSupportsFileInputsAsync(CancellationToken)


```csharp
public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken)
```


Resolves [SupportsFileInputs](/api/Vercel.AI.Provider/IImageModel/#Vercel_AI_Provider_IImageModel_SupportsFileInputs) for models that resolve it asynchronously. The default returns [SupportsFileInputs](/api/Vercel.AI.Provider/IImageModel/#Vercel_AI_Provider_IImageModel_SupportsFileInputs).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;bool?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L67)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModel_ResolveSupportsMaskInputsAsync_System_Threading_CancellationToken_"></a>

### ResolveSupportsMaskInputsAsync(CancellationToken)


```csharp
public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken)
```


Resolves [SupportsMaskInputs](/api/Vercel.AI.Provider/IImageModel/#Vercel_AI_Provider_IImageModel_SupportsMaskInputs) for models that resolve it asynchronously. The default returns [SupportsMaskInputs](/api/Vercel.AI.Provider/IImageModel/#Vercel_AI_Provider_IImageModel_SupportsMaskInputs).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;bool?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModel.cs#L71)
