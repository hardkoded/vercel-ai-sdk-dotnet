---
title: "AlibabaConfig"
description: "Configuration a provider passes to an Alibaba model. Maps to AlibabaConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaConfig"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaConfig"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaConfig
```


Configuration a provider passes to an Alibaba model. Maps to `AlibabaConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L8)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaConfig__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_Dictionary_System_String_System_String____System_Net_Http_HttpClient_"></a>

### `AlibabaConfig(string, string, Func<CancellationToken, Task<Dictionary<string, string?>>>, HttpClient)`


```csharp
public AlibabaConfig(string provider, string baseUrl, Func<CancellationToken, Task<Dictionary<string, string?>>> headers, HttpClient httpClient)
```


Creates a configuration.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;Dictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L11)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaConfig_BaseUrl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API origin the model appends its route to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L28)

<a id="Vercel_AI_Alibaba_AlibabaConfig_Headers_"></a>
<a id="Vercel_AI_Alibaba_AlibabaConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<Dictionary<string, string?>>> Headers { get; }
```


Resolves the request headers on every call (bearer token, custom headers and user agent).

**Value:** [Func&lt;CancellationToken, Task&lt;Dictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L31)

<a id="Vercel_AI_Alibaba_AlibabaConfig_HttpClient_"></a>
<a id="Vercel_AI_Alibaba_AlibabaConfig_HttpClient"></a>

### HttpClient


```csharp
public HttpClient HttpClient { get; }
```


The client every request goes through (upstream `fetch`).

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L34)

<a id="Vercel_AI_Alibaba_AlibabaConfig_Provider_"></a>
<a id="Vercel_AI_Alibaba_AlibabaConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `alibaba.embedding`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaConfig.cs#L25)
