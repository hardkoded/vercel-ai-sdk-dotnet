---
title: "AlibabaEmbeddingModel"
description: "DashScope text-embedding model at {embeddingBaseUrl}/services/embeddings/text-embedding/text-embedding. Maps to AlibabaEmbeddingModel. With outputType: 'dens..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaEmbeddingModel"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaEmbeddingModel : IEmbeddingModel, IEmbeddingCaller
```


DashScope text-embedding model at `{embeddingBaseUrl}/services/embeddings/text-embedding/text-embedding`.
Maps to `AlibabaEmbeddingModel`. With `outputType: 'dense&sparse'` the sparse vectors are returned in
`providerMetadata.alibaba.sparseEmbeddings`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/), [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L18)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel__ctor_System_String_Vercel_AI_Alibaba_AlibabaConfig_"></a>

### AlibabaEmbeddingModel(string, AlibabaConfig)


```csharp
public AlibabaEmbeddingModel(string modelId, AlibabaConfig config)
```


Creates an embedding model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [AlibabaConfig](/api/Vercel.AI.Alibaba/AlibabaConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L21)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int? MaxEmbeddingsPerCall { get; }
```


Maximum values in one call. Maps to `requestConfig.embedding.maxEmbeddingsPerCall` of the model's catalog entry.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L39)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_MaxInputBytesPerCall_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_MaxInputBytesPerCall"></a>

### MaxInputBytesPerCall


```csharp
public double? MaxInputBytesPerCall { get; }
```


Maximum UTF-8 input bytes per call. Null and infinity mean unlimited.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L45)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_ModelId_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L34)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_Provider_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L31)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L28)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; }
```


Whether calls can run in parallel. Maps to `requestConfig.embedding.supportsParallelCalls` of the model's catalog entry.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L50)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_DoEmbedAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_DoEmbedAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Threading_CancellationToken_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__"></a>

### `DoEmbedAsync(IReadOnlyList<string>, IReadOnlyDictionary<string, JsonElement>?, CancellationToken, int?, IReadOnlyDictionary<string, string?>?)`


```csharp
public Task<EmbeddingResult> DoEmbedAsync(IReadOnlyList<string> values, IReadOnlyDictionary<string, JsonElement>? providerOptions, CancellationToken cancellationToken, int? dimensions = null, IReadOnlyDictionary<string, string?>? headers = null)
```


Embeds each value. Maps to `doEmbed`. &lt;code class="paramref"&gt;providerOptions&lt;/code&gt; is keyed by provider id. &lt;code class="paramref"&gt;dimensions&lt;/code&gt; is the requested vector width. A provider option for the same setting wins. &lt;code class="paramref"&gt;headers&lt;/code&gt; are sent with this call and override the provider headers.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `dimensions` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [Task&lt;EmbeddingResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L71)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_DoEmbedAsync_Vercel_AI_Operations_EmbeddingModelCall_System_Threading_CancellationToken_"></a>

### DoEmbedAsync(EmbeddingModelCall, CancellationToken)


```csharp
public Task<EmbeddingModelResponse> DoEmbedAsync(EmbeddingModelCall call, CancellationToken cancellationToken)
```


Embeds one chunk.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [EmbeddingModelCall](/api/Vercel.AI.Operations/EmbeddingModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EmbeddingModelResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L110)

<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_TransformProviderOptionsAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaEmbeddingModel_TransformProviderOptionsAsync_System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_System_Threading_CancellationToken_"></a>

### `TransformProviderOptionsAsync(JsonElement?, IReadOnlyList<string>, int, int, CancellationToken)`


```csharp
public Task<JsonElement?> TransformProviderOptionsAsync(JsonElement? providerOptions, IReadOnlyList<string> values, int startIndex, int endIndex, CancellationToken cancellationToken)
```


Slices provider options for one chunk. Null leaves the options unchanged.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `startIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `endIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaEmbeddingModel.cs#L59)
