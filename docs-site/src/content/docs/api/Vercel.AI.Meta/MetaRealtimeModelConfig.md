---
title: "MetaRealtimeModelConfig"
description: "Settings of MetaRealtimeModel. Maps to MetaRealtimeModelConfig. ApiKey and Headers map the upstream Resolvable: a value, a promise or a callback all fit a fu..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaRealtimeModelConfig"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaRealtimeModelConfig
```


Settings of [MetaRealtimeModel](/api/Vercel.AI.Meta/MetaRealtimeModel/). Maps to `MetaRealtimeModelConfig`. [ApiKey](#Vercel_AI_Meta_MetaRealtimeModelConfig_ApiKey) and
[Headers](#Vercel_AI_Meta_MetaRealtimeModelConfig_Headers) map the upstream `Resolvable`: a value, a promise or a callback all fit a function
that returns a task.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L17)

## Constructors

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig__ctor_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_String___System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____"></a>

### `MetaRealtimeModelConfig(string, string, Func<CancellationToken, Task<string>>, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>)`


```csharp
public MetaRealtimeModelConfig(string provider, string baseUrl, Func<CancellationToken, Task<string>> apiKey, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers)
```


Creates a config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `apiKey` | [Func&lt;CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L20)

## Properties

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_ApiKey_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_ApiKey"></a>

### ApiKey


```csharp
public Func<CancellationToken, Task<string>> ApiKey { get; }
```


Resolves the API key, which travels in the session handshake.

**Value:** [Func&lt;CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L40)

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L37)

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_Headers_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers. They never include the key.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L43)

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_Provider_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, for example `meta.realtime`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L34)

<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_RuntimeProbe_"></a>
<a id="Vercel_AI_Meta_MetaRealtimeModelConfig_RuntimeProbe"></a>

### RuntimeProbe


```csharp
public ProviderValues.RuntimeProbe? RuntimeProbe { get; set; }
```


.NET-only. The runtime probe that `isBrowserRuntime` reads. Upstream stubs the `window` global in its
test; a .NET host has no such global.

**Value:** [ProviderValues.RuntimeProbe](/api/Vercel.AI.ProviderUtils/ProviderValues.RuntimeProbe/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaRealtimeModel.cs#L49)
