---
title: "GatewayPerplexitySearchConfig"
description: "Configuration of the Gateway Perplexity Search tool. Maps to PerplexitySearchConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayPerplexitySearchConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayPerplexitySearchConfig
```


Configuration of the Gateway Perplexity Search tool. Maps to `PerplexitySearchConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L103)

## Properties

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_Country_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_Country"></a>

### Country


```csharp
public string? Country { get; set; }
```


Default two-letter ISO 3166-1 alpha-2 country code for regional search results, such as `US`. Maps to `country`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L115)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxResults_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxResults"></a>

### MaxResults


```csharp
public int? MaxResults { get; set; }
```


Default maximum number of search results to return (1-20, default: 10). Maps to `maxResults`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L106)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxTokens_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxTokens"></a>

### MaxTokens


```csharp
public int? MaxTokens { get; set; }
```


Default maximum total tokens across all search results (default: 25000, max: 1000000). Maps to `maxTokens`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L112)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxTokensPerPage_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_MaxTokensPerPage"></a>

### MaxTokensPerPage


```csharp
public int? MaxTokensPerPage { get; set; }
```


Default maximum tokens to extract per search result page (256-2048, default: 2048). Maps to `maxTokensPerPage`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L109)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchDomainFilter_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchDomainFilter"></a>

### SearchDomainFilter


```csharp
public IReadOnlyList<string>? SearchDomainFilter { get; set; }
```


Default list of domains to include or exclude (max 20). Include: `nature.com`. Exclude: `-example.com`.
Maps to `searchDomainFilter`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L121)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchLanguageFilter_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchLanguageFilter"></a>

### SearchLanguageFilter


```csharp
public IReadOnlyList<string>? SearchLanguageFilter { get; set; }
```


Default list of ISO 639-1 language codes to filter results (max 10, lowercase). Maps to `searchLanguageFilter`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L124)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchRecencyFilter_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearchConfig_SearchRecencyFilter"></a>

### SearchRecencyFilter


```csharp
public string? SearchRecencyFilter { get; set; }
```


Default recency filter: `day`, `week`, `month` or `year`. It can't be combined with the
search_after_date or search_before_date input at runtime. Maps to `searchRecencyFilter`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L130)
