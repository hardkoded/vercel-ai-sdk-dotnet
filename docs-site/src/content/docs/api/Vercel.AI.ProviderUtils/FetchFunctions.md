---
title: "FetchFunctions"
description: "The fetch that a call uses when none is passed. Maps to getOriginalFetch (globalThis.fetch)."
editUrl: false
prev: false
next: false
sidebar:
  label: "FetchFunctions"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_FetchFunctions"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class FetchFunctions
```


The fetch that a call uses when none is passed. Maps to `getOriginalFetch` (`globalThis.fetch`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L33)

## Properties

<a id="Vercel_AI_ProviderUtils_FetchFunctions_GlobalFetch_"></a>
<a id="Vercel_AI_ProviderUtils_FetchFunctions_GlobalFetch"></a>

### GlobalFetch


```csharp
public static FetchFunction? GlobalFetch { get; set; }
```


Replaces the default fetch, like assigning `globalThis.fetch`. `null` restores the [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) fetch.

**Value:** [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L40)

## Methods

<a id="Vercel_AI_ProviderUtils_FetchFunctions_GetOriginalFetch_"></a>
<a id="Vercel_AI_ProviderUtils_FetchFunctions_GetOriginalFetch"></a>

### GetOriginalFetch()


```csharp
public static FetchFunction GetOriginalFetch()
```


Returns [GlobalFetch](#Vercel_AI_ProviderUtils_FetchFunctions_GlobalFetch), or a fetch that sends through a shared [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Returns:** [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L43)
