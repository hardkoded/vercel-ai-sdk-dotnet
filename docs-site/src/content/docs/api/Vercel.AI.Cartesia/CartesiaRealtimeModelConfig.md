---
title: "CartesiaRealtimeModelConfig"
description: "Settings of CartesiaRealtimeModel. Maps to CartesiaRealtimeModelConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaRealtimeModelConfig"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaRealtimeModelConfig
```


Settings of [CartesiaRealtimeModel](/api/Vercel.AI.Cartesia/CartesiaRealtimeModel/). Maps to `CartesiaRealtimeModelConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L36)

## Constructors

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig__ctor_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig__ctor_System_String_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____"></a>

### `CartesiaRealtimeModelConfig(string, string, string, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>)`


```csharp
public CartesiaRealtimeModelConfig(string provider, string baseUrl, string version, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers)
```


Creates a config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `version` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L39)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L56)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_CurrentDate_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_CurrentDate"></a>

### CurrentDate


```csharp
public Func<DateTime>? CurrentDate { get; set; }
```


Maps `_internal.currentDate`.

**Value:** [Func&lt;DateTime&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L68)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Headers_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers, including the credential.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L62)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_HttpClient_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_HttpClient"></a>

### HttpClient


```csharp
public HttpClient? HttpClient { get; set; }
```


Maps `fetch`: the HTTP client used to mint client secrets. Defaults to a shared client.

**Value:** [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L65)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Provider_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, for example `cartesia.realtime`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L53)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Version_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeModelConfig_Version"></a>

### Version


```csharp
public string Version { get; }
```


The Cartesia API version, sent as `cartesia_version`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L59)
