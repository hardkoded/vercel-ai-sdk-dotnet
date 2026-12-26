---
title: "GoogleProvider"
description: "Google Gemini provider."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleProvider"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleProvider"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public class GoogleProvider : ProviderBase, IBatchProvider, IExtractionProvider
```


Google Gemini provider.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IBatchProvider](/api/Vercel.AI.Operations/IBatchProvider/), [IExtractionProvider](/api/Vercel.AI.Operations/IExtractionProvider/)

**Derived:** [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L58)

## Constructors

<a id="Vercel_AI_Google_GoogleProvider__ctor_"></a>
<a id="Vercel_AI_Google_GoogleProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_Google_GoogleOptions_"></a>

### GoogleProvider(HttpClient, GoogleOptions?)


```csharp
public GoogleProvider(HttpClient httpClient, GoogleOptions? options = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [GoogleOptions](/api/Vercel.AI.Google/GoogleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L67)

<a id="Vercel_AI_Google_GoogleProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_Google_GoogleOptions_System_String_"></a>

### GoogleProvider(HttpClient, GoogleOptions?, string)


```csharp
protected GoogleProvider(HttpClient httpClient, GoogleOptions? options, string modelProvider)
```


Creates a provider with an explicit model provider id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [GoogleOptions](/api/Vercel.AI.Google/GoogleOptions/) |  |
| `modelProvider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L71)

## Fields

<a id="Vercel_AI_Google_GoogleProvider_ProviderName"></a>

### ProviderName


```csharp
public const string ProviderName = "google"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L64)

## Properties

<a id="Vercel_AI_Google_GoogleProvider_Clock_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Clock"></a>

### Clock


```csharp
public Func<DateTimeOffset> Clock { get; set; }
```


Clock used for response timestamps.

**Value:** [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L178)

<a id="Vercel_AI_Google_GoogleProvider_Http_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Http"></a>

### Http


```csharp
public ProviderHttp Http { get; }
```


HTTP helper.

**Value:** [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L172)

<a id="Vercel_AI_Google_GoogleProvider_ModelProvider_"></a>
<a id="Vercel_AI_Google_GoogleProvider_ModelProvider"></a>

### ModelProvider


```csharp
public string ModelProvider { get; }
```


Provider id recorded on models, such as `google.generative-ai` or `google.vertex.chat`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L175)

<a id="Vercel_AI_Google_GoogleProvider_Options_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Options"></a>

### Options


```csharp
public GoogleOptions Options { get; }
```


Options.

**Value:** [GoogleOptions](/api/Vercel.AI.Google/GoogleOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L83)

## Methods

<a id="Vercel_AI_Google_GoogleProvider_Chat_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Chat_System_String_"></a>

### Chat(string)


```csharp
public ILanguageModel Chat(string modelId)
```


Creates a language model. Same as [LanguageModel(string)](#Vercel_AI_Google_GoogleProvider_LanguageModel_System_String_). Maps to `chat`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L250)

<a id="Vercel_AI_Google_GoogleProvider_Create_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Create_Vercel_AI_Google_GoogleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(GoogleOptions?, HttpMessageHandler?)


```csharp
public static GoogleProvider Create(GoogleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleOptions](/api/Vercel.AI.Google/GoogleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L181)

<a id="Vercel_AI_Google_GoogleProvider_DecisionModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_DecisionModel_System_String_"></a>

### DecisionModel(string)


```csharp
public virtual GoogleDecisionModel DecisionModel(string modelId)
```


Experimental decision model that uses the Gemini Decisions API (`POST /decisions`).
The provider id is `google.decision`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GoogleDecisionModel](/api/Vercel.AI.Google/GoogleDecisionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L202)

<a id="Vercel_AI_Google_GoogleProvider_Embedding_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Embedding_System_String_"></a>

### Embedding(string)


```csharp
public IEmbeddingModel Embedding(string modelId)
```


Creates an embedding model. Same as [EmbeddingModel(string)](#Vercel_AI_Google_GoogleProvider_EmbeddingModel_System_String_). Maps to `embedding`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L263)

<a id="Vercel_AI_Google_GoogleProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L288)

<a id="Vercel_AI_Google_GoogleProvider_EvaluationModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_EvaluationModel_System_String_"></a>

### EvaluationModel(string)


```csharp
[Obsolete("Use DecisionModel instead.")]
public GoogleDecisionModel EvaluationModel(string modelId)
```


Deprecated alias of [DecisionModel(string)](#Vercel_AI_Google_GoogleProvider_DecisionModel_System_String_). Maps to `evaluationModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GoogleDecisionModel](/api/Vercel.AI.Google/GoogleDecisionModel/)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L214)

<a id="Vercel_AI_Google_GoogleProvider_ExperimentalBatch_"></a>
<a id="Vercel_AI_Google_GoogleProvider_ExperimentalBatch"></a>

### ExperimentalBatch()


```csharp
public IBatchApi? ExperimentalBatch()
```


Gemini Batch API. Starts, reads, cancels, and lists batches and downloads their results.

**Returns:** [IBatchApi](/api/Vercel.AI.Operations/IBatchApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L154)

<a id="Vercel_AI_Google_GoogleProvider_ExtractionModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_ExtractionModel_System_String_"></a>

### ExtractionModel(string)


```csharp
public ExtractionLanguageModel ExtractionModel(string modelId)
```


Experimental typed field extraction model that uses Gemini structured output. The provider id is `google.extraction`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ExtractionLanguageModel](/api/Vercel.AI.Operations/ExtractionLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L226)

<a id="Vercel_AI_Google_GoogleProvider_FileStore_"></a>
<a id="Vercel_AI_Google_GoogleProvider_FileStore"></a>

### FileStore()


```csharp
public override IFileStore FileStore()
```


Returns a file store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `files`).

**Returns:** [IFileStore](/api/Vercel.AI.Provider/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L166)

<a id="Vercel_AI_Google_GoogleProvider_Files_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Files"></a>

### Files()


```csharp
public GoogleFiles Files()
```


Gemini Files API. Uploads a file and waits until it is ready. Maps to `files`.

**Returns:** [GoogleFiles](/api/Vercel.AI.Google/GoogleFiles/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L160)

<a id="Vercel_AI_Google_GoogleProvider_GenerativeAI_"></a>
<a id="Vercel_AI_Google_GoogleProvider_GenerativeAI_System_String_"></a>

### GenerativeAI(string)


```csharp
[Obsolete("Use LanguageModel instead.")]
public ILanguageModel GenerativeAI(string modelId)
```


Deprecated alias of [LanguageModel(string)](#Vercel_AI_Google_GoogleProvider_LanguageModel_System_String_). Maps to `generativeAI`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L256)

<a id="Vercel_AI_Google_GoogleProvider_Image_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Image_System_String_Vercel_AI_Google_GoogleImageSettings_"></a>

### Image(string, GoogleImageSettings?)


```csharp
public IImageModel Image(string modelId, GoogleImageSettings? settings = null)
```


Creates an image model. Maps to `image`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `settings` | [GoogleImageSettings](/api/Vercel.AI.Google/GoogleImageSettings/) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L276)

<a id="Vercel_AI_Google_GoogleProvider_ImageModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_ImageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L294)

<a id="Vercel_AI_Google_GoogleProvider_Interactions_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Interactions_System_String_"></a>

### Interactions(string)


```csharp
public virtual ILanguageModel Interactions(string modelId)
```


Language model that posts to the Interactions API.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L238)

<a id="Vercel_AI_Google_GoogleProvider_Interactions_Vercel_AI_Google_GoogleInteractionsAgent_"></a>

### Interactions(GoogleInteractionsAgent)


```csharp
public virtual ILanguageModel Interactions(GoogleInteractionsAgent agent)
```


Language model that calls an agent through the Interactions API. The request sends `agent` instead of `model`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `agent` | [GoogleInteractionsAgent](/api/Vercel.AI.Google/GoogleInteractionsAgent/) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L244)

<a id="Vercel_AI_Google_GoogleProvider_InteractionsRealtimeModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_InteractionsRealtimeModel_System_String_System_Nullable_Vercel_AI_Google_GoogleInteractionsRealtimeConversation__"></a>

### InteractionsRealtimeModel(string, GoogleInteractionsRealtimeConversation?)


```csharp
public GoogleInteractionsRealtimeModel InteractionsRealtimeModel(string modelId, GoogleInteractionsRealtimeConversation? conversation = null)
```


Creates a Gemini Live Interactions API realtime model with its own type, so its server connection and
serializer are reachable without a cast. Same as [RealtimeModel(string, GoogleRealtimeOptions)](#Vercel_AI_Google_GoogleProvider_RealtimeModel_System_String_Vercel_AI_Google_GoogleRealtimeOptions_)
with [Interactions](/api/Vercel.AI.Google/GoogleRealtimeApi/#Vercel_AI_Google_GoogleRealtimeApi_Interactions).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `conversation` | `GoogleInteractionsRealtimeConversation?` |  |

**Returns:** [GoogleInteractionsRealtimeModel](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L375)

<a id="Vercel_AI_Google_GoogleProvider_LanguageModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L193)

<a id="Vercel_AI_Google_GoogleProvider_RealtimeModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_RealtimeModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L324)

<a id="Vercel_AI_Google_GoogleProvider_RealtimeModel_System_String_Vercel_AI_Google_GoogleRealtimeOptions_"></a>

### RealtimeModel(string, GoogleRealtimeOptions?)


```csharp
public IRealtimeModel RealtimeModel(string modelId, GoogleRealtimeOptions? options)
```


Creates a realtime model: the Gemini Live API (BidiGenerateContent) model by default, or the Gemini Live
Interactions API model for [Interactions](/api/Vercel.AI.Google/GoogleRealtimeApi/#Vercel_AI_Google_GoogleRealtimeApi_Interactions). Maps to the
`experimental_realtime(modelId, options)` factory.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `options` | [GoogleRealtimeOptions](/api/Vercel.AI.Google/GoogleRealtimeOptions/) |  |

**Returns:** [IRealtimeModel](/api/Vercel.AI.Provider/IRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L334)

<a id="Vercel_AI_Google_GoogleProvider_Speech_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Speech_System_String_"></a>

### Speech(string)


```csharp
public ISpeechModel Speech(string modelId)
```


Creates a speech model. Same as [SpeechModel(string)](#Vercel_AI_Google_GoogleProvider_SpeechModel_System_String_). Maps to `speech`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L282)

<a id="Vercel_AI_Google_GoogleProvider_SpeechModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_SpeechModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L312)

<a id="Vercel_AI_Google_GoogleProvider_SpeechTranslationModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_SpeechTranslationModel_System_String_"></a>

### SpeechTranslationModel(string)


```csharp
public override ISpeechTranslationModel SpeechTranslationModel(string modelId)
```


Returns a speech translation model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechTranslationModel](/api/Vercel.AI.Provider/ISpeechTranslationModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L384)

<a id="Vercel_AI_Google_GoogleProvider_TextEmbedding_"></a>
<a id="Vercel_AI_Google_GoogleProvider_TextEmbedding_System_String_"></a>

### TextEmbedding(string)


```csharp
[Obsolete("Use Embedding instead.")]
public IEmbeddingModel TextEmbedding(string modelId)
```


Deprecated alias of [Embedding(string)](#Vercel_AI_Google_GoogleProvider_Embedding_System_String_). Maps to `textEmbedding`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L269)

<a id="Vercel_AI_Google_GoogleProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_TranscriptionModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L318)

<a id="Vercel_AI_Google_GoogleProvider_Video_"></a>
<a id="Vercel_AI_Google_GoogleProvider_Video_System_String_"></a>

### Video(string)


```csharp
public IVideoModel Video(string modelId)
```


Creates a video model. Same as [VideoModel(string)](#Vercel_AI_Google_GoogleProvider_VideoModel_System_String_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L306)

<a id="Vercel_AI_Google_GoogleProvider_VideoModel_"></a>
<a id="Vercel_AI_Google_GoogleProvider_VideoModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L300)
