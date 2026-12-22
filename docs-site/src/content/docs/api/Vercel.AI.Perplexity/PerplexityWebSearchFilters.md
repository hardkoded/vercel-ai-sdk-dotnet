---
title: "PerplexityWebSearchFilters"
description: "Filters of the Perplexity web search tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityWebSearchFilters"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityWebSearchFilters
```


Filters of the Perplexity web search tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L55)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_AdditionalProperties_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Other keys, sent as they are. A typed property wins over a key of the same name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L58)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_LastUpdatedAfterFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_LastUpdatedAfterFilter"></a>

### LastUpdatedAfterFilter


```csharp
public string? LastUpdatedAfterFilter { get; set; }
```


Maps to `last_updated_after_filter`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L73)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_LastUpdatedBeforeFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_LastUpdatedBeforeFilter"></a>

### LastUpdatedBeforeFilter


```csharp
public string? LastUpdatedBeforeFilter { get; set; }
```


Maps to `last_updated_before_filter`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L76)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchAfterDateFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchAfterDateFilter"></a>

### SearchAfterDateFilter


```csharp
public string? SearchAfterDateFilter { get; set; }
```


Maps to `search_after_date_filter`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L67)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchBeforeDateFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchBeforeDateFilter"></a>

### SearchBeforeDateFilter


```csharp
public string? SearchBeforeDateFilter { get; set; }
```


Maps to `search_before_date_filter`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L70)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchDomainFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchDomainFilter"></a>

### SearchDomainFilter


```csharp
public IReadOnlyList<string>? SearchDomainFilter { get; set; }
```


Domains to include or exclude. Maps to `search_domain_filter`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L61)

<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchRecencyFilter_"></a>
<a id="Vercel_AI_Perplexity_PerplexityWebSearchFilters_SearchRecencyFilter"></a>

### SearchRecencyFilter


```csharp
public PerplexitySearchRecency? SearchRecencyFilter { get; set; }
```


Recency of the results. Maps to `search_recency_filter`.

**Value:** `PerplexitySearchRecency?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L64)
