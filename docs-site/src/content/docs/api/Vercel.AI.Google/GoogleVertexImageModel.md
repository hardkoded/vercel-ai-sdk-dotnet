---
title: "GoogleVertexImageModel"
description: "Gemini image generation on Vertex AI. The call runs through GoogleLanguageModel with the IMAGE response modality. Provider options are read from googleVertex..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexImageModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexImageModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexImageModel : IImageModel, IImageCaller
```


Gemini image generation on Vertex AI. The call runs through [GoogleLanguageModel](/api/Vercel.AI.Google/GoogleLanguageModel/) with the `IMAGE` response modality.
Provider options are read from `googleVertex`, then `vertex`. Maps to `GoogleVertexImageModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/), [IImageCaller](/api/Vercel.AI.Operations/IImageCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L18)

## Constructors

<a id="Vercel_AI_Google_GoogleVertexImageModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel__ctor_Vercel_AI_Google_GoogleVertexProvider_System_String_"></a>

### GoogleVertexImageModel(GoogleVertexProvider, string)


```csharp
public GoogleVertexImageModel(GoogleVertexProvider provider, string modelId)
```


Creates a Vertex image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L23)

## Properties

<a id="Vercel_AI_Google_GoogleVertexImageModel_MaxImagesPerCall_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_MaxImagesPerCall"></a>

### MaxImagesPerCall


```csharp
public int MaxImagesPerCall { get; }
```


Images accepted in one call.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L39)

<a id="Vercel_AI_Google_GoogleVertexImageModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L36)

<a id="Vercel_AI_Google_GoogleVertexImageModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L30)

<a id="Vercel_AI_Google_GoogleVertexImageModel_SupportsFileInputs_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_SupportsFileInputs"></a>

### SupportsFileInputs


```csharp
public bool? SupportsFileInputs { get; }
```


&lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; for Gemini image models that take input images, otherwise &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. Maps to `supportsFileInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L47)

<a id="Vercel_AI_Google_GoogleVertexImageModel_SupportsMaskInputs_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_SupportsMaskInputs"></a>

### SupportsMaskInputs


```csharp
public bool? SupportsMaskInputs { get; }
```


&lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt; for Gemini image models that take input images but no mask, otherwise &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. Maps to `supportsMaskInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L57)

## Methods

<a id="Vercel_AI_Google_GoogleVertexImageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_DoGenerateAsync_Vercel_AI_Operations_ImageModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(ImageModelCall, CancellationToken)


```csharp
public Task<ImageModelResult> DoGenerateAsync(ImageModelCall call, CancellationToken cancellationToken)
```


Generates images.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [ImageModelCall](/api/Vercel.AI.Operations/ImageModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ImageModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L128)

<a id="Vercel_AI_Google_GoogleVertexImageModel_DoGenerateAsync_Vercel_AI_Provider_ImageCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L78)

<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveMaxImagesPerCallAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveMaxImagesPerCallAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L72)

<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveSupportsFileInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L60)

<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexImageModel_ResolveSupportsMaskInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexImageModel.cs#L66)
