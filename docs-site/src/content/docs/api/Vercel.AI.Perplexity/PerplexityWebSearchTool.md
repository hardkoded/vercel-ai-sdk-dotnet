---
title: "PerplexityWebSearchTool"
description: "The web_search native tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityWebSearchTool"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityWebSearchTool : PerplexityNativeTool
```


The `web_search` native tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [PerplexityNativeTool](/api/Vercel.AI.Perplexity/PerplexityNativeTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L133)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_Filters_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_Filters"></a>

### Filters


```csharp
public PerplexityWebSearchFilters? Filters { get; set; }
```


Search filters.

**Value:** [PerplexityWebSearchFilters](/api/Vercel.AI.Perplexity/PerplexityWebSearchFilters/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L136)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxResults_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxResults"></a>

### MaxResults


```csharp
public int? MaxResults { get; set; }
```


Maps to `max_results`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L139)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxTokens_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxTokens"></a>

### MaxTokens


```csharp
public double? MaxTokens { get; set; }
```


Maps to `max_tokens`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L142)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxTokensPerPage_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_MaxTokensPerPage"></a>

### MaxTokensPerPage


```csharp
public double? MaxTokensPerPage { get; set; }
```


Maps to `max_tokens_per_page`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L145)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_SearchContextSize_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_SearchContextSize"></a>

### SearchContextSize


```csharp
public PerplexitySearchContextSize? SearchContextSize { get; set; }
```


Maps to `search_context_size`.

**Value:** `PerplexitySearchContextSize?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L148)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_UserLocation_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchTool_UserLocation"></a>

### UserLocation


```csharp
public PerplexityUserLocation? UserLocation { get; set; }
```


Maps to `user_location`.

**Value:** [PerplexityUserLocation](/api/Vercel.AI.Perplexity/PerplexityUserLocation/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L151)
