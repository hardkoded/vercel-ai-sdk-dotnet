---
title: "ImageModelWrapContext"
description: "What wrapGenerate receives for an image model: the call after transformParams, the model, and the way to continue."
editUrl: false
prev: false
next: false
sidebar:
  label: "ImageModelWrapContext"
  hidden: true
---

<a id="Vercel_AI_ImageModelWrapContext"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ImageModelWrapContext
```


What `wrapGenerate` receives for an image model: the call after `transformParams`, the model, and the way to continue.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L12)

## Constructors

<a id="Vercel_AI_ImageModelWrapContext__ctor_"></a>
<a id="Vercel_AI_ImageModelWrapContext__ctor_Vercel_AI_Operations_ImageModelCall_Vercel_AI_Operations_IImageCaller_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_Vercel_AI_Operations_ImageModelResult___"></a>

### `ImageModelWrapContext(ImageModelCall, IImageCaller, Func<CancellationToken, Task<ImageModelResult>>)`


```csharp
public ImageModelWrapContext(ImageModelCall call, IImageCaller model, Func<CancellationToken, Task<ImageModelResult>> doGenerate)
```


Creates a context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) |  |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |
| `doGenerate` | [Func&lt;CancellationToken, Task&lt;ImageModelResult&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L17)

## Properties

<a id="Vercel_AI_ImageModelWrapContext_Call_"></a>
<a id="Vercel_AI_ImageModelWrapContext_Call"></a>

### Call


```csharp
public ImageModelCall Call { get; }
```


The call after `transformParams`. Maps to `params`.

**Value:** [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L29)

<a id="Vercel_AI_ImageModelWrapContext_Model_"></a>
<a id="Vercel_AI_ImageModelWrapContext_Model"></a>

### Model


```csharp
public IImageCaller Model { get; }
```


The wrapped model.

**Value:** [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L32)

## Methods

<a id="Vercel_AI_ImageModelWrapContext_DoGenerateAsync_"></a>
<a id="Vercel_AI_ImageModelWrapContext_DoGenerateAsync_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(CancellationToken)


```csharp
public Task<ImageModelResult> DoGenerateAsync(CancellationToken cancellationToken)
```


Calls `doGenerate` of the wrapped model with [Call](#Vercel_AI_ImageModelWrapContext_Call).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L35)
