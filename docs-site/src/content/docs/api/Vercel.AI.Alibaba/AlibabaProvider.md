---
title: "AlibabaProvider"
description: "Alibaba provider. OpenAI Chat Completions compatible at https://dashscope-intl.aliyuncs.com/compatible-mode/v1."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaProvider"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaProvider"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaProvider : OpenAICompatibleProvider
```


Alibaba provider. OpenAI Chat Completions compatible at `https://dashscope-intl.aliyuncs.com/compatible-mode/v1`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L39)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaProvider__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### AlibabaProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public AlibabaProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider. Pass [AlibabaProviderSettings](/api/Vercel.AI.Alibaba/AlibabaProviderSettings/) to set the embedding origin or turn streaming usage off.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L57)

## Fields

<a id="Vercel_AI_Alibaba_AlibabaProvider_ApiKeyVariable"></a>

### ApiKeyVariable


```csharp
public const string ApiKeyVariable = "ALIBABA_API_KEY"
```


Environment variable for the API key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L48)

<a id="Vercel_AI_Alibaba_AlibabaProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://dashscope-intl.aliyuncs.com/compatible-mode/v1"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L45)

<a id="Vercel_AI_Alibaba_AlibabaProvider_DefaultEmbeddingBaseUrl"></a>

### DefaultEmbeddingBaseUrl


```csharp
public const string DefaultEmbeddingBaseUrl = "https://dashscope-intl.aliyuncs.com/api/v1"
```


Default native DashScope embedding origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L51)

<a id="Vercel_AI_Alibaba_AlibabaProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "alibaba"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L42)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaProvider_ChatModel_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_ChatModel_System_String_"></a>

### ChatModel(string)


```csharp
public OpenAICompatibleLanguageModel ChatModel(string modelId)
```


Creates a chat model for text generation. Maps to `chatModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenAICompatibleLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L67)

<a id="Vercel_AI_Alibaba_AlibabaProvider_Create_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static AlibabaProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider. Pass a handler from tests.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [AlibabaProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L115)

<a id="Vercel_AI_Alibaba_AlibabaProvider_Embedding_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_Embedding_System_String_"></a>

### Embedding(string)


```csharp
public AlibabaEmbeddingModel Embedding(string modelId)
```


Creates a model for text embeddings. Maps to `embedding`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AlibabaEmbeddingModel](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L79)

<a id="Vercel_AI_Alibaba_AlibabaProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L73)

<a id="Vercel_AI_Alibaba_AlibabaProvider_Video_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_Video_System_String_"></a>

### Video(string)


```csharp
public IVideoModel Video(string modelId)
```


Creates a model for video generation. Same as [VideoModel(string)](#Vercel_AI_Alibaba_AlibabaProvider_VideoModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L99)

<a id="Vercel_AI_Alibaba_AlibabaProvider_VideoModel_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProvider_VideoModel_System_String_"></a>

### VideoModel(string)


```csharp
public override IVideoModel VideoModel(string modelId)
```


Creates a model for video generation. The provider id is `alibaba.video`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L93)
