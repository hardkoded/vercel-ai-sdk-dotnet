---
title: "EmbeddingModelWrapContext"
description: "What wrapEmbed receives: the call after transformParams, the model, and the way to continue."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbeddingModelWrapContext"
  hidden: true
---

<a id="Vercel_AI_EmbeddingModelWrapContext"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class EmbeddingModelWrapContext
```


What `wrapEmbed` receives: the call after `transformParams`, the model, and the way to continue.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L11)

## Constructors

<a id="Vercel_AI_EmbeddingModelWrapContext__ctor_"></a>
<a id="Vercel_AI_EmbeddingModelWrapContext__ctor_Vercel_AI_Operations_EmbeddingModelCall_Vercel_AI_Operations_IEmbeddingCaller_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_Vercel_AI_Operations_EmbeddingModelResponse___"></a>

### `EmbeddingModelWrapContext(EmbeddingModelCall, IEmbeddingCaller, Func<CancellationToken, Task<EmbeddingModelResponse>>)`


```csharp
public EmbeddingModelWrapContext(EmbeddingModelCall call, IEmbeddingCaller model, Func<CancellationToken, Task<EmbeddingModelResponse>> doEmbed)
```


Creates a context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [EmbeddingModelCall](/api/Vercel.AI.Operations/EmbeddingModelCall/) |  |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |
| `doEmbed` | [Func&lt;CancellationToken, Task&lt;EmbeddingModelResponse&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L16)

## Properties

<a id="Vercel_AI_EmbeddingModelWrapContext_Call_"></a>
<a id="Vercel_AI_EmbeddingModelWrapContext_Call"></a>

### Call


```csharp
public EmbeddingModelCall Call { get; }
```


The call after `transformParams`. Maps to `params`.

**Value:** [EmbeddingModelCall](/api/Vercel.AI.Operations/EmbeddingModelCall/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L28)

<a id="Vercel_AI_EmbeddingModelWrapContext_Model_"></a>
<a id="Vercel_AI_EmbeddingModelWrapContext_Model"></a>

### Model


```csharp
public IEmbeddingCaller Model { get; }
```


The wrapped model.

**Value:** [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L31)

## Methods

<a id="Vercel_AI_EmbeddingModelWrapContext_DoEmbedAsync_"></a>
<a id="Vercel_AI_EmbeddingModelWrapContext_DoEmbedAsync_System_Threading_CancellationToken_"></a>

### DoEmbedAsync(CancellationToken)


```csharp
public Task<EmbeddingModelResponse> DoEmbedAsync(CancellationToken cancellationToken)
```


Calls `doEmbed` of the wrapped model with [Call](#Vercel_AI_EmbeddingModelWrapContext_Call).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingModelResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L34)
