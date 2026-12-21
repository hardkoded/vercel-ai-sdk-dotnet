---
title: "GoogleLanguageModelConfig"
description: "Per-model config of GoogleLanguageModel. Maps the upstream GoogleLanguageModelConfig. Headers maps the upstream Resolvable: an object, a promise, a callback..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleLanguageModelConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleLanguageModelConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleLanguageModelConfig
```


Per-model config of [GoogleLanguageModel](/api/Vercel.AI.Google/GoogleLanguageModel/). Maps the upstream `GoogleLanguageModelConfig`.
[Headers](#Vercel_AI_Google_GoogleLanguageModelConfig_Headers) maps the upstream `Resolvable`: an object, a promise, a callback or an async callback
are all a function that returns a task. Only `provider`, `baseURL` and `headers` are mapped;
the id generator and the supported URLs come from the [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1643)

## Constructors

<a id="Vercel_AI_Google_GoogleLanguageModelConfig__ctor_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____"></a>

### `GoogleLanguageModelConfig(string, string, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>)`


```csharp
public GoogleLanguageModelConfig(string provider, string baseUrl, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers)
```


Creates a config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1646)

## Properties

<a id="Vercel_AI_Google_GoogleLanguageModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1661)

<a id="Vercel_AI_Google_GoogleLanguageModelConfig_DownloadToolResultFiles_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelConfig_DownloadToolResultFiles"></a>

### DownloadToolResultFiles


```csharp
public DownloadToolResultFilesConfig? DownloadToolResultFiles { get; set; }
```


Settings for downloading remote files in tool results before conversion. Maps to `downloadToolResultFiles`.

**Value:** [DownloadToolResultFilesConfig](/api/Vercel.AI.Google/DownloadToolResultFilesConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1667)

<a id="Vercel_AI_Google_GoogleLanguageModelConfig_Headers_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers, including the credential.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1664)

<a id="Vercel_AI_Google_GoogleLanguageModelConfig_Provider_"></a>
<a id="Vercel_AI_Google_GoogleLanguageModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, for example `google.generative-ai`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1658)
