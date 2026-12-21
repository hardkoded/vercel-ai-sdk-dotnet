---
title: "CohereEmbeddingModel"
description: "Cohere embedding model."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereEmbeddingModel"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereEmbeddingModel"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereEmbeddingModel : IEmbeddingModel, IEmbeddingCaller
```


Cohere embedding model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/), [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L122)

## Constructors

<a id="Vercel_AI_Cohere_CohereEmbeddingModel__ctor_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel__ctor_Vercel_AI_Cohere_CohereProvider_System_String_"></a>

### CohereEmbeddingModel(CohereProvider, string)


```csharp
public CohereEmbeddingModel(CohereProvider provider, string modelId)
```


Creates an embedding model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L127)

## Properties

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int? MaxEmbeddingsPerCall { get; }
```


Maximum values per call. Null means unlimited.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L143)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_MaxInputBytesPerCall_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_MaxInputBytesPerCall"></a>

### MaxInputBytesPerCall


```csharp
public double? MaxInputBytesPerCall { get; }
```


Maximum UTF-8 input bytes per call. Null and infinity mean unlimited.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L146)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_ModelId_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L140)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_Provider_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L137)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L134)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; }
```


Whether chunks may run at the same time.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L149)

## Methods

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_DoEmbedAsync_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_DoEmbedAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Threading_CancellationToken_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__"></a>

### `DoEmbedAsync(IReadOnlyList<string>, IReadOnlyDictionary<string, JsonElement>?, CancellationToken, int?, IReadOnlyDictionary<string, string?>?)`


```csharp
public Task<EmbeddingResult> DoEmbedAsync(IReadOnlyList<string> values, IReadOnlyDictionary<string, JsonElement>? providerOptions, CancellationToken cancellationToken, int? dimensions = null, IReadOnlyDictionary<string, string?>? headers = null)
```


Embeds each value. Maps to `doEmbed`. `providerOptions` is keyed by provider id. `dimensions` is the requested vector width. A provider option for the same setting wins. `headers` are sent with this call and override the provider headers.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `dimensions` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [Task&lt;EmbeddingResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L262)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_DoEmbedAsync_Vercel_AI_Operations_EmbeddingModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L212)

<a id="Vercel_AI_Cohere_CohereEmbeddingModel_TransformProviderOptionsAsync_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingModel_TransformProviderOptionsAsync_System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_System_Threading_CancellationToken_"></a>

### `TransformProviderOptionsAsync(JsonElement?, IReadOnlyList<string>, int, int, CancellationToken)`


```csharp
public Task<JsonElement?> TransformProviderOptionsAsync(JsonElement? providerOptions, IReadOnlyList<string> values, int startIndex, int endIndex, CancellationToken cancellationToken)
```


Slices the per-value `cohere.content` option for one automatic batch of `embedMany`.
Maps to `EXPERIMENTAL_EMBEDDING_MODEL_PROVIDER_OPTIONS_TRANSFORMER`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `startIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `endIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement?&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L155)
