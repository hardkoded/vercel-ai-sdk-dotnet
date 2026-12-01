---
title: "ImageModelMiddlewareExtensions"
description: "Wraps an image model with middleware. Maps to wrapImageModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "ImageModelMiddlewareExtensions"
  hidden: true
---

<a id="Vercel_AI_ImageModelMiddlewareExtensions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class ImageModelMiddlewareExtensions
```


Wraps an image model with middleware. Maps to `wrapImageModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L122)

## Methods

<a id="Vercel_AI_ImageModelMiddlewareExtensions_WrapImageModel_"></a>
<a id="Vercel_AI_ImageModelMiddlewareExtensions_WrapImageModel_Vercel_AI_Operations_IImageCaller_System_Collections_Generic_IEnumerable_Vercel_AI_IImageModelMiddleware__System_String_System_String_"></a>

### `WrapImageModel(IImageCaller, IEnumerable<IImageModelMiddleware>, string?, string?)`


```csharp
public static IImageCaller WrapImageModel(this IImageCaller model, IEnumerable<IImageModelMiddleware> middleware, string? modelId = null, string? providerId = null)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt;. The first middleware transforms the input first, and the last is wrapped directly around the model.
&lt;code class="paramref"&gt;modelId&lt;/code&gt; and &lt;code class="paramref"&gt;providerId&lt;/code&gt; override the ids of every wrapper.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |
| `middleware` | [IEnumerable&lt;IImageModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L128)

<a id="Vercel_AI_ImageModelMiddlewareExtensions_WrapImageModel_Vercel_AI_Operations_IImageCaller_Vercel_AI_IImageModelMiddleware_System_String_System_String_"></a>

### WrapImageModel(IImageCaller, IImageModelMiddleware, string?, string?)


```csharp
public static IImageCaller WrapImageModel(this IImageCaller model, IImageModelMiddleware middleware, string? modelId = null, string? providerId = null)
```


Wraps &lt;code class="paramref"&gt;model&lt;/code&gt; with one middleware.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/) |  |
| `middleware` | [IImageModelMiddleware](/api/Vercel.AI/IImageModelMiddleware/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L154)
