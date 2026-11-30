---
title: "EmbeddingModelMiddleware"
description: "Passes every operation through. Override what the middleware changes."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbeddingModelMiddleware"
  hidden: true
---

<a id="Vercel_AI_EmbeddingModelMiddleware"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public abstract class EmbeddingModelMiddleware : IEmbeddingModelMiddleware
```


Passes every operation through. Override what the middleware changes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEmbeddingModelMiddleware](/api/Vercel.AI/IEmbeddingModelMiddleware/)

**Derived:** [DefaultEmbeddingSettingsMiddleware](/api/Vercel.AI/DefaultEmbeddingSettingsMiddleware/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L68)

## Methods

<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideMaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideMaxEmbeddingsPerCall_Vercel_AI_Operations_IEmbeddingCaller_"></a>

### OverrideMaxEmbeddingsPerCall(IEmbeddingCaller)


```csharp
public virtual int? OverrideMaxEmbeddingsPerCall(IEmbeddingCaller model)
```


Overrides the maximum embeddings per call. Null keeps the model's. Maps to `overrideMaxEmbeddingsPerCall`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |

**Returns:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L90)

<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideModelId_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideModelId_Vercel_AI_Operations_IEmbeddingCaller_"></a>

### OverrideModelId(IEmbeddingCaller)


```csharp
public virtual string? OverrideModelId(IEmbeddingCaller model)
```


Overrides the model id. Null keeps the model's. Maps to `overrideModelId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L87)

<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideProvider_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideProvider_Vercel_AI_Operations_IEmbeddingCaller_"></a>

### OverrideProvider(IEmbeddingCaller)


```csharp
public virtual string? OverrideProvider(IEmbeddingCaller model)
```


Overrides the provider id. Null keeps the model's. Maps to `overrideProvider`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L84)

<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideSupportsParallelCalls_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_OverrideSupportsParallelCalls_Vercel_AI_Operations_IEmbeddingCaller_"></a>

### OverrideSupportsParallelCalls(IEmbeddingCaller)


```csharp
public virtual bool? OverrideSupportsParallelCalls(IEmbeddingCaller model)
```


Overrides whether calls may run in parallel. Null keeps the model's. Maps to `overrideSupportsParallelCalls`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |

**Returns:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L93)

<a id="Vercel_AI_EmbeddingModelMiddleware_TransformParamsAsync_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_TransformParamsAsync_Vercel_AI_Operations_EmbeddingModelCall_Vercel_AI_Operations_IEmbeddingCaller_System_Threading_CancellationToken_"></a>

### TransformParamsAsync(EmbeddingModelCall, IEmbeddingCaller, CancellationToken)


```csharp
public virtual Task<EmbeddingModelCall> TransformParamsAsync(EmbeddingModelCall call, IEmbeddingCaller model, CancellationToken cancellationToken)
```


Transforms the call before it runs. Maps to `transformParams`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [EmbeddingModelCall](/api/Vercel.AI.Operations/EmbeddingModelCall/) |  |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingModelCall&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L71)

<a id="Vercel_AI_EmbeddingModelMiddleware_WrapEmbedAsync_"></a>
<a id="Vercel_AI_EmbeddingModelMiddleware_WrapEmbedAsync_Vercel_AI_EmbeddingModelWrapContext_System_Threading_CancellationToken_"></a>

### WrapEmbedAsync(EmbeddingModelWrapContext, CancellationToken)


```csharp
public virtual Task<EmbeddingModelResponse> WrapEmbedAsync(EmbeddingModelWrapContext context, CancellationToken cancellationToken)
```


Wraps an embed call. Maps to `wrapEmbed`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `context` | [EmbeddingModelWrapContext](/api/Vercel.AI/EmbeddingModelWrapContext/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingModelResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L78)
