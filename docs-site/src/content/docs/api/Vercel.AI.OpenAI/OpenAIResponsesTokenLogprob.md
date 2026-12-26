---
title: "OpenAIResponsesTokenLogprob"
description: "A token of a log probability entry. Maps to the items of OpenAIResponsesLogprobs."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesTokenLogprob"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesTokenLogprob
```


A token of a log probability entry. Maps to the items of `OpenAIResponsesLogprobs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L11)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_Logprob_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_Logprob"></a>

### Logprob


```csharp
public double Logprob { get; init; }
```


The log probability of the token.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_Token_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_Token"></a>

### Token


```csharp
public string Token { get; init; }
```


The token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L14)

<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_TopLogprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesTokenLogprob_TopLogprobs"></a>

### TopLogprobs


```csharp
public IReadOnlyList<OpenAIResponsesTopLogprob> TopLogprobs { get; init; }
```


The most likely alternatives of the token (`top_logprobs`).

**Value:** [IReadOnlyList&lt;OpenAIResponsesTopLogprob&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L20)
