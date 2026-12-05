---
title: "GatewayParallelSearchExcerpts"
description: "Excerpt configuration of the Gateway Parallel Search tool. Maps to ParallelSearchExcerpts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayParallelSearchExcerpts"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayParallelSearchExcerpts"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayParallelSearchExcerpts
```


Excerpt configuration of the Gateway Parallel Search tool. Maps to `ParallelSearchExcerpts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L252)

## Properties

<a id="Vercel_AI_Gateway_GatewayParallelSearchExcerpts_MaxCharsPerResult_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchExcerpts_MaxCharsPerResult"></a>

### MaxCharsPerResult


```csharp
public int? MaxCharsPerResult { get; set; }
```


Maximum characters per result. Maps to `maxCharsPerResult`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L255)

<a id="Vercel_AI_Gateway_GatewayParallelSearchExcerpts_MaxCharsTotal_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchExcerpts_MaxCharsTotal"></a>

### MaxCharsTotal


```csharp
[Obsolete("Use GatewayParallelSearchConfig.MaxCharsTotal instead.")]
public int? MaxCharsTotal { get; set; }
```


Maximum total characters across all results. Deprecated: use [MaxCharsTotal](/api/Vercel.AI.Gateway/GatewayParallelSearchConfig/#Vercel_AI_Gateway_GatewayParallelSearchConfig_MaxCharsTotal). Maps to `maxCharsTotal`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L258)
