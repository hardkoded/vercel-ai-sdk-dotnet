---
title: "ResponsesProviderMetadata"
description: "The openai entry of the provider metadata of a Responses result. Maps to ResponsesProviderMetadata in openai-responses-provider-metadata.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesProviderMetadata
```


The `openai` entry of the provider metadata of a Responses result. Maps to `ResponsesProviderMetadata`
in `openai-responses-provider-metadata.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L69)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_InputTransformations_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_InputTransformations"></a>

### InputTransformations


```csharp
public IReadOnlyList<OpenAIResponsesInputTransformation>? InputTransformations { get; init; }
```


The input transformations OpenAI applied.

**Value:** [IReadOnlyList&lt;OpenAIResponsesInputTransformation&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L87)

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_Logprobs_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_Logprobs"></a>

### Logprobs


```csharp
public IReadOnlyList<IReadOnlyList<OpenAIResponsesTokenLogprob>?>? Logprobs { get; init; }
```


The log probabilities, one list per output text. An entry is null when OpenAI returned none for it.

**Value:** [IReadOnlyList&lt;IReadOnlyList&lt;OpenAIResponsesTokenLogprob&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L75)

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_PromptCacheDiagnostics_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_PromptCacheDiagnostics"></a>

### PromptCacheDiagnostics


```csharp
public OpenAIResponsesPromptCacheDiagnostics? PromptCacheDiagnostics { get; init; }
```


The prompt cache diagnostics.

**Value:** [OpenAIResponsesPromptCacheDiagnostics](/api/Vercel.AI.OpenAI/OpenAIResponsesPromptCacheDiagnostics/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L84)

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ReasoningContext_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ReasoningContext"></a>

### ReasoningContext


```csharp
public string? ReasoningContext { get; init; }
```


The reasoning context.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L81)

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ResponseId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ResponseId"></a>

### ResponseId


```csharp
public string? ResponseId { get; init; }
```


The id of the response (`responseId`).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L72)

<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ServiceTier_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProviderMetadata_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; init; }
```


The service tier that handled the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L78)
