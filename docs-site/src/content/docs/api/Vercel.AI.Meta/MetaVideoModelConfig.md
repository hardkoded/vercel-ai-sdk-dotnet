---
title: "MetaVideoModelConfig"
description: "Configuration of MetaVideoModel. Maps to MetaVideoModelConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoModelConfig"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoModelConfig"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoModelConfig
```


Configuration of [MetaVideoModel](/api/Vercel.AI.Meta/MetaVideoModel/). Maps to `MetaVideoModelConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L18)

## Constructors

<a id="Vercel_AI_Meta_MetaVideoModelConfig__ctor_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____System_Net_Http_HttpClient_"></a>

### `MetaVideoModelConfig(string, string, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>, HttpClient)`


```csharp
public MetaVideoModelConfig(string provider, string baseUrl, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers, HttpClient httpClient)
```


Creates a config. `headers` maps `headers`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L21)

## Properties

<a id="Vercel_AI_Meta_MetaVideoModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L38)

<a id="Vercel_AI_Meta_MetaVideoModelConfig_CurrentDate_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_CurrentDate"></a>

### CurrentDate


```csharp
public Func<DateTime>? CurrentDate { get; set; }
```


Sets the response timestamp and defaults to UTC now. Maps to `_internal.currentDate`.

**Value:** [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L50)

<a id="Vercel_AI_Meta_MetaVideoModelConfig_DownloadHttpClient_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_DownloadHttpClient"></a>

### DownloadHttpClient


```csharp
public HttpClient? DownloadHttpClient { get; set; }
```


Client for redirect hops off the API origin. It must not follow redirects. Defaults to a client that does not.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L47)

<a id="Vercel_AI_Meta_MetaVideoModelConfig_Headers_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers, including the credential.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L41)

<a id="Vercel_AI_Meta_MetaVideoModelConfig_HttpClient_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_HttpClient"></a>

### HttpClient


```csharp
public HttpClient HttpClient { get; }
```


Maps `fetch`: the HTTP client for API calls.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L44)

<a id="Vercel_AI_Meta_MetaVideoModelConfig_Provider_"></a>
<a id="Vercel_AI_Meta_MetaVideoModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, for example `meta.video`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModel.cs#L35)
