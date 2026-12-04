---
title: "FetchRequestInit"
description: "The options of one FetchFunction call. Maps to the RequestInit that upstream passes to fetch."
editUrl: false
prev: false
next: false
sidebar:
  label: "FetchRequestInit"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_FetchRequestInit"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class FetchRequestInit
```


The options of one [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) call. Maps to the `RequestInit` that upstream passes to `fetch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L10)

## Properties

<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Body_"></a>
<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Body"></a>

### Body


```csharp
public HttpContent? Body { get; init; }
```


Request body. Maps to `body`. A streamed body is sent as it is read, like upstream's `duplex: 'half'`.

**Value:** [HttpContent](https://learn.microsoft.com/dotnet/api/system.net.http.httpcontent)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L20)

<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Headers_"></a>
<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


Request headers, with lower-case names. A `Content-Type` header belongs to [Body](#Vercel_AI_ProviderUtils_FetchRequestInit_Body).

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L16)

<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Method_"></a>
<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Method"></a>

### Method


```csharp
public string Method { get; init; }
```


HTTP method. Defaults to `GET`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L13)

<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Redirect_"></a>
<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Redirect"></a>

### Redirect


```csharp
public string? Redirect { get; init; }
```


`manual` when the caller follows redirects itself. `null` lets the fetch follow them.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L23)

<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Signal_"></a>
<a id="Vercel_AI_ProviderUtils_FetchRequestInit_Signal"></a>

### Signal


```csharp
public CancellationToken Signal { get; init; }
```


Cancellation token. Maps to `signal`.

**Value:** [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L26)
