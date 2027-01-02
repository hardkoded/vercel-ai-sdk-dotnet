---
title: "SubquadraticProvider"
description: "SubQ provider. It supports chat language models and experimental decision models. Maps to createSubquadratic."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticProvider"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticProvider"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public sealed class SubquadraticProvider : OpenAICompatibleProvider, IFileStoreProvider, ISkillStoreProvider, IDecisionProvider
```


SubQ provider. It supports chat language models and experimental decision models. Maps to `createSubquadratic`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/) → [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/), [IDecisionProvider](/api/Vercel.AI.Operations/IDecisionProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L14)

## Constructors

<a id="Vercel_AI_Subquadratic_SubquadraticProvider__ctor_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticProvider__ctor_System_Net_Http_HttpClient_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_"></a>

### SubquadraticProvider(HttpClient, OpenAICompatibleOptions?)


```csharp
public SubquadraticProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
```


Creates a provider. The API key is read when a model is used, not here.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L23)

## Fields

<a id="Vercel_AI_Subquadratic_SubquadraticProvider_DefaultBaseUrl"></a>

### DefaultBaseUrl


```csharp
public const string DefaultBaseUrl = "https://api.subq.ai/v1"
```


Default API origin. Upstream `defaultBaseURL`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L20)

<a id="Vercel_AI_Subquadratic_SubquadraticProvider_ProviderId"></a>

### ProviderId


```csharp
public const string ProviderId = "subquadratic"
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L17)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticProvider_Create_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticProvider_Create_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_System_Net_Http_HttpMessageHandler_"></a>

### Create(OpenAICompatibleOptions?, HttpMessageHandler?)


```csharp
public static SubquadraticProvider Create(OpenAICompatibleOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [SubquadraticProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L27)

<a id="Vercel_AI_Subquadratic_SubquadraticProvider_DecisionModel_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticProvider_DecisionModel_System_String_"></a>

### DecisionModel(string)


```csharp
public DecisionSubquadraticModel DecisionModel(string modelId)
```


Creates an experimental decision model using the SubQ Decisions API. The provider id is `subquadratic.decision`. Maps to `decisionModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [DecisionSubquadraticModel](/api/Vercel.AI.Subquadratic/DecisionSubquadraticModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L43)

<a id="Vercel_AI_Subquadratic_SubquadraticProvider_LanguageModel_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticProvider_LanguageModel_System_String_"></a>

### LanguageModel(string)


```csharp
public override ILanguageModel LanguageModel(string modelId)
```


Creates a chat model for text generation. The provider id is `subquadratic.chat`. Maps to `chatModel` and `languageModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L39)
