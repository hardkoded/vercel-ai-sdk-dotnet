---
title: "XaiProvider"
description: "xAI provider at https://api.x.ai/v1. LanguageModel(string) returns the Responses API model, as upstream does."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiProvider"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiProvider"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider, IBatchProvider
```


xAI provider at `https://api.x.ai/v1`. [LanguageModel(string)](#Vercel_AI_Xai_XaiProvider_LanguageModel_System_String_) returns the Responses API model, as upstream does.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/), [IBatchProvider](/api/Vercel.AI.Operations/IBatchProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L27)

## Constructors

<a id="Vercel_AI_Xai_XaiProvider__ctor_"></a>
<a id="Vercel_AI_Xai_XaiProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### XaiProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public XaiProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L41)

## Fields

<a id="Vercel_AI_Xai_XaiProvider_ApiKeyVariable"></a>

### ApiKeyVariable


```csharp
public const string ApiKeyVariable = "XAI_API_KEY"
```


Environment variable for the API key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L36)

<a id="Vercel_AI_Xai_XaiProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.x.ai/v1"
```


Default API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L33)

<a id="Vercel_AI_Xai_XaiProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "xai"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L30)

## Methods

<a id="Vercel_AI_Xai_XaiProvider_Create_"></a>
<a id="Vercel_AI_Xai_XaiProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static XaiProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider. Pass a handler from tests.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [XaiProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L161)

<a id="Vercel_AI_Xai_XaiProvider_CreateChatModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_CreateChatModel_System_String_"></a>

### CreateChatModel(string)


```csharp
public override OpenAICompatibleLanguageModel CreateChatModel(string modelId)
```


Always throws: xAI has no Chat Completions model, as upstream. Use [LanguageModel(string)](#Vercel_AI_Xai_XaiProvider_LanguageModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenAICompatibleLanguageModel](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleLanguageModel/)

**Exceptions**

| Type | Condition |
| --- | --- |
| [NoSuchModelError](/api/Vercel.AI.Util/NoSuchModelError/) | Always. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L62)

<a id="Vercel_AI_Xai_XaiProvider_ExperimentalBatch_"></a>
<a id="Vercel_AI_Xai_XaiProvider_ExperimentalBatch"></a>

### ExperimentalBatch()


```csharp
public IBatchApi? ExperimentalBatch()
```


Batch API for processing text and image requests with xAI. Maps to `experimental_batch`.

**Returns:** [IBatchApi](/api/Vercel.AI.Operations/IBatchApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L68)

<a id="Vercel_AI_Xai_XaiProvider_FileStore_"></a>
<a id="Vercel_AI_Xai_XaiProvider_FileStore"></a>

### FileStore()


```csharp
public override IFileStore FileStore()
```


Returns a file store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `files`).

**Returns:** [IFileStore](/api/Vercel.AI.Operations/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L82)

<a id="Vercel_AI_Xai_XaiProvider_Files_"></a>
<a id="Vercel_AI_Xai_XaiProvider_Files"></a>

### Files()


```csharp
public XaiFiles Files()
```


xAI file store.

**Returns:** [XaiFiles](/api/Vercel.AI.Xai/XaiFiles/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L74)

<a id="Vercel_AI_Xai_XaiProvider_Image_"></a>
<a id="Vercel_AI_Xai_XaiProvider_Image_System_String_"></a>

### Image(string)


```csharp
public XaiImageModel Image(string modelId)
```


Creates an image model. Same as [ImageModel(string)](#Vercel_AI_Xai_XaiProvider_ImageModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [XaiImageModel](/api/Vercel.AI.Xai/XaiImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L120)

<a id="Vercel_AI_Xai_XaiProvider_ImageModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_ImageModel_System_String_"></a>

### ImageModel(string)


```csharp
public override IImageModel ImageModel(string modelId)
```


Creates an image model. The provider id is `xai.image`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L114)

<a id="Vercel_AI_Xai_XaiProvider_LanguageModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_LanguageModel_System_String_"></a>

### LanguageModel(string)


```csharp
public override ILanguageModel LanguageModel(string modelId)
```


Creates a Responses API model, like [ResponsesModel(string)](#Vercel_AI_Xai_XaiProvider_ResponsesModel_System_String_). The provider id is `xai.responses`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L49)

<a id="Vercel_AI_Xai_XaiProvider_RealtimeModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_RealtimeModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L100)

<a id="Vercel_AI_Xai_XaiProvider_ResponsesModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_ResponsesModel_System_String_"></a>

### ResponsesModel(string)


```csharp
public XaiResponsesLanguageModel ResponsesModel(string modelId)
```


Creates a Responses API model. The provider id is `xai.responses`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [XaiResponsesLanguageModel](/api/Vercel.AI.Xai/XaiResponsesLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L55)

<a id="Vercel_AI_Xai_XaiProvider_SpeechModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_SpeechModel"></a>

### SpeechModel()


```csharp
public XaiSpeechModel SpeechModel()
```


Creates the xAI text-to-speech model.

**Returns:** [XaiSpeechModel](/api/Vercel.AI.Xai/XaiSpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L143)

<a id="Vercel_AI_Xai_XaiProvider_SpeechModel_System_String_"></a>

### SpeechModel(string)


```csharp
public override ISpeechModel SpeechModel(string modelId)
```


Creates the xAI text-to-speech model. xAI has one speech model, so the model id is empty. The provider id is `xai.speech`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L137)

<a id="Vercel_AI_Xai_XaiProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_TranscriptionModel"></a>

### TranscriptionModel()


```csharp
public XaiTranscriptionModel TranscriptionModel()
```


Creates an xAI model for speech-to-text transcription. xAI's default transcription model is used.

**Returns:** [XaiTranscriptionModel](/api/Vercel.AI.Xai/XaiTranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L94)

<a id="Vercel_AI_Xai_XaiProvider_TranscriptionModel_System_String_"></a>

### TranscriptionModel(string)


```csharp
public override ITranscriptionModel TranscriptionModel(string modelId)
```


Creates an xAI model for speech-to-text transcription. An empty `modelId` selects xAI's default transcription model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L88)

<a id="Vercel_AI_Xai_XaiProvider_Video_"></a>
<a id="Vercel_AI_Xai_XaiProvider_Video_System_String_"></a>

### Video(string)


```csharp
public IVideoModel Video(string modelId)
```


Creates a video model. Same as [VideoModel(string)](#Vercel_AI_Xai_XaiProvider_VideoModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L155)

<a id="Vercel_AI_Xai_XaiProvider_VideoModel_"></a>
<a id="Vercel_AI_Xai_XaiProvider_VideoModel_System_String_"></a>

### VideoModel(string)


```csharp
public override IVideoModel VideoModel(string modelId)
```


Creates a video model. The provider id is `xai.video`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiProvider.cs#L149)
