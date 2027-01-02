---
title: "OpenAICompatibleImageModel"
description: "OpenAI-compatible image model."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleImageModel"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public sealed class OpenAICompatibleImageModel : IImageModel
```


OpenAI-compatible image model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1022)

## Constructors

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel__ctor_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel__ctor_Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `OpenAICompatibleImageModel(OpenAICompatibleProvider, string, Func<DateTimeOffset>?)`


```csharp
public OpenAICompatibleImageModel(OpenAICompatibleProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates an image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1028)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_MaxImagesPerCall_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_MaxImagesPerCall"></a>

### MaxImagesPerCall


```csharp
public int? MaxImagesPerCall { get; }
```


Maximum images in one call. Maps to `maxImagesPerCall`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1046)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ModelId_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1043)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_Provider_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1040)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_SupportsFileInputs_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_SupportsFileInputs"></a>

### SupportsFileInputs


```csharp
public bool? SupportsFileInputs { get; }
```


Unknown for OpenAI-compatible models. Maps to `supportsFileInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1049)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_SupportsMaskInputs_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_SupportsMaskInputs"></a>

### SupportsMaskInputs


```csharp
public bool? SupportsMaskInputs { get; }
```


Unknown for OpenAI-compatible models. Maps to `supportsMaskInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1052)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_DoGenerateAsync_Vercel_AI_Operations_ImageModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1067)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_DoGenerateAsync_Vercel_AI_Provider_ImageCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1073)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveMaxImagesPerCallAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveMaxImagesPerCallAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1063)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveSupportsFileInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1055)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleImageModel_ResolveSupportsMaskInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L1059)
