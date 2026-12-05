---
title: "InjectFetchHeaders"
description: "Injects custom headers and the ai-sdk-amazon-bedrock user agent into a fetch request. Maps to injectFetchHeaders in inject-fetch-headers.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "InjectFetchHeaders"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_InjectFetchHeaders"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public static class InjectFetchHeaders
```


Injects custom headers and the `ai-sdk-amazon-bedrock` user agent into a fetch request.
Maps to `injectFetchHeaders` in `inject-fetch-headers.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/InjectFetchHeaders.cs#L14)

## Methods

<a id="Vercel_AI_AmazonBedrock_InjectFetchHeaders_Create_"></a>
<a id="Vercel_AI_AmazonBedrock_InjectFetchHeaders_Create__1_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Func_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_Tasks_Task___0___System_String_System_String_"></a>

### `Create<TResponse>(IReadOnlyDictionary<string, string>, Func<string, IReadOnlyDictionary<string, string>, Task<TResponse>>, string, string?)`


```csharp
public static Func<string, IReadOnlyDictionary<string, string?>?, Task<TResponse>> Create<TResponse>(IReadOnlyDictionary<string, string> customHeaders, Func<string, IReadOnlyDictionary<string, string>, Task<TResponse>> fetch, string runtimeEnvironmentUserAgent = "runtime/dotnet", string? version = null)
```


Wraps &lt;code class="paramref"&gt;fetch&lt;/code&gt; so every call sends the init headers (lower-cased), then
&lt;code class="paramref"&gt;customHeaders&lt;/code&gt; on top, then the user agent suffix.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResponse` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `customHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | The headers to inject. They win over the init headers. |
| `fetch` | [Func&lt;string, IReadOnlyDictionary&lt;string, string&gt;, Task&lt;TResponse&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | The wrapped fetch. It receives the URL and the merged headers. |
| `runtimeEnvironmentUserAgent` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The runtime segment of the user agent. Defaults to `runtime/dotnet`. Maps to `getRuntimeEnvironmentUserAgent()`. |
| `version` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The SDK version in the user agent. Defaults to the SDK version. Maps to `VERSION`. |

**Returns:** [Func&lt;string, IReadOnlyDictionary&lt;string, string&gt;, Task&lt;TResponse&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/InjectFetchHeaders.cs#L27)
