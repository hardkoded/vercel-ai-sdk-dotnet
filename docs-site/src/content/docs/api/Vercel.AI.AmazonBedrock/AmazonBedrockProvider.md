---
title: "AmazonBedrockProvider"
description: "Amazon Bedrock Converse provider."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockProvider"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockProvider : ProviderBase, IFileStoreProvider, ISkillStoreProvider
```


Amazon Bedrock Converse provider.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L83)

## Constructors

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider__ctor_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_AmazonBedrock_AmazonBedrockOptions_"></a>

### AmazonBedrockProvider(HttpClient, AmazonBedrockOptions?)


```csharp
public AmazonBedrockProvider(HttpClient httpClient, AmazonBedrockOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [AmazonBedrockOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L92)

## Fields

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_ProviderName"></a>

### ProviderName


```csharp
public const string ProviderName = "amazon-bedrock"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L86)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Http_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Http"></a>

### Http


```csharp
public ProviderHttp Http { get; }
```


HTTP helper.

**Value:** [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L111)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_HttpClient_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_HttpClient"></a>

### HttpClient


```csharp
public HttpClient HttpClient { get; }
```


HTTP client that receives the signed request.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L108)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Options_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Options"></a>

### Options


```csharp
public AmazonBedrockOptions Options { get; }
```


Options.

**Value:** [AmazonBedrockOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L101)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Tools_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Tools"></a>

### Tools


```csharp
public IReadOnlyDictionary<string, Func<Tool>> Tools { get; }
```


The Anthropic provider tool factories, usable on Anthropic models. Maps to `provider.tools`.

**Value:** [IReadOnlyDictionary&lt;string, Func&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L89)

## Methods

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_AddHeadersAsync_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_AddHeadersAsync_System_Net_Http_HttpRequestMessage_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_String___System_Threading_CancellationToken_"></a>

### `AddHeadersAsync(HttpRequestMessage, IEnumerable<KeyValuePair<string, string?>>?, CancellationToken)`


```csharp
public Task AddHeadersAsync(HttpRequestMessage request, IEnumerable<KeyValuePair<string, string?>>? callHeaders, CancellationToken cancellationToken)
```


Adds the provider headers, then [HeadersProvider](/api/Vercel.AI.AmazonBedrock/AmazonBedrockOptions/#Vercel_AI_AmazonBedrock_AmazonBedrockOptions_HeadersProvider), then the call headers
(which win; a null value drops the header), then the `ai-sdk-amazon-bedrock` user agent. Call before signing.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `request` | [HttpRequestMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httprequestmessage) |  |
| `callHeaders` | [IEnumerable&lt;KeyValuePair&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L149)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Create_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Create_Vercel_AI_AmazonBedrock_AmazonBedrockOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(AmazonBedrockOptions?, HttpMessageHandler?)


```csharp
public static AmazonBedrockProvider Create(AmazonBedrockOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [AmazonBedrockOptions](/api/Vercel.AI.AmazonBedrock/AmazonBedrockOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [AmazonBedrockProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L260)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L280)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_EmbeddingModel_System_String_Vercel_AI_AmazonBedrock_AmazonBedrockEmbeddingModelSettings_"></a>

### EmbeddingModel(string, AmazonBedrockEmbeddingModelSettings?)


```csharp
public AmazonBedrockEmbeddingModel EmbeddingModel(string modelId, AmazonBedrockEmbeddingModelSettings? settings)
```


Creates an embedding model with `settings`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AmazonBedrockEmbeddingModelSettings](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModelSettings/) |  |

**Returns:** [AmazonBedrockEmbeddingModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L298)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Image_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_Image_System_String_"></a>

### Image(string)


```csharp
public AmazonBedrockImageModel Image(string modelId)
```


Creates an image model. Same as [ImageModel(string)](#Vercel_AI_AmazonBedrock_AmazonBedrockProvider_ImageModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AmazonBedrockImageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L288)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_ImageModel_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_ImageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L284)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_LanguageModel_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L272)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_LanguageModel_System_String_Vercel_AI_AmazonBedrock_AmazonBedrockChatModelSettings_"></a>

### LanguageModel(string, AmazonBedrockChatModelSettings?)


```csharp
public AmazonBedrockLanguageModel LanguageModel(string modelId, AmazonBedrockChatModelSettings? settings)
```


Creates a language model with `settings`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AmazonBedrockChatModelSettings](/api/Vercel.AI.AmazonBedrock/AmazonBedrockChatModelSettings/) |  |

**Returns:** [AmazonBedrockLanguageModel](/api/Vercel.AI.AmazonBedrock/AmazonBedrockLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L292)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_RerankingModel_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockProvider_RerankingModel_System_String_"></a>

### RerankingModel(string)


```csharp
public override IRerankingModel RerankingModel(string modelId)
```


Returns a reranking model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IRerankingModel](/api/Vercel.AI.Provider/IRerankingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockProvider.cs#L276)
