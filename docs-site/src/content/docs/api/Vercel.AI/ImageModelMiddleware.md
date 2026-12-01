---
title: "ImageModelMiddleware"
description: "Passes every operation through. Override what the middleware changes."
editUrl: false
prev: false
next: false
sidebar:
  label: "ImageModelMiddleware"
  hidden: true
---

<a id="Vercel_AI_ImageModelMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public abstract class ImageModelMiddleware : IImageModelMiddleware
```


Passes every operation through. Override what the middleware changes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModelMiddleware](/api/Vercel.AI/IImageModelMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L84)

## Properties

<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsFileInputs_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsFileInputs"></a>

### OverrideSupportsFileInputs


```csharp
public virtual Func<IImageCaller, bool?>? OverrideSupportsFileInputs { get; }
```


Overrides [SupportsFileInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsFileInputs). Null keeps the model's. A function that returns null overrides it to unknown.
Maps to `overrideSupportsFileInputs`.

**Value:** [Func&lt;IImageCaller, bool?&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L109)

<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsFileInputsAsync"></a>

### OverrideSupportsFileInputsAsync


```csharp
public virtual Func<IImageCaller, Task<bool?>>? OverrideSupportsFileInputsAsync { get; }
```


Asynchronous variant of [OverrideSupportsFileInputs](/api/Vercel.AI/IImageModelMiddleware/#Vercel_AI_IImageModelMiddleware_OverrideSupportsFileInputs). Takes precedence over it when both are set.

**Value:** [Func&lt;IImageCaller, Task&lt;bool?&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L115)

<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsMaskInputs_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsMaskInputs"></a>

### OverrideSupportsMaskInputs


```csharp
public virtual Func<IImageCaller, bool?>? OverrideSupportsMaskInputs { get; }
```


Overrides [SupportsMaskInputs](/api/Vercel.AI.Operations/IImageCaller/#Vercel_AI_Operations_IImageCaller_SupportsMaskInputs). Null keeps the model's. A function that returns null overrides it to unknown.
Maps to `overrideSupportsMaskInputs`.

**Value:** [Func&lt;IImageCaller, bool?&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L112)

<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideSupportsMaskInputsAsync"></a>

### OverrideSupportsMaskInputsAsync


```csharp
public virtual Func<IImageCaller, Task<bool?>>? OverrideSupportsMaskInputsAsync { get; }
```


Asynchronous variant of [OverrideSupportsMaskInputs](/api/Vercel.AI/IImageModelMiddleware/#Vercel_AI_IImageModelMiddleware_OverrideSupportsMaskInputs). Takes precedence over it when both are set.

**Value:** [Func&lt;IImageCaller, Task&lt;bool?&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L118)

## Methods

<a id="Vercel_AI_ImageModelMiddleware_OverrideMaxImagesPerCall_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideMaxImagesPerCall_Vercel_AI_Operations_IImageCaller_"></a>

### OverrideMaxImagesPerCall(IImageCaller)


```csharp
public virtual int? OverrideMaxImagesPerCall(IImageCaller model)
```


Overrides the maximum images per call. Null keeps the model's. Maps to `overrideMaxImagesPerCall`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |

**Returns:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L106)

<a id="Vercel_AI_ImageModelMiddleware_OverrideModelId_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideModelId_Vercel_AI_Operations_IImageCaller_"></a>

### OverrideModelId(IImageCaller)


```csharp
public virtual string? OverrideModelId(IImageCaller model)
```


Overrides the model id. Null keeps the model's. Maps to `overrideModelId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L103)

<a id="Vercel_AI_ImageModelMiddleware_OverrideProvider_"></a>
<a id="Vercel_AI_ImageModelMiddleware_OverrideProvider_Vercel_AI_Operations_IImageCaller_"></a>

### OverrideProvider(IImageCaller)


```csharp
public virtual string? OverrideProvider(IImageCaller model)
```


Overrides the provider id. Null keeps the model's. Maps to `overrideProvider`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L100)

<a id="Vercel_AI_ImageModelMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_ImageModelMiddleware_TransformParamsAsync_Vercel_AI_Operations_ImageModelCall_Vercel_AI_Operations_IImageCaller_System_Threading_CancellationToken_"></a>

### TransformParamsAsync(ImageModelCall, IImageCaller, CancellationToken)


```csharp
public virtual Task<ImageModelCall> TransformParamsAsync(ImageModelCall call, IImageCaller model, CancellationToken cancellationToken)
```


Transforms the call before it runs. Maps to `transformParams`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) |  |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelCall&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L87)

<a id="Vercel_AI_ImageModelMiddleware_WrapGenerateAsync_"></a>
<a id="Vercel_AI_ImageModelMiddleware_WrapGenerateAsync_Vercel_AI_ImageModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapGenerateAsync(ImageModelWrapContext, CancellationToken)


```csharp
public virtual Task<ImageModelResult> WrapGenerateAsync(ImageModelWrapContext context, CancellationToken cancellationToken)
```


Wraps a generate call. Maps to `wrapGenerate`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [ImageModelWrapContext](/api/Vercel.AI/ImageModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L94)
