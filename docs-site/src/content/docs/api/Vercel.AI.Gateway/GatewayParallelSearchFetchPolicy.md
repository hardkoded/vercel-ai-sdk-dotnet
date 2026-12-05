---
title: "GatewayParallelSearchFetchPolicy"
description: "Fetch policy of the Gateway Parallel Search tool. Maps to ParallelSearchFetchPolicy."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayParallelSearchFetchPolicy"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayParallelSearchFetchPolicy
```


Fetch policy of the Gateway Parallel Search tool. Maps to `ParallelSearchFetchPolicy`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L281)

## Properties

<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_DisableCacheFallback_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_DisableCacheFallback"></a>

### DisableCacheFallback


```csharp
public bool? DisableCacheFallback { get; set; }
```


Return an error instead of falling back to older cached content when a live fetch fails or times out. Defaults to false. Maps to `disableCacheFallback`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L290)

<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_MaxAgeSeconds_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_MaxAgeSeconds"></a>

### MaxAgeSeconds


```csharp
public int? MaxAgeSeconds { get; set; }
```


Maximum age in seconds of cached content before a live fetch is attempted. Minimum 600; lower values are raised to 600. Maps to `maxAgeSeconds`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L284)

<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_TimeoutSeconds_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearchFetchPolicy_TimeoutSeconds"></a>

### TimeoutSeconds


```csharp
public int? TimeoutSeconds { get; set; }
```


Timeout in seconds for a live fetch when content is not cached. The Gateway caps it to stay within its own tool timeout. Maps to `timeoutSeconds`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L287)
