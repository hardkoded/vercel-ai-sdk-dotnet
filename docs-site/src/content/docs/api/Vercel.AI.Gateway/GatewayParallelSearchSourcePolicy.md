---
title: "GatewayParallelSearchSourcePolicy"
description: "Source policy of the Gateway Parallel Search tool. Maps to ParallelSearchSourcePolicy."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayParallelSearchSourcePolicy"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayParallelSearchSourcePolicy
```


Source policy of the Gateway Parallel Search tool. Maps to `ParallelSearchSourcePolicy`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L211)

## Properties

<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_AfterDate_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_AfterDate"></a>

### AfterDate


```csharp
public string? AfterDate { get; set; }
```


Only include results published on or after this date (`YYYY-MM-DD`). Maps to `afterDate`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L223)

<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_ExcludeDomains_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_ExcludeDomains"></a>

### ExcludeDomains


```csharp
public IReadOnlyList<string>? ExcludeDomains { get; set; }
```


Domains or domain/path prefixes to exclude from results, such as `reddit.com`. Maps to `excludeDomains`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L220)

<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_IncludeDomains_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_IncludeDomains"></a>

### IncludeDomains


```csharp
public IReadOnlyList<string>? IncludeDomains { get; set; }
```


Domains or domain/path prefixes to restrict results to, such as `wikipedia.org` or `docs.python.org/3`.
When set, [ExcludeDomains](#Vercel_AI_Gateway_GatewayParallelSearchSourcePolicy_ExcludeDomains) is ignored. Maps to `includeDomains`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L217)
