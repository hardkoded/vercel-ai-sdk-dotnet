---
title: "GoogleVertexEmbeddingModel"
description: "Vertex AI embedding model. Most models use :predict. gemini-embedding-2 and gemini-embedding-2-preview use :embedContent, one value per call. Maps to GoogleV..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexEmbeddingModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleVertexEmbeddingModel : IEmbeddingModel, IEmbeddingCaller
```


Vertex AI embedding model. Most models use `:predict`. `gemini-embedding-2` and
`gemini-embedding-2-preview` use `:embedContent`, one value per call.
Maps to `GoogleVertexEmbeddingModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/), [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L18)

## Constructors

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel__ctor_Vercel_AI_Google_GoogleVertexProvider_System_String_"></a>

### GoogleVertexEmbeddingModel(GoogleVertexProvider, string)


```csharp
public GoogleVertexEmbeddingModel(GoogleVertexProvider provider, string modelId)
```


Creates a Vertex embedding model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L30)

## Properties

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_MaxEmbeddingsPerCall_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_MaxEmbeddingsPerCall"></a>

### MaxEmbeddingsPerCall


```csharp
public int? MaxEmbeddingsPerCall { get; }
```


One value for the `embedContent` models, 250 for the `predict` models.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L52)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_MaxInputBytesPerCall_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_MaxInputBytesPerCall"></a>

### MaxInputBytesPerCall


```csharp
public double? MaxInputBytesPerCall { get; }
```


Maximum UTF-8 input bytes per call. Null and infinity mean unlimited.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L58)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L49)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L43)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L37)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_SupportsParallelCalls_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_SupportsParallelCalls"></a>

### SupportsParallelCalls


```csharp
public bool SupportsParallelCalls { get; }
```


Whether chunks may run at the same time.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L64)

## Methods

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_DoEmbedAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_DoEmbedAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Threading_CancellationToken_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L140)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_DoEmbedAsync_Vercel_AI_Operations_EmbeddingModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L176)

<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_TransformProviderOptionsAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexEmbeddingModel_TransformProviderOptionsAsync_System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_System_Threading_CancellationToken_"></a>

### `TransformProviderOptionsAsync(JsonElement?, IReadOnlyList<string>, int, int, CancellationToken)`


```csharp
public Task<JsonElement?> TransformProviderOptionsAsync(JsonElement? providerOptions, IReadOnlyList<string> values, int startIndex, int endIndex, CancellationToken cancellationToken)
```


Slices the per-value `content` option of the `googleVertex`, `vertex` and `google`
keys for one automatic batch of `embedMany`.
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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEmbeddingModel.cs#L74)
