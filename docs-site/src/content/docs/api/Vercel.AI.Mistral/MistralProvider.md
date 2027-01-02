---
title: "MistralProvider"
description: "Mistral provider. OpenAI Chat Completions compatible at https://api.mistral.ai/v1."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralProvider"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralProvider"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralProvider : ProviderBase, IFileStoreProvider, ISkillStoreProvider
```


Mistral provider. OpenAI Chat Completions compatible at `https://api.mistral.ai/v1`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L24)

## Constructors

<a id="Vercel_AI_Mistral_MistralProvider__ctor_"></a>
<a id="Vercel_AI_Mistral_MistralProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### MistralProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public MistralProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L38)

## Fields

<a id="Vercel_AI_Mistral_MistralProvider_ApiKeyVariable"></a>

### ApiKeyVariable


```csharp
public const string ApiKeyVariable = "MISTRAL_API_KEY"
```


Environment variable for the API key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L35)

<a id="Vercel_AI_Mistral_MistralProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.mistral.ai/v1"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L32)

<a id="Vercel_AI_Mistral_MistralProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "mistral"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L29)

## Properties

<a id="Vercel_AI_Mistral_MistralProvider_ExperimentalRealtime_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_ExperimentalRealtime"></a>

### ExperimentalRealtime


```csharp
public MistralRealtimeFactory ExperimentalRealtime { get; }
```


Creates Mistral voice agent models and manages their sessions. Maps to `experimental_realtime`.

**Value:** [MistralRealtimeFactory](/api/Vercel.AI.Mistral/MistralRealtimeFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L54)

<a id="Vercel_AI_Mistral_MistralProvider_Options_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_Options"></a>

### Options


```csharp
public OpenAICompatibleOptions Options { get; }
```


Options used to build requests.

**Value:** [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L51)

## Methods

<a id="Vercel_AI_Mistral_MistralProvider_Chat_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_Chat_System_String_"></a>

### Chat(string)


```csharp
public MistralChatLanguageModel Chat(string modelId)
```


Creates a Chat Completions model. Maps to `chat`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MistralChatLanguageModel](/api/Vercel.AI.Mistral/MistralChatLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L72)

<a id="Vercel_AI_Mistral_MistralProvider_Conversation_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_Conversation_System_String_"></a>

### Conversation(string)


```csharp
public MistralConversationLanguageModel Conversation(string modelId)
```


Creates a model that uses the Conversations API, with support for web search. Maps to `conversation`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MistralConversationLanguageModel](/api/Vercel.AI.Mistral/MistralConversationLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L78)

<a id="Vercel_AI_Mistral_MistralProvider_Create_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static MistralProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider. Pass a handler from tests.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [MistralProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L57)

<a id="Vercel_AI_Mistral_MistralProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L84)

<a id="Vercel_AI_Mistral_MistralProvider_LanguageModel_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L69)

<a id="Vercel_AI_Mistral_MistralProvider_RealtimeModel_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_RealtimeModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L96)

<a id="Vercel_AI_Mistral_MistralProvider_SpeechModel_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_SpeechModel_System_String_"></a>

### SpeechModel(string)


```csharp
public override ISpeechModel SpeechModel(string modelId)
```


Returns a speech model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L88)

<a id="Vercel_AI_Mistral_MistralProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_Mistral_MistralProvider_TranscriptionModel_System_String_"></a>

### TranscriptionModel(string)


```csharp
public override ITranscriptionModel TranscriptionModel(string modelId)
```


Returns a transcription model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralProvider.cs#L92)
