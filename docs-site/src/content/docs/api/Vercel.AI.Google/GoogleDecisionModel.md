---
title: "GoogleDecisionModel"
description: "Answers questions through the Gemini Decisions API (POST /decisions). Maps to DecisionGoogleModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleDecisionModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleDecisionModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleDecisionModel : IDecisionCaller
```


Answers questions through the Gemini Decisions API (`POST /decisions`). Maps to `DecisionGoogleModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDecisionCaller](/api/Vercel.AI.Operations/IDecisionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L16)

## Constructors

<a id="Vercel_AI_Google_GoogleDecisionModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel__ctor_Vercel_AI_Google_GoogleProvider_System_String_System_String_System_String_"></a>

### GoogleDecisionModel(GoogleProvider, string, string, string?)


```csharp
public GoogleDecisionModel(GoogleProvider provider, string modelId, string providerId, string? baseUrl = null)
```


Creates a decision model. `providerId` is the model provider id, such as `google.decision`.
`baseUrl` replaces the provider base URL, as Vertex does with the location resource.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L34)

## Properties

<a id="Vercel_AI_Google_GoogleDecisionModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L51)

<a id="Vercel_AI_Google_GoogleDecisionModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L48)

<a id="Vercel_AI_Google_GoogleDecisionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Only `v4` is accepted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L54)

<a id="Vercel_AI_Google_GoogleDecisionModel_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; }
```


Question types this model can answer.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L57)

## Methods

<a id="Vercel_AI_Google_GoogleDecisionModel_Deserialize_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpClient_"></a>

### Deserialize(SerializedModelOptions, HttpClient?)


```csharp
public static GoogleDecisionModel Deserialize(SerializedModelOptions options, HttpClient? httpClient = null)
```


Restores a model from [Serialize()](#Vercel_AI_Google_GoogleDecisionModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`. Pass `httpClient` to
send the requests through a custom handler.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

**Returns:** [GoogleDecisionModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L94)

<a id="Vercel_AI_Google_GoogleDecisionModel_DoDecideAsync_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_DoDecideAsync_Vercel_AI_Operations_DecisionModelCall_System_Threading_CancellationToken_"></a>

### DoDecideAsync(DecisionModelCall, CancellationToken)


```csharp
public Task<DecisionModelResult> DoDecideAsync(DecisionModelCall call, CancellationToken cancellationToken = default)
```


Sends every question in one Decisions request.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [DecisionModelCall](/api/Vercel.AI.Operations/DecisionModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;DecisionModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L165)

<a id="Vercel_AI_Google_GoogleDecisionModel_Serialize_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id, the provider id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
Maps to `[WORKFLOW_SERIALIZE]`. The HTTP client is not serialized. Headers that need asynchronous work throw [SerializationError](/api/Vercel.AI.ProviderUtils/SerializationError/).

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModel.cs#L64)
