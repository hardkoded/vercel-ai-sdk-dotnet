---
title: "OpenResponsesLanguageModel"
description: "Posts to /responses."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesLanguageModel"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesLanguageModel : ILanguageModel
```


Posts to `/responses`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L146)

## Constructors

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel__ctor_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel__ctor_Vercel_AI_OpenResponses_OpenResponsesProvider_System_String_"></a>

### OpenResponsesLanguageModel(OpenResponsesProvider, string)


```csharp
public OpenResponsesLanguageModel(OpenResponsesProvider provider, string modelId)
```


Creates a model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [OpenResponsesProvider](/api/Vercel.AI.OpenResponses/OpenResponsesProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L166)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_ModelId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L190)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Provider_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `openai`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L187)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L175)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_SupportedUrls_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_SupportedUrls"></a>

### SupportedUrls


```csharp
public IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


URLs the model can read itself, keyed by media type pattern (such as `image/*`). Each value is a regular expression that a URL
must match. Prompt file URLs that match are passed through. All others are downloaded before the call. Maps to `supportedUrls`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L181)

## Methods

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Deserialize_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Action_Vercel_AI_OpenResponses_OpenResponsesOptions__System_Net_Http_HttpMessageHandler_"></a>

### `Deserialize(SerializedModelOptions, Action<OpenResponsesOptions>?, HttpMessageHandler?)`


```csharp
public static OpenResponsesLanguageModel Deserialize(SerializedModelOptions serialized, Action<OpenResponsesOptions>? configure = null, HttpMessageHandler? handler = null)
```


Restores a model from [Serialize()](#Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serialized` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) | The serialized model id and config. |
| `configure` | [Action&lt;OpenResponsesOptions&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) | Sets what is not serialized, such as the ID generator. The restored model sends the serialized headers. `ApiKey` replaces the serialized `Authorization` header. `Headers`, or a `BaseUrl` of another origin, drops all serialized headers. When the config holds headers, no environment variable is read for the key, unless `ApiKeyEnvironmentVariable` is set here. |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) | HTTP handler. Pass one from tests. |

**Returns:** [OpenResponsesLanguageModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L262)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_DoGenerateAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L387)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_DoStreamAsync_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_DoStreamAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L425)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Serialize_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id and config for a workflow boundary. Maps to `[WORKFLOW_SERIALIZE]`.
Throws a [SerializationError](/api/Vercel.AI.ProviderUtils/SerializationError/) when extensions, a `TransformRequestBody` hook or a
`SupportedUrlsProvider` are configured, because a function cannot cross the boundary.
The config holds the resolved request headers, including the `Authorization` header with the API key, as
upstream does. Store the result as a secret. An API key or headers that resolve asynchronously cannot cross the
boundary, so this throws a [SerializationError](/api/Vercel.AI.ProviderUtils/SerializationError/).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProvider.cs#L202)
