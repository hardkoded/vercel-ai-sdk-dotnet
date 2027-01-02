---
title: "MetaProvider"
description: "Meta Model API provider at https://api.meta.ai/v1. LanguageModel(string) returns the Responses API model and ImageModel(string) the image model. Maps to crea..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaProvider"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaProvider"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider
```


Meta Model API provider at `https://api.meta.ai/v1`. [LanguageModel(string)](#Vercel_AI_Meta_MetaProvider_LanguageModel_System_String_) returns the Responses
API model and [ImageModel(string)](#Vercel_AI_Meta_MetaProvider_ImageModel_System_String_) the image model. Maps to `createMeta` in `meta-provider.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L17)

## Constructors

<a id="Vercel_AI_Meta_MetaProvider__ctor_"></a>
<a id="Vercel_AI_Meta_MetaProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### MetaProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public MetaProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L31)

## Fields

<a id="Vercel_AI_Meta_MetaProvider_ApiKeyVariable"></a>

### ApiKeyVariable


```csharp
public const string ApiKeyVariable = "META_API_KEY"
```


Environment variable for the API key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L26)

<a id="Vercel_AI_Meta_MetaProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.meta.ai/v1"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L23)

<a id="Vercel_AI_Meta_MetaProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "meta"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L20)

## Methods

<a id="Vercel_AI_Meta_MetaProvider_Create_"></a>
<a id="Vercel_AI_Meta_MetaProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static MetaProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider. Pass a handler from tests.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [MetaProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L123)

<a id="Vercel_AI_Meta_MetaProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Meta_MetaProvider_EmbeddingModel_System_String_"></a>

### EmbeddingModel(string)


```csharp
public override IEmbeddingModel EmbeddingModel(string modelId)
```


Meta does not provide embedding models.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

**Exceptions**

| Type | Condition |
| --- | --- |
| [NoSuchModelError](/api/Vercel.AI.Util/NoSuchModelError/) | Always. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L119)

<a id="Vercel_AI_Meta_MetaProvider_ExperimentalRealtime_"></a>
<a id="Vercel_AI_Meta_MetaProvider_ExperimentalRealtime_System_String_"></a>

### ExperimentalRealtime(string)


```csharp
public MetaRealtimeModel ExperimentalRealtime(string modelId)
```


Creates a Meta speech-to-speech model for realtime voice conversations over a server-owned WebSocket. Maps to
`experimental_realtime`. The provider id is `meta.realtime`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaRealtimeModel](/api/Vercel.AI.Meta/MetaRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L102)

<a id="Vercel_AI_Meta_MetaProvider_Image_"></a>
<a id="Vercel_AI_Meta_MetaProvider_Image_System_String_"></a>

### Image(string)


```csharp
public MetaImageModel Image(string modelId)
```


Creates a Meta model for image generation and editing. Same as [ImageModel(string)](#Vercel_AI_Meta_MetaProvider_ImageModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaImageModel](/api/Vercel.AI.Meta/MetaImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L69)

<a id="Vercel_AI_Meta_MetaProvider_ImageModel_"></a>
<a id="Vercel_AI_Meta_MetaProvider_ImageModel_System_String_"></a>

### ImageModel(string)


```csharp
public override IImageModel ImageModel(string modelId)
```


Creates a Meta model for image generation and editing. The provider id is `meta.image`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L66)

<a id="Vercel_AI_Meta_MetaProvider_LanguageModel_"></a>
<a id="Vercel_AI_Meta_MetaProvider_LanguageModel_System_String_"></a>

### LanguageModel(string)


```csharp
public override ILanguageModel LanguageModel(string modelId)
```


Creates a Meta model for text generation using the Responses API. The provider id is `meta.responses`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L60)

<a id="Vercel_AI_Meta_MetaProvider_RealtimeModel_"></a>
<a id="Vercel_AI_Meta_MetaProvider_RealtimeModel_System_String_"></a>

### RealtimeModel(string)


```csharp
public override IRealtimeModel RealtimeModel(string modelId)
```


Returns a realtime model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L115)

<a id="Vercel_AI_Meta_MetaProvider_Responses_"></a>
<a id="Vercel_AI_Meta_MetaProvider_Responses_System_String_"></a>

### Responses(string)


```csharp
public MetaResponsesLanguageModel Responses(string modelId)
```


Creates a Meta model for text generation using the Responses API. The provider id is `meta.responses`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaResponsesLanguageModel](/api/Vercel.AI.Meta/MetaResponsesLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L63)

<a id="Vercel_AI_Meta_MetaProvider_Video_"></a>
<a id="Vercel_AI_Meta_MetaProvider_Video_System_String_"></a>

### Video(string)


```csharp
public MetaVideoModel Video(string modelId)
```


Creates a Meta model for video generation. Same as [VideoModel(string)](#Vercel_AI_Meta_MetaProvider_VideoModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoModel](/api/Vercel.AI.Meta/MetaVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L84)

<a id="Vercel_AI_Meta_MetaProvider_VideoModel_"></a>
<a id="Vercel_AI_Meta_MetaProvider_VideoModel_System_String_"></a>

### VideoModel(string)


```csharp
public override IVideoModel VideoModel(string modelId)
```


Creates a Meta model for video generation. The provider id is `meta.video`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaProvider.cs#L81)
