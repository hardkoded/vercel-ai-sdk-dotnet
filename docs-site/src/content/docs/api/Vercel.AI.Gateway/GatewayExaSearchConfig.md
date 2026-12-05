---
title: "GatewayExaSearchConfig"
description: "Configuration of the Gateway Exa Search tool. Maps to ExaSearchConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayExaSearchConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayExaSearchConfig
```


Configuration of the Gateway Exa Search tool. Maps to `ExaSearchConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L154)

## Properties

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Category_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Category"></a>

### Category


```csharp
public string? Category { get; set; }
```


Default category filter: `company`, `people`, `research paper`, `news`, `personal site` or
`financial report`. Maps to `category`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L166)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Contents_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Contents"></a>

### Contents


```csharp
public GatewayExaSearchContentsConfig? Contents { get; set; }
```


Default content extraction controls. Maps to `contents`.

**Value:** [GatewayExaSearchContentsConfig](/api/Vercel.AI.Gateway/GatewayExaSearchContentsConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L184)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_EndPublishedDate_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_EndPublishedDate"></a>

### EndPublishedDate


```csharp
public string? EndPublishedDate { get; set; }
```


Default end of the published date filter, in ISO 8601 format. Maps to `endPublishedDate`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L181)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_ExcludeDomains_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_ExcludeDomains"></a>

### ExcludeDomains


```csharp
public IReadOnlyList<string>? ExcludeDomains { get; set; }
```


Default domains to exclude. Maps to `excludeDomains`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L175)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_IncludeDomains_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_IncludeDomains"></a>

### IncludeDomains


```csharp
public IReadOnlyList<string>? IncludeDomains { get; set; }
```


Default domains to include. Maps to `includeDomains`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L172)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_NumResults_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_NumResults"></a>

### NumResults


```csharp
public int? NumResults { get; set; }
```


Default maximum number of results to return (1-100, default: 10). Maps to `numResults`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L160)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_StartPublishedDate_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_StartPublishedDate"></a>

### StartPublishedDate


```csharp
public string? StartPublishedDate { get; set; }
```


Default start of the published date filter, in ISO 8601 format. Maps to `startPublishedDate`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L178)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Type_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_Type"></a>

### Type


```csharp
public string? Type { get; set; }
```


Default search method: `auto`, `fast` or `instant`. Exa defaults to `auto` when omitted. Maps to `type`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L157)

<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_UserLocation_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchConfig_UserLocation"></a>

### UserLocation


```csharp
public string? UserLocation { get; set; }
```


Default two-letter ISO country code for location-aware search. Maps to `userLocation`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L169)
