---
title: "TopazImageModel"
description: "Topaz image model. It enhances an image the caller supplies, so files is required and exactly one image is processed per call. It submits multipart form data..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazImageModel"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazImageModel"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazImageModel : IImageModel
```


Topaz image model. It enhances an image the caller supplies, so `files` is required and exactly one image is
processed per call. It submits multipart form data to `/image/v1/enhance-gen/async`, polls the process status,
then downloads the resulting image.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L25)

## Constructors

<a id="Vercel_AI_Topaz_TopazImageModel__ctor_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel__ctor_Vercel_AI_Topaz_TopazProvider_System_String_System_Func_System_DateTimeOffset__"></a>

### `TopazImageModel(TopazProvider, string, Func<DateTimeOffset>?)`


```csharp
public TopazImageModel(TopazProvider provider, string modelId, Func<DateTimeOffset>? clock = null)
```


Creates a model. `clock` sets the response timestamp.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clock` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L31)

## Properties

<a id="Vercel_AI_Topaz_TopazImageModel_MaxImagesPerCall_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_MaxImagesPerCall"></a>

### MaxImagesPerCall


```csharp
public int? MaxImagesPerCall { get; }
```


Topaz enhances one image per call.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L204)

<a id="Vercel_AI_Topaz_TopazImageModel_ModelId_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L198)

<a id="Vercel_AI_Topaz_TopazImageModel_Provider_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L195)

<a id="Vercel_AI_Topaz_TopazImageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L201)

<a id="Vercel_AI_Topaz_TopazImageModel_SupportsFileInputs_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_SupportsFileInputs"></a>

### SupportsFileInputs


```csharp
public bool? SupportsFileInputs { get; }
```


True when the model takes input images. Topaz enhances a caller-supplied image.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L207)

<a id="Vercel_AI_Topaz_TopazImageModel_SupportsMaskInputs_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_SupportsMaskInputs"></a>

### SupportsMaskInputs


```csharp
public bool? SupportsMaskInputs { get; }
```


False. Topaz does not support masks.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L210)

## Methods

<a id="Vercel_AI_Topaz_TopazImageModel_Deserialize_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_String_System_Net_Http_HttpMessageHandler_"></a>

### Deserialize(SerializedModelOptions, string?, HttpMessageHandler?)


```csharp
public static TopazImageModel Deserialize(SerializedModelOptions serialized, string? apiKey = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_Topaz_TopazImageModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `apiKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | API key. Overrides the serialized `X-API-Key` header. Defaults to the header, then the `TOPAZ_API_KEY` environment variable. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [TopazImageModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L98)

<a id="Vercel_AI_Topaz_TopazImageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_DoGenerateAsync_Vercel_AI_Operations_ImageModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L238)

<a id="Vercel_AI_Topaz_TopazImageModel_ResolveMaxImagesPerCallAsync_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_ResolveMaxImagesPerCallAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L232)

<a id="Vercel_AI_Topaz_TopazImageModel_ResolveSupportsFileInputsAsync_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_ResolveSupportsFileInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L220)

<a id="Vercel_AI_Topaz_TopazImageModel_ResolveSupportsMaskInputsAsync_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_ResolveSupportsMaskInputsAsync_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L226)

<a id="Vercel_AI_Topaz_TopazImageModel_ResolveTopazImageApiModelId_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_ResolveTopazImageApiModelId_System_String_"></a>

### ResolveTopazImageApiModelId(string)


```csharp
public static string ResolveTopazImageApiModelId(string modelId)
```


Maps an AI SDK image model id onto the Topaz API model name sent in the `model` form field.
Unknown ids are forwarded unchanged, so a raw Topaz name such as `Wonder 3.5` also works.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The AI SDK model id. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L47)

<a id="Vercel_AI_Topaz_TopazImageModel_Serialize_"></a>
<a id="Vercel_AI_Topaz_TopazImageModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`.
Like upstream, the config carries the resolved request headers, including the `X-API-Key` API key.
An asynchronous API key cannot cross the boundary and throws.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazImageModel.cs#L60)
