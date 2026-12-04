---
title: "PostToApi"
description: "Sends POST requests and handles the response. Maps to postJsonToApi, postFormDataToApi, and postToApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "PostToApi"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_PostToApi"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class PostToApi
```


Sends POST requests and handles the response. Maps to `postJsonToApi`, `postFormDataToApi`, and `postToApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L30)

## Methods

<a id="Vercel_AI_ProviderUtils_PostToApi_PostFormDataToApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApi_PostFormDataToApiAsync__1_System_String_System_Net_Http_MultipartFormDataContent_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_"></a>

### `PostFormDataToApiAsync<TResult>(string, MultipartFormDataContent, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?)`


```csharp
public static Task<TResult> PostFormDataToApiAsync<TResult>(string url, MultipartFormDataContent formData, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null)
```


Sends &lt;code class="paramref"&gt;formData&lt;/code&gt;. Maps to `postFormDataToApi`. An error reports each text part by name, and each file part by its file name.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `formData` | [MultipartFormDataContent](https://learn.microsoft.com/dotnet/api/system.net.http.multipartformdatacontent) |  |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` |  |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L67)

<a id="Vercel_AI_ProviderUtils_PostToApi_PostJsonToApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApi_PostJsonToApiAsync__1_System_String_System_Object_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_"></a>

### `PostJsonToApiAsync<TResult>(string, object?, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?)`


```csharp
public static Task<TResult> PostJsonToApiAsync<TResult>(string url, object? body, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null)
```


Sends &lt;code class="paramref"&gt;body&lt;/code&gt; as JSON. Maps to `postJsonToApi`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `body` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` |  |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L33)

<a id="Vercel_AI_ProviderUtils_PostToApi_PostToApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApi_PostToApiAsync__1_System_String_Vercel_AI_ProviderUtils_PostToApiBody_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_"></a>

### `PostToApiAsync<TResult>(string, PostToApiBody, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?)`


```csharp
public static Task<TResult> PostToApiAsync<TResult>(string url, PostToApiBody body, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null)
```


Sends &lt;code class="paramref"&gt;body&lt;/code&gt; with POST. Maps to `postToApi`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `body` | [PostToApiBody](/api/Vercel.AI.ProviderUtils/PostToApiBody/) |  |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` |  |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L111)
