---
title: "EmbeddingModelMiddlewareExtensions"
description: "Wraps an embedding model with middleware. Maps to wrapEmbeddingModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbeddingModelMiddlewareExtensions"
  hidden: true
---

<a id="Vercel_AI_EmbeddingModelMiddlewareExtensions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class EmbeddingModelMiddlewareExtensions
```


Wraps an embedding model with middleware. Maps to `wrapEmbeddingModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L140)

## Methods

<a id="Vercel_AI_EmbeddingModelMiddlewareExtensions_WrapEmbeddingModel_"></a>
<a id="Vercel_AI_EmbeddingModelMiddlewareExtensions_WrapEmbeddingModel_Vercel_AI_Operations_IEmbeddingCaller_System_Collections_Generic_IEnumerable_Vercel_AI_IEmbeddingModelMiddleware__System_String_System_String_"></a>

### `WrapEmbeddingModel(IEmbeddingCaller, IEnumerable<IEmbeddingModelMiddleware>, string?, string?)`


```csharp
public static IEmbeddingCaller WrapEmbeddingModel(this IEmbeddingCaller model, IEnumerable<IEmbeddingModelMiddleware> middleware, string? modelId = null, string? providerId = null)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt;. The first middleware transforms the input first, and the last is wrapped directly around the model.
&lt;code class="paramref"&gt;modelId&lt;/code&gt; and &lt;code class="paramref"&gt;providerId&lt;/code&gt; override the ids of every wrapper.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |
| `middleware` | [IEnumerable&lt;IEmbeddingModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L146)

<a id="Vercel_AI_EmbeddingModelMiddlewareExtensions_WrapEmbeddingModel_Vercel_AI_Operations_IEmbeddingCaller_Vercel_AI_IEmbeddingModelMiddleware_System_String_System_String_"></a>

### WrapEmbeddingModel(IEmbeddingCaller, IEmbeddingModelMiddleware, string?, string?)


```csharp
public static IEmbeddingCaller WrapEmbeddingModel(this IEmbeddingCaller model, IEmbeddingModelMiddleware middleware, string? modelId = null, string? providerId = null)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt; with one middleware.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/) |  |
| `middleware` | [IEmbeddingModelMiddleware](/api/Vercel.AI/IEmbeddingModelMiddleware/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/EmbeddingModelMiddleware.cs#L172)
