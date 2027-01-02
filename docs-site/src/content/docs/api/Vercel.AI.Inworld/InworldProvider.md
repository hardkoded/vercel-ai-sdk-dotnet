---
title: "InworldProvider"
description: "Inworld provider. Maps to createInworld in inworld-provider.ts. The API key is the Base64 credential copied from the Inworld Portal and is sent verbatim as A..."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldProvider"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldProvider"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider
```


Inworld provider. Maps to `createInworld` in `inworld-provider.ts`. The API key is the Base64 credential
copied from the Inworld Portal and is sent verbatim as `Authorization: Basic`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L19)

## Constructors

<a id="Vercel_AI_Inworld_InworldProvider__ctor_"></a>
<a id="Vercel_AI_Inworld_InworldProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### InworldProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public InworldProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L34)

## Fields

<a id="Vercel_AI_Inworld_InworldProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.inworld.ai"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L25)

<a id="Vercel_AI_Inworld_InworldProvider_DefaultTranscriptionModelId"></a>

### DefaultTranscriptionModelId


```csharp
public const string DefaultTranscriptionModelId = "inworld/inworld-stt-1"
```


Default transcription model id. Maps to `DEFAULT_TRANSCRIPTION_MODEL_ID`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L31)

<a id="Vercel_AI_Inworld_InworldProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "inworld"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L22)

<a id="Vercel_AI_Inworld_InworldProvider_ProviderOptionsKey"></a>

### ProviderOptionsKey


```csharp
public const string ProviderOptionsKey = "inworld"
```


Key of the Inworld entry in provider options.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L28)

## Properties

<a id="Vercel_AI_Inworld_InworldProvider_ErrorSchema_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_ErrorSchema"></a>

### ErrorSchema


```csharp
public static JsonObject ErrorSchema { get; }
```


Schema of an Inworld error body. Maps to `inworldErrorDataSchema`: a gRPC-style `{ code, message, details }`.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L38)

## Methods

<a id="Vercel_AI_Inworld_InworldProvider_Call_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_Call_System_String_"></a>

### Call(string)


```csharp
public InworldProviderCallResult Call(string modelId)
```


Call form of the provider, `provider('inworld-tts-2')` upstream. C# has no callable objects, so it is a method.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [InworldProviderCallResult](/api/Vercel.AI.Inworld/InworldProviderCallResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L85)

<a id="Vercel_AI_Inworld_InworldProvider_Create_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static InworldProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [InworldProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L97)

<a id="Vercel_AI_Inworld_InworldProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L61)

<a id="Vercel_AI_Inworld_InworldProvider_ImageModel_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_ImageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L71)

<a id="Vercel_AI_Inworld_InworldProvider_LanguageModel_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L51)

<a id="Vercel_AI_Inworld_InworldProvider_ResolveApiKeyAsync_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_ResolveApiKeyAsync_System_Threading_CancellationToken_"></a>

### ResolveApiKeyAsync(CancellationToken)


```csharp
protected override Task<string?> ResolveApiKeyAsync(CancellationToken cancellationToken)
```


Resolves the Base64 Portal credential and sends it verbatim under `Basic`, without encoding it again.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L120)

<a id="Vercel_AI_Inworld_InworldProvider_Speech_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_Speech_System_String_"></a>

### Speech(string)


```csharp
public ISpeechModel Speech(string modelId)
```


Creates a model for speech generation.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L77)

<a id="Vercel_AI_Inworld_InworldProvider_SpeechModel_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_SpeechModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L109)

<a id="Vercel_AI_Inworld_InworldProvider_Transcription_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_Transcription_System_String_"></a>

### Transcription(string?)


```csharp
public ITranscriptionModel Transcription(string? modelId = null)
```


Creates a model for transcription. Defaults to `inworld/inworld-stt-1`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L91)

<a id="Vercel_AI_Inworld_InworldProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_Inworld_InworldProvider_TranscriptionModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L113)
