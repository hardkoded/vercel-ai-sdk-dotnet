---
title: "GoogleLanguageModel"
description: "Gemini language model. Posts to models/{id}:generateContent."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleLanguageModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleLanguageModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleLanguageModel : ILanguageModel
```


Gemini language model. Posts to `models/{id}:generateContent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.Schemas.cs#L7)

## Constructors

<a id="Vercel_AI_Google_GoogleLanguageModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel__ctor_Vercel_AI_Google_GoogleProvider_System_String_"></a>

### GoogleLanguageModel(GoogleProvider, string)


```csharp
public GoogleLanguageModel(GoogleProvider provider, string modelId)
```


Creates a model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L32)

<a id="Vercel_AI_Google_GoogleLanguageModel__ctor_Vercel_AI_Google_GoogleProvider_System_String_Vercel_AI_Google_GoogleLanguageModelConfig_"></a>

### GoogleLanguageModel(GoogleProvider, string, GoogleLanguageModelConfig?)


```csharp
public GoogleLanguageModel(GoogleProvider provider, string modelId, GoogleLanguageModelConfig? config)
```


Creates a model with a per-model config (the upstream `GoogleLanguageModel` config argument). The config's
[Headers](/api/Vercel.AI.Google/GoogleLanguageModelConfig/#Vercel_AI_Google_GoogleLanguageModelConfig_Headers) replace the provider's headers.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [GoogleLanguageModelConfig](/api/Vercel.AI.Google/GoogleLanguageModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L39)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L251)

<a id="Vercel_AI_Google_GoogleLanguageModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `openai`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L245)

<a id="Vercel_AI_Google_GoogleLanguageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L239)

<a id="Vercel_AI_Google_GoogleLanguageModel_SupportedUrls_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_SupportedUrls"></a>

### SupportedUrls


```csharp
public IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


URLs the model can read itself, keyed by media type pattern (such as `image/*`). Each value is a regular expression that a URL
must match. Prompt file URLs that match are passed through. All others are downloaded before the call. Maps to `supportedUrls`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L254)

## Methods

<a id="Vercel_AI_Google_GoogleLanguageModel_Deserialize_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpClient_"></a>

### Deserialize(SerializedModelOptions, HttpClient?)


```csharp
public static GoogleLanguageModel Deserialize(SerializedModelOptions options, HttpClient? httpClient = null)
```


Restores a model from [Serialize()](#Vercel_AI_Google_GoogleLanguageModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`. Pass `httpClient` to
send the requests through a custom handler.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

**Returns:** [GoogleLanguageModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L107)

<a id="Vercel_AI_Google_GoogleLanguageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_DoGenerateAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(LanguageModelCallOptions, CancellationToken)


```csharp
public Task<LanguageModelGenerateResult> DoGenerateAsync(LanguageModelCallOptions options, CancellationToken cancellationToken)
```


Generates a complete result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelGenerateResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L306)

<a id="Vercel_AI_Google_GoogleLanguageModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_DoStreamAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

### DoStreamAsync(LanguageModelCallOptions, CancellationToken)


```csharp
public Task<LanguageModelStreamResult> DoStreamAsync(LanguageModelCallOptions options, CancellationToken cancellationToken)
```


Streams partial results. The result carries the stream with the request and response info.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L448)

<a id="Vercel_AI_Google_GoogleLanguageModel_Prepare_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_Prepare_Vercel_AI_Provider_LanguageModelCallOptions_System_Boolean_"></a>

### Prepare(LanguageModelCallOptions, bool)


```csharp
public GooglePreparedRequest Prepare(LanguageModelCallOptions options, bool streaming)
```


Builds the generateContent body without sending it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `streaming` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [GooglePreparedRequest](/api/Vercel.AI.Google/GooglePreparedRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L257)

<a id="Vercel_AI_Google_GoogleLanguageModel_Serialize_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and its config (provider id, endpoint, resolved request headers and
`downloadToolResultFiles`) for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`. The HTTP client
and [Fetch](/api/Vercel.AI.Google/DownloadToolResultFilesConfig/#Vercel_AI_Google_DownloadToolResultFilesConfig_Fetch) are not serialized. Headers that need asynchronous work throw
[SerializationError](/api/Vercel.AI.ProviderUtils/SerializationError/).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L66)
