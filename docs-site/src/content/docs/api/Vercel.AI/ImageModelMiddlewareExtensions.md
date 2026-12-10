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
<a id="Vercel_AI_ImageModelMiddlewareExtensions_WrapImageModel_Vercel_AI_Provider_IImageModel_System_Collections_Generic_IEnumerable_Vercel_AI_IImageModelMiddleware__System_String_System_String_"></a>

### `WrapImageModel(IImageModel, IEnumerable<IImageModelMiddleware>, string?, string?)`


```csharp
public static IImageModel WrapImageModel(this IImageModel model, IEnumerable<IImageModelMiddleware> middleware, string? modelId = null, string? providerId = null)
```


Wraps `model`. The first middleware transforms the input first, and the last is wrapped directly around the model.
`modelId` and `providerId` override the ids of every wrapper.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageModel](/api/Vercel.AI.Provider/IImageModel/) |  |
| `middleware` | [IEnumerable&lt;IImageModelMiddleware&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L128)

<a id="Vercel_AI_ImageModelMiddlewareExtensions_WrapImageModel_Vercel_AI_Provider_IImageModel_Vercel_AI_IImageModelMiddleware_System_String_System_String_"></a>

### WrapImageModel(IImageModel, IImageModelMiddleware, string?, string?)


```csharp
public static IImageModel WrapImageModel(this IImageModel model, IImageModelMiddleware middleware, string? modelId = null, string? providerId = null)
```


Wraps `model` with one middleware.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageModel](/api/Vercel.AI.Provider/IImageModel/) |  |
| `middleware` | [IImageModelMiddleware](/api/Vercel.AI/IImageModelMiddleware/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ImageModelMiddleware.cs#L154)
