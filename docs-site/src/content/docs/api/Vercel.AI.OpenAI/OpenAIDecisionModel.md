---
title: "OpenAIDecisionModel"
description: "Answers questions through the OpenAI Decisions API (POST /decisions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIDecisionModel"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIDecisionModel : IEvaluationDecisionCaller, IDecisionCaller, IEvaluationCaller
```


Answers questions through the OpenAI Decisions API (`POST /decisions`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEvaluationDecisionCaller](/api/Vercel.AI.Operations/IEvaluationDecisionCaller/), [IDecisionCaller](/api/Vercel.AI.Operations/IDecisionCaller/), [IEvaluationCaller](/api/Vercel.AI.Operations/IEvaluationCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L18)

## Constructors

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel__ctor_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel__ctor_Vercel_AI_OpenAI_OpenAIProvider_System_String_"></a>

### OpenAIDecisionModel(OpenAIProvider, string)


```csharp
public OpenAIDecisionModel(OpenAIProvider provider, string modelId)
```


Creates a decision model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L34)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_ModelId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L44)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Provider_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L41)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_SpecificationVersion_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Only `v4` is accepted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L47)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; }
```


Question types this model can answer.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L50)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Deserialize_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpClient_"></a>

### Deserialize(SerializedModelOptions, HttpClient?)


```csharp
public static OpenAIDecisionModel Deserialize(SerializedModelOptions options, HttpClient? httpClient = null)
```


Restores a model from [Serialize()](#Vercel_AI_OpenAI_OpenAIDecisionModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`. Pass `httpClient` to
send the requests through a custom handler.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

**Returns:** [OpenAIDecisionModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L87)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_DoDecideAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_DoDecideAsync_Vercel_AI_Operations_DecisionModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L171)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_DoEvaluateAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_DoEvaluateAsync_Vercel_AI_Operations_EvaluationModelCall_System_Threading_CancellationToken_"></a>

### DoEvaluateAsync(EvaluationModelCall, CancellationToken)


```csharp
[Obsolete("Use DoDecideAsync instead.")]
public Task<EvaluationModelResult> DoEvaluateAsync(EvaluationModelCall call, CancellationToken cancellationToken)
```


Deprecated. Use [DoDecideAsync(DecisionModelCall, CancellationToken)](#Vercel_AI_OpenAI_OpenAIDecisionModel_DoDecideAsync_Vercel_AI_Operations_DecisionModelCall_System_Threading_CancellationToken_).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [EvaluationModelCall](/api/Vercel.AI.Operations/EvaluationModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;EvaluationModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L159)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Serialize_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
Maps to `[WORKFLOW_SERIALIZE]`. The HTTP client is not serialized.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModel.cs#L57)
