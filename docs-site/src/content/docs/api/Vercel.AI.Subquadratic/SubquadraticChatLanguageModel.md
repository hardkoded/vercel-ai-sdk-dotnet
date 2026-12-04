---
title: "SubquadraticChatLanguageModel"
description: "SubQ chat completions over the OpenAI-compatible protocol. The model keeps its serializable settings and rebuilds the OpenAI-compatible model from them, so t..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticChatLanguageModel"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public sealed class SubquadraticChatLanguageModel : ILanguageModel
```


SubQ chat completions over the OpenAI-compatible protocol. The model keeps its serializable settings and rebuilds the
OpenAI-compatible model from them, so the URL and request adapters survive workflow serialization. Maps to `SubquadraticChatLanguageModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L19)

## Constructors

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel__ctor_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel__ctor_Vercel_AI_Subquadratic_SubquadraticProvider_System_String_"></a>

### SubquadraticChatLanguageModel(SubquadraticProvider, string)


```csharp
public SubquadraticChatLanguageModel(SubquadraticProvider provider, string modelId)
```


Creates a chat model. &lt;code class="paramref"&gt;modelId&lt;/code&gt; may be a model id this library does not know yet.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [SubquadraticProvider](/api/Vercel.AI.Subquadratic/SubquadraticProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L41)

## Properties

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_ModelId_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L54)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Provider_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `openai`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L51)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L48)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_SupportedUrls_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_SupportedUrls"></a>

### SupportedUrls


```csharp
public IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


URLs the model can read itself, keyed by media type pattern (such as `image/*`). Each value is a regular expression that a URL
must match. Prompt file URLs that match are passed through. All others are downloaded before the call. Maps to `supportedUrls`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L57)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Deserialize_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpClient_"></a>

### Deserialize(SerializedModelOptions, HttpClient?)


```csharp
public static SubquadraticChatLanguageModel Deserialize(SerializedModelOptions options, HttpClient? httpClient = null)
```


Restores a model from [Serialize()](#Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`. Pass &lt;code class="paramref"&gt;httpClient&lt;/code&gt; to
send the requests through a custom handler.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

**Returns:** [SubquadraticChatLanguageModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L70)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_DoGenerateAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L80)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_DoStreamAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L102)

<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Serialize_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticChatLanguageModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
Maps to `[WORKFLOW_SERIALIZE]`. The HTTP client is not serialized.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticChatLanguageModel.cs#L63)
