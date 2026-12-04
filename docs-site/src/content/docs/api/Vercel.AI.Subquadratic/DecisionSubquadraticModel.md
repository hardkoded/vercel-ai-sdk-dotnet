---
title: "DecisionSubquadraticModel"
description: "Answers questions through the SubQ Decisions API (POST {base}/systemone). Boolean questions are sent as native noul questions. Image file parts are sent as p..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DecisionSubquadraticModel"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public sealed class DecisionSubquadraticModel : IDecisionCaller
```


Answers questions through the SubQ Decisions API (`POST {base}/systemone`). Boolean questions are sent as native
`noul` questions. Image file parts are sent as plain base64 in a top-level `images` array. Maps to `DecisionSubquadraticModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDecisionCaller](/api/Vercel.AI.Operations/IDecisionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L19)

## Constructors

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel__ctor_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel__ctor_Vercel_AI_Subquadratic_SubquadraticProvider_System_String_"></a>

### DecisionSubquadraticModel(SubquadraticProvider, string)


```csharp
public DecisionSubquadraticModel(SubquadraticProvider provider, string modelId)
```


Creates a decision model. &lt;code class="paramref"&gt;modelId&lt;/code&gt; may be a model id this library does not know yet.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [SubquadraticProvider](/api/Vercel.AI.Subquadratic/SubquadraticProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L31)

## Properties

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_ModelId_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L41)

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Provider_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L38)

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. Only `v4` is accepted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L44)

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_SupportedQuestionTypes_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_SupportedQuestionTypes"></a>

### SupportedQuestionTypes


```csharp
public IReadOnlyList<string> SupportedQuestionTypes { get; }
```


Question types this model can answer.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L47)

## Methods

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Deserialize_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Deserialize_Vercel_AI_ProviderUtils_SerializedModelOptions_System_Net_Http_HttpClient_"></a>

### Deserialize(SerializedModelOptions, HttpClient?)


```csharp
public static DecisionSubquadraticModel Deserialize(SerializedModelOptions options, HttpClient? httpClient = null)
```


Restores a model from [Serialize()](#Vercel_AI_Subquadratic_DecisionSubquadraticModel_Serialize). Maps to `[WORKFLOW_DESERIALIZE]`. Pass &lt;code class="paramref"&gt;httpClient&lt;/code&gt; to
send the requests through a custom handler.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

**Returns:** [DecisionSubquadraticModel](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L61)

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_DoDecideAsync_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_DoDecideAsync_Vercel_AI_Operations_DecisionModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L67)

<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Serialize_"></a>
<a id="Vercel_AI_Subquadratic_DecisionSubquadraticModel_Serialize"></a>

### Serialize()


```csharp
public SerializedModelOptions Serialize()
```


Serializes the model id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
Maps to `[WORKFLOW_SERIALIZE]`. The HTTP client is not serialized.

**Returns:** [SerializedModelOptions](/api/Vercel.AI.ProviderUtils/SerializedModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/DecisionSubquadraticModel.cs#L54)
