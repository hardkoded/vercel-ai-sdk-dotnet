---
title: "TopazProvider"
description: "Topaz provider."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazProvider"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazProvider"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider
```


Topaz provider.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L22)

## Constructors

<a id="Vercel_AI_Topaz_TopazProvider__ctor_"></a>
<a id="Vercel_AI_Topaz_TopazProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a>

### TopazProvider(HttpClient, OpenAICompatibleOptions?, int?, int?)


```csharp
public TopazProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null, int? pollIntervalMillis = null, int? pollTimeoutMillis = null)
```


Creates a provider. The poll settings apply to every image model it creates.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `pollIntervalMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `pollTimeoutMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L41)

## Fields

<a id="Vercel_AI_Topaz_TopazProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.topazlabs.com"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L28)

<a id="Vercel_AI_Topaz_TopazProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "topaz"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L25)

<a id="Vercel_AI_Topaz_TopazProvider_Version"></a>

### Version


```csharp
public static readonly string Version
```


Package version. Maps to the upstream `VERSION` export.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L31)

## Properties

<a id="Vercel_AI_Topaz_TopazProvider_Default_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_Default"></a>

### Default


```csharp
public static TopazProvider Default { get; }
```


Provider that reads `TOPAZ_API_KEY` when a request is made. Maps to `topaz`.

**Value:** [TopazProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L38)

<a id="Vercel_AI_Topaz_TopazProvider_HttpClient_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_HttpClient"></a>

### HttpClient


```csharp
public HttpClient HttpClient { get; }
```


HTTP client used for submit, poll, cancel, and download requests.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L55)

<a id="Vercel_AI_Topaz_TopazProvider_PollIntervalMillis_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_PollIntervalMillis"></a>

### PollIntervalMillis


```csharp
public int? PollIntervalMillis { get; }
```


Poll interval in milliseconds between status checks. Null uses 2000ms.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L58)

<a id="Vercel_AI_Topaz_TopazProvider_PollTimeoutMillis_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_PollTimeoutMillis"></a>

### PollTimeoutMillis


```csharp
public int? PollTimeoutMillis { get; }
```


Overall timeout in milliseconds for polling before giving up. Null uses 600000ms (10 minutes).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L61)

## Methods

<a id="Vercel_AI_Topaz_TopazProvider_Create_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?, int?, int?)


```csharp
public static TopazProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null, int? pollIntervalMillis = null, int? pollTimeoutMillis = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) | Provider options. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | Optional message handler. The provider follows redirects by hand so a download cannot send the API key to another host. For that reason it sets `AllowAutoRedirect = false` on a supplied [HttpClientHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpclienthandler) or (on .NET 5 and later) `SocketsHttpHandler`, including one wrapped in [DelegatingHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler)s. This changes the handler you pass, and it throws if the handler has already sent a request. Any other handler type that exposes a public settable `bool AllowAutoRedirect` property is changed by reflection. Any remaining handler is left as is. It must not follow redirects on its own. |
| `pollIntervalMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Poll interval in milliseconds between status checks. |
| `pollTimeoutMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Overall polling timeout in milliseconds. |

**Returns:** [TopazProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L97)

<a id="Vercel_AI_Topaz_TopazProvider_Create_Vercel_AI_Topaz_TopazProviderSettings_System_Net_Http_HttpMessageHandler_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a>

### Create(TopazProviderSettings?, HttpMessageHandler?, int?, int?)


```csharp
public static TopazProvider Create(TopazProviderSettings? settings, HttpMessageHandler? handler = null, int? pollIntervalMillis = null, int? pollTimeoutMillis = null)
```


Creates a provider from [TopazProviderSettings](/api/Vercel.AI.Topaz/TopazProviderSettings/). Maps to `createTopaz`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `settings` | [TopazProviderSettings](/api/Vercel.AI.Topaz/TopazProviderSettings/) | Provider settings. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | Optional message handler, as on the `OpenAICompatibleOptions` overload. |
| `pollIntervalMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Poll interval in milliseconds between status checks. |
| `pollTimeoutMillis` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Overall polling timeout in milliseconds. |

**Returns:** [TopazProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L80)

<a id="Vercel_AI_Topaz_TopazProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L70)

<a id="Vercel_AI_Topaz_TopazProvider_Image_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_Image_System_String_"></a>

### Image(string)


```csharp
public IImageModel Image(string modelId)
```


Creates an image model. Same as [ImageModel(string)](#Vercel_AI_Topaz_TopazProvider_ImageModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L183)

<a id="Vercel_AI_Topaz_TopazProvider_ImageModel_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_ImageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L180)

<a id="Vercel_AI_Topaz_TopazProvider_LanguageModel_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L64)

<a id="Vercel_AI_Topaz_TopazProvider_Video_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_Video_System_String_"></a>

### Video(string)


```csharp
public IVideoModel Video(string modelId)
```


Creates a video model. Same as [VideoModel(string)](#Vercel_AI_Topaz_TopazProvider_VideoModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L189)

<a id="Vercel_AI_Topaz_TopazProvider_VideoModel_"></a>
<a id="Vercel_AI_Topaz_TopazProvider_VideoModel_System_String_"></a>

### VideoModel(string)


```csharp
public override IVideoModel VideoModel(string modelId)
```


Returns a video model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L186)
