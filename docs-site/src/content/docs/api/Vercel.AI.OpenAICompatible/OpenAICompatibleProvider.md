---
title: "OpenAICompatibleProvider"
description: "Provider that speaks the OpenAI Chat Completions, embeddings, and images APIs."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICompatibleProvider"
  hidden: true
---

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider"></a>

Namespace: [Vercel.AI.OpenAICompatible](/api/Vercel.AI.OpenAICompatible/)


```csharp
public class OpenAICompatibleProvider : ProviderBase, IFileStoreProvider, ISkillStoreProvider
```


Provider that speaks the OpenAI Chat Completions, embeddings, and images APIs.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

**Derived:** [AssemblyAIProvider](/api/Vercel.AI.AssemblyAI/AssemblyAIProvider/), [AzureOpenAIProvider](/api/Vercel.AI.Azure/AzureOpenAIProvider/), [BasetenProvider](/api/Vercel.AI.Baseten/BasetenProvider/), [BlackForestLabsProvider](/api/Vercel.AI.BlackForestLabs/BlackForestLabsProvider/), [ByteDanceProvider](/api/Vercel.AI.ByteDance/ByteDanceProvider/), [CartesiaProvider](/api/Vercel.AI.Cartesia/CartesiaProvider/), [CerebrasProvider](/api/Vercel.AI.Cerebras/CerebrasProvider/), [DeepInfraProvider](/api/Vercel.AI.DeepInfra/DeepInfraProvider/), [DeepSeekProvider](/api/Vercel.AI.DeepSeek/DeepSeekProvider/), [DeepgramProvider](/api/Vercel.AI.Deepgram/DeepgramProvider/), [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/), [FalProvider](/api/Vercel.AI.Fal/FalProvider/), [FireworksProvider](/api/Vercel.AI.Fireworks/FireworksProvider/), [FishAudioProvider](/api/Vercel.AI.FishAudio/FishAudioProvider/), [GladiaProvider](/api/Vercel.AI.Gladia/GladiaProvider/), [GmiCloudProvider](/api/Vercel.AI.GmiCloud/GmiCloudProvider/), [GroqProvider](/api/Vercel.AI.Groq/GroqProvider/), [HeyGenProvider](/api/Vercel.AI.HeyGen/HeyGenProvider/), [HuggingFaceProvider](/api/Vercel.AI.HuggingFace/HuggingFaceProvider/), [HumeProvider](/api/Vercel.AI.Hume/HumeProvider/), [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/), [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/), [LiquidProvider](/api/Vercel.AI.Liquid/LiquidProvider/), [LumaProvider](/api/Vercel.AI.Luma/LumaProvider/), [MetaProvider](/api/Vercel.AI.Meta/MetaProvider/), [MoonshotProvider](/api/Vercel.AI.Moonshot/MoonshotProvider/), [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/), [PerplexityProvider](/api/Vercel.AI.Perplexity/PerplexityProvider/), [ProdiaProvider](/api/Vercel.AI.Prodia/ProdiaProvider/), [QuiverAIProvider](/api/Vercel.AI.QuiverAI/QuiverAIProvider/), [ReplicateProvider](/api/Vercel.AI.Replicate/ReplicateProvider/), [RevAIProvider](/api/Vercel.AI.RevAI/RevAIProvider/), [SubquadraticProvider](/api/Vercel.AI.Subquadratic/SubquadraticProvider/), [TencentProvider](/api/Vercel.AI.Tencent/TencentProvider/), [TogetherAIProvider](/api/Vercel.AI.TogetherAI/TogetherAIProvider/), [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/), [VoyageProvider](/api/Vercel.AI.Voyage/VoyageProvider/), [XaiProvider](/api/Vercel.AI.Xai/XaiProvider/), [ZaiProvider](/api/Vercel.AI.Zai/ZaiProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L19)

## Constructors

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider__ctor_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider__ctor_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpClient_"></a>

### OpenAICompatibleProvider(OpenAICompatibleOptions, HttpClient)


```csharp
public OpenAICompatibleProvider(OpenAICompatibleOptions options, HttpClient httpClient)
```


Creates a provider. The caller owns `httpClient`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L24)

## Properties

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Http_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Http"></a>

### Http


```csharp
public ProviderHttp Http { get; }
```


HTTP helper used by the models.

**Value:** [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L36)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Options_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Options"></a>

### Options


```csharp
public OpenAICompatibleOptions Options { get; }
```


Options used to build requests.

**Value:** [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L33)

## Methods

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ChatUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ChatUri_System_String_"></a>

### ChatUri(string)


```csharp
public Uri ChatUri(string modelId)
```


Chat Completions URL for a model. Azure deployment routes include the model id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L593)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CompletionModel_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CompletionModel_System_String_"></a>

### CompletionModel(string)


```csharp
public virtual OpenAICompatibleCompletionLanguageModel CompletionModel(string modelId)
```


Creates a legacy Completions model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenAICompatibleCompletionLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleCompletionLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L53)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CompletionsUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CompletionsUri_System_String_"></a>

### CompletionsUri(string)


```csharp
public Uri CompletionsUri(string modelId)
```


Completions URL.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L604)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Create_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions, HttpMessageHandler?)


```csharp
public static OpenAICompatibleProvider Create(OpenAICompatibleOptions options, HttpMessageHandler? handler = null)
```


Creates a provider with an [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) that uses `handler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [OpenAICompatibleProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L81)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateChatModel_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateChatModel_System_String_"></a>

### CreateChatModel(string)


```csharp
public virtual OpenAICompatibleLanguageModel CreateChatModel(string modelId)
```


Creates a chat model. Providers override this when support differs by model id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenAICompatibleLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L47)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateHeadersAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateHeadersAsync_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `CreateHeadersAsync(IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<Dictionary<string, string?>> CreateHeadersAsync(IReadOnlyDictionary<string, string?>? callHeaders, CancellationToken cancellationToken = default)
```


Resolves the API key for this request and builds headers. `callHeaders` override them.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `callHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;Dictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L110)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateHeadersAsync_System_Threading_CancellationToken_"></a>

### CreateHeadersAsync(CancellationToken)


```csharp
public Task<Dictionary<string, string?>> CreateHeadersAsync(CancellationToken cancellationToken = default)
```


Resolves the API key and builds request headers.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;Dictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L100)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateHeadersForSerialization_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_CreateHeadersForSerialization"></a>

### CreateHeadersForSerialization()


```csharp
public Dictionary<string, string?> CreateHeadersForSerialization()
```


Builds the headers for a workflow boundary (`[WORKFLOW_SERIALIZE]`). Upstream resolves with
`resolveWith`, which keeps a synchronous credential synchronous. A credential that resolves
asynchronously cannot cross the boundary, so this throws for it.

**Returns:** [Dictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L177)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_EmbeddingModel_System_String_"></a>

### EmbeddingModel(string)


```csharp
public override IEmbeddingModel EmbeddingModel(string modelId)
```


Returns an embedding model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L59)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_EmbeddingsUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_EmbeddingsUri_System_String_"></a>

### EmbeddingsUri(string)


```csharp
public Uri EmbeddingsUri(string modelId)
```


Embeddings URL.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L615)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_GetBinaryAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_GetBinaryAsync_System_Uri_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `GetBinaryAsync(Uri, IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<OpenAICompatibleBinaryResponse> GetBinaryAsync(Uri uri, IReadOnlyDictionary<string, string?>? headers, CancellationToken cancellationToken)
```


Downloads raw bytes.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OpenAICompatibleBinaryResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L396)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImageModel_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImageModel_System_String_"></a>

### ImageModel(string)


```csharp
public override IImageModel ImageModel(string modelId)
```


Returns an image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L70)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImagesEditsUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImagesEditsUri"></a>

### ImagesEditsUri()


```csharp
public Uri ImagesEditsUri()
```


Image edits URL.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L635)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImagesUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ImagesUri"></a>

### ImagesUri()


```csharp
public Uri ImagesUri()
```


Images URL.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L626)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_LanguageModel_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_LanguageModel_System_String_"></a>

### LanguageModel(string)


```csharp
public override ILanguageModel LanguageModel(string modelId)
```


Returns a language model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L41)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostBinaryAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostBinaryAsync_System_Uri_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `PostBinaryAsync(Uri, string, IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<OpenAICompatibleBinaryResponse> PostBinaryAsync(Uri uri, string json, IReadOnlyDictionary<string, string?>? headers, CancellationToken cancellationToken)
```


Posts JSON and returns the raw response bytes.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OpenAICompatibleBinaryResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L412)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostJsonAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostJsonAsync_System_Uri_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `PostJsonAsync(Uri, string, IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<ProviderTextResponse> PostJsonAsync(Uri uri, string json, IReadOnlyDictionary<string, string?>? headers, CancellationToken cancellationToken)
```


Posts JSON and rewrites the provider error message when one is available.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ProviderTextResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L237)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostMultipartAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostMultipartAsync_System_Uri_System_Net_Http_MultipartFormDataContent_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `PostMultipartAsync(Uri, MultipartFormDataContent, IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<ProviderTextResponse> PostMultipartAsync(Uri uri, MultipartFormDataContent content, IReadOnlyDictionary<string, string?>? headers, CancellationToken cancellationToken)
```


Posts multipart form data and rewrites the provider error message when one is available.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `content` | [MultipartFormDataContent](https://learn.microsoft.com/dotnet/api/system.net.http.multipartformdatacontent) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ProviderTextResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L382)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostSseAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_PostSseAsync_System_Uri_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `PostSseAsync(Uri, string, IReadOnlyDictionary<string, string?>?, CancellationToken)`


```csharp
public Task<OpenAICompatibleSseResponse> PostSseAsync(Uri uri, string json, IReadOnlyDictionary<string, string?>? headers, CancellationToken cancellationToken)
```


Posts JSON and opens an SSE response. The caller disposes the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OpenAICompatibleSseResponse&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L286)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_RerankUri_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_RerankUri"></a>

### RerankUri()


```csharp
public Uri RerankUri()
```


Rerank URL.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L644)

<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ResolveApiKeyAsync_"></a>
<a id="Vercel_AI_OpenAICompatible_OpenAICompatibleProvider_ResolveApiKeyAsync_System_Threading_CancellationToken_"></a>

### ResolveApiKeyAsync(CancellationToken)


```csharp
protected virtual Task<string?> ResolveApiKeyAsync(CancellationToken cancellationToken)
```


Resolves the API key. A missing key is omitted unless [RequireApiKey](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_RequireApiKey) is set.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAICompatible/OpenAICompatibleProvider.cs#L191)
