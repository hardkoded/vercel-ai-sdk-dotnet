---
title: "ImageModelExtensions"
description: "Runs an ImageCallOptions call on an IImageModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "ImageModelExtensions"
  hidden: true
---

<a id="Vercel_AI_Provider_ImageModelExtensions"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public static class ImageModelExtensions
```


Runs an [ImageCallOptions](/api/Vercel.AI.Provider/ImageCallOptions/) call on an [IImageModel](/api/Vercel.AI.Provider/IImageModel/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L237)

## Methods

<a id="Vercel_AI_Provider_ImageModelExtensions_DoGenerateAsync_"></a>
<a id="Vercel_AI_Provider_ImageModelExtensions_DoGenerateAsync_Vercel_AI_Provider_IImageModel_Vercel_AI_Provider_ImageCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(IImageModel, ImageCallOptions, CancellationToken)


```csharp
public static Task<ImageGenerationResult> DoGenerateAsync(this IImageModel model, ImageCallOptions options, CancellationToken cancellationToken)
```


Generates images with the provider-level call settings. Maps the options to an [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) and the result back.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IImageModel](/api/Vercel.AI.Provider/IImageModel/) |  |
| `options` | [ImageCallOptions](/api/Vercel.AI.Provider/ImageCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageGenerationResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/OtherModels.cs#L240)
