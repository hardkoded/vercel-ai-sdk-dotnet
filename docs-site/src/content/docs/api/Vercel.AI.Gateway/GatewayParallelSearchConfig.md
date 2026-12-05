---
title: "GatewayParallelSearchConfig"
description: "Configuration of the Gateway Parallel Search tool. Maps to ParallelSearchConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayParallelSearchConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayParallelSearchConfig
```


Configuration of the Gateway Parallel Search tool. Maps to `ParallelSearchConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L142)

## Properties

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Excerpts_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Excerpts"></a>

### Excerpts


```csharp
public GatewayParallelSearchExcerpts? Excerpts { get; set; }
```


Default excerpt configuration for controlling result length. Maps to `excerpts`.

**Value:** [GatewayParallelSearchExcerpts](/api/Vercel.AI.Gateway/GatewayParallelSearchExcerpts/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L157)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_FetchPolicy_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_FetchPolicy"></a>

### FetchPolicy


```csharp
public GatewayParallelSearchFetchPolicy? FetchPolicy { get; set; }
```


Default fetch policy for controlling content freshness. Maps to `fetchPolicy`.

**Value:** [GatewayParallelSearchFetchPolicy](/api/Vercel.AI.Gateway/GatewayParallelSearchFetchPolicy/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L163)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Location_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Location"></a>

### Location


```csharp
public string? Location { get; set; }
```


ISO 3166-1 alpha-2 country code to localize results, such as `us`. Invalid codes are ignored with a warning. Maps to `location`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L166)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_MaxCharsTotal_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_MaxCharsTotal"></a>

### MaxCharsTotal


```csharp
public int? MaxCharsTotal { get; set; }
```


Maximum total characters across all result excerpts. Maps to `maxCharsTotal`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L160)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_MaxResults_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_MaxResults"></a>

### MaxResults


```csharp
public int? MaxResults { get; set; }
```


Default maximum number of results to return (1-20, default: 10). Maps to `maxResults`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L151)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Mode_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_Mode"></a>

### Mode


```csharp
public string? Mode { get; set; }
```


Search mode: `turbo`, `fast`, `basic` (the default), `advanced`, or the deprecated
`one-shot` (runs as `basic`) and `agentic` (runs as `advanced`). Maps to `mode`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L148)

<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_SourcePolicy_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchConfig_SourcePolicy"></a>

### SourcePolicy


```csharp
public GatewayParallelSearchSourcePolicy? SourcePolicy { get; set; }
```


Default source policy for controlling which domains to include or exclude. Maps to `sourcePolicy`.

**Value:** [GatewayParallelSearchSourcePolicy](/api/Vercel.AI.Gateway/GatewayParallelSearchSourcePolicy/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L154)
