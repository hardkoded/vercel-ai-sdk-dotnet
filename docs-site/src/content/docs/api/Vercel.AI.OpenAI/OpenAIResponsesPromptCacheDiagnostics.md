---
title: "OpenAIResponsesPromptCacheDiagnostics"
description: "Maps to OpenAIResponsesPromptCacheDiagnostics."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesPromptCacheDiagnostics"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesPromptCacheDiagnostics
```


Maps to `OpenAIResponsesPromptCacheDiagnostics`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L49)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_CacheMissedTokens_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_CacheMissedTokens"></a>

### CacheMissedTokens


```csharp
public double? CacheMissedTokens { get; init; }
```


The tokens that missed the cache (`cache_missed_tokens`).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L58)

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_ComparisonReusableTokens_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_ComparisonReusableTokens"></a>

### ComparisonReusableTokens


```csharp
public double? ComparisonReusableTokens { get; init; }
```


The tokens that could be reused (`comparison_reusable_tokens`).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L61)

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_Reason_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_Reason"></a>

### Reason


```csharp
public string? Reason { get; init; }
```


Why the cache missed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L55)

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheDiagnostics_Type"></a>

### Type


```csharp
public string Type { get; init; }
```


The diagnostics type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L52)
