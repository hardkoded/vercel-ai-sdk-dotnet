---
title: "AzureOpenAIProvider"
description: "Azure OpenAI provider. Calls use the /openai/v1 routes and the api-key header, or the deployments routes when UseDeploymentBasedUrls is set."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureOpenAIProvider"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureOpenAIProvider"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureOpenAIProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider
```


Azure OpenAI provider. Calls use the `/openai/v1` routes and the `api-key` header, or the
deployments routes when [UseDeploymentBasedUrls](/api/Vercel.AI.Azure/AzureOpenAIOptions/#Vercel_AI_Azure_AzureOpenAIOptions_UseDeploymentBasedUrls) is set.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L92)

## Constructors

<a id="Vercel_AI_Azure_AzureOpenAIProvider__ctor_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_Azure_AzureOpenAIOptions_"></a>

### AzureOpenAIProvider(HttpClient, AzureOpenAIOptions?)


```csharp
public AzureOpenAIProvider(HttpClient httpClient, AzureOpenAIOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [AzureOpenAIOptions](/api/Vercel.AI.Azure/AzureOpenAIOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L106)

## Fields

<a id="Vercel_AI_Azure_AzureOpenAIProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "azure"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L95)

## Methods

<a id="Vercel_AI_Azure_AzureOpenAIProvider_ChatModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_ChatModel_System_String_Vercel_AI_Azure_AzureOpenAILanguageModelSettings_"></a>

### ChatModel(string, AzureOpenAILanguageModelSettings?)


```csharp
public OpenAIChatLanguageModel ChatModel(string deploymentId, AzureOpenAILanguageModelSettings? settings)
```


Chat model for a deployment. The optional model ID is used for reported identity and capability
detection; requests always use the deployment ID.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AzureOpenAILanguageModelSettings](/api/Vercel.AI.Azure/AzureOpenAILanguageModelSettings/) |  |

**Returns:** [OpenAIChatLanguageModel](/api/Vercel.AI.OpenAI/OpenAIChatLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L337)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_CompletionModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_CompletionModel_System_String_Vercel_AI_Azure_AzureOpenAILanguageModelSettings_"></a>

### CompletionModel(string, AzureOpenAILanguageModelSettings?)


```csharp
public OpenAICompatibleCompletionLanguageModel CompletionModel(string deploymentId, AzureOpenAILanguageModelSettings? settings)
```


Completion model for a deployment. The optional model ID is used for reported identity;
requests always use the deployment ID.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AzureOpenAILanguageModelSettings](/api/Vercel.AI.Azure/AzureOpenAILanguageModelSettings/) |  |

**Returns:** [OpenAICompatibleCompletionLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleCompletionLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L369)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_Create_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_Create_Vercel_AI_Azure_AzureOpenAIOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(AzureOpenAIOptions?, HttpMessageHandler?)


```csharp
public static AzureOpenAIProvider Create(AzureOpenAIOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [AzureOpenAIOptions](/api/Vercel.AI.Azure/AzureOpenAIOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [AzureOpenAIProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L267)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_DeepSeek_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_DeepSeek_System_String_"></a>

### DeepSeek(string)


```csharp
public DeepSeekChatLanguageModel DeepSeek(string deploymentName)
```


Azure-hosted DeepSeek chat model for a deployment. Images are sent as URLs when they are `http` or
`https`. The provider id is `azure.deepseek`. Maps to `deepseek` (`createDeepSeekModel`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [DeepSeekChatLanguageModel](/api/Vercel.AI.DeepSeek/DeepSeekChatLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L349)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_EmbeddingModel_System_String_"></a>

### EmbeddingModel(string)


```csharp
public override IEmbeddingModel EmbeddingModel(string deploymentId)
```


Embedding model. Azure OpenAI embeddings accept up to 300,000 input bytes in one call, as
[OpenAIEmbeddingModel](/api/Vercel.AI.OpenAI/OpenAIEmbeddingModel/) does. Maps to `embedding`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L386)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_Image_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_Image_System_String_"></a>

### Image(string)


```csharp
public AzureImageModel Image(string deploymentId)
```


Image model. MAI-Image models use the MAI image API by default; other IDs use OpenAI. Override with
`providerOptions.azure.api`. Maps to `image`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AzureImageModel](/api/Vercel.AI.Azure/AzureImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L398)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_ImageModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_ImageModel_System_String_"></a>

### ImageModel(string)


```csharp
public override IImageModel ImageModel(string deploymentId)
```


Image model. Alias of [Image(string)](#Vercel_AI_Azure_AzureOpenAIProvider_Image_System_String_). Maps to `imageModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L404)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_LanguageModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L307)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_LanguageModel_System_String_Vercel_AI_Azure_AzureOpenAILanguageModelSettings_"></a>

### LanguageModel(string, AzureOpenAILanguageModelSettings?)


```csharp
public OpenAIResponsesLanguageModel LanguageModel(string deploymentId, AzureOpenAILanguageModelSettings? settings)
```


Responses API model, like [ResponsesModel(string)](#Vercel_AI_Azure_AzureOpenAIProvider_ResponsesModel_System_String_). The optional model ID in
`settings` is used for reported identity and capability detection.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AzureOpenAILanguageModelSettings](/api/Vercel.AI.Azure/AzureOpenAILanguageModelSettings/) |  |

**Returns:** [OpenAIResponsesLanguageModel](/api/Vercel.AI.OpenAI/OpenAIResponsesLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L298)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_ResponsesModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_ResponsesModel_System_String_"></a>

### ResponsesModel(string)


```csharp
public OpenAIResponsesLanguageModel ResponsesModel(string modelId)
```


Responses API model. The provider id is `azure.responses`.
Options are read from the `azure` provider options and fall back to `openai`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenAIResponsesLanguageModel](/api/Vercel.AI.OpenAI/OpenAIResponsesLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L316)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_ResponsesModel_System_String_Vercel_AI_Azure_AzureOpenAILanguageModelSettings_"></a>

### ResponsesModel(string, AzureOpenAILanguageModelSettings?)


```csharp
public OpenAIResponsesLanguageModel ResponsesModel(string deploymentId, AzureOpenAILanguageModelSettings? settings)
```


Responses API model for a deployment. The optional model ID is used for reported identity and
capability detection; requests always use the deployment ID.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [AzureOpenAILanguageModelSettings](/api/Vercel.AI.Azure/AzureOpenAILanguageModelSettings/) |  |

**Returns:** [OpenAIResponsesLanguageModel](/api/Vercel.AI.OpenAI/OpenAIResponsesLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L325)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_Speech_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_Speech_System_String_"></a>

### Speech(string)


```csharp
public AzureSpeechModel Speech(string deploymentId)
```


Speech model. MAI-Voice models use the Azure Speech API and every other model uses the Azure OpenAI speech API;
`providerOptions.azure.api` overrides that for a call. The provider id is `azure.speech`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AzureSpeechModel](/api/Vercel.AI.Azure/AzureSpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L413)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_SpeechModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_SpeechModel_System_String_"></a>

### SpeechModel(string)


```csharp
public override ISpeechModel SpeechModel(string modelId)
```


Speech model. Alias of [Speech(string)](#Vercel_AI_Azure_AzureOpenAIProvider_Speech_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L429)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_Transcription_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_Transcription_System_String_"></a>

### Transcription(string)


```csharp
public AzureTranscriptionModel Transcription(string deploymentId)
```


Transcription model. MAI-Transcribe models use the Speech API and MAI-Transcribe-2-Streaming the MAI realtime API
by default; other deployment names use the Azure OpenAI transcription API. Maps to `transcription`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `deploymentId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AzureTranscriptionModel](/api/Vercel.AI.Azure/AzureTranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L438)

<a id="Vercel_AI_Azure_AzureOpenAIProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_Azure_AzureOpenAIProvider_TranscriptionModel_System_String_"></a>

### TranscriptionModel(string)


```csharp
public override ITranscriptionModel TranscriptionModel(string modelId)
```


Transcription model. Alias of [Transcription(string)](#Vercel_AI_Azure_AzureOpenAIProvider_Transcription_System_String_). Maps to `transcriptionModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureOpenAIProvider.cs#L491)
