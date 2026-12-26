---
title: "PostMultipartStreamToApi"
description: "Sends a streaming multipart/form-data request. Maps to postMultipartStreamToApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "PostMultipartStreamToApi"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_PostMultipartStreamToApi"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class PostMultipartStreamToApi
```


Sends a streaming multipart/form-data request. Maps to `postMultipartStreamToApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L88)

## Methods

<a id="Vercel_AI_ProviderUtils_PostMultipartStreamToApi_PostMultipartStreamToApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_PostMultipartStreamToApi_PostMultipartStreamToApiAsync__1_System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_ProviderUtils_MultipartStreamPart__Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_"></a>

### `PostMultipartStreamToApiAsync<TResult>(string, IReadOnlyList<MultipartStreamPart>, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?)`


```csharp
public static Task<TResult> PostMultipartStreamToApiAsync<TResult>(string url, IReadOnlyList<MultipartStreamPart> parts, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null)
```


POSTs a multipart/form-data body as a request stream, so file parts backed by a [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) are sent without buffering
the full file in memory. Callers with fully buffered payloads can keep using [PostFormDataToApiAsync&lt;TResult&gt;(string, MultipartFormDataContent, ResponseHandler&lt;TResult&gt;, ResponseHandler&lt;Exception&gt;, IReadOnlyDictionary&lt;string, string&gt;, CancellationToken, FetchFunction)](/api/Vercel.AI.ProviderUtils/PostToApi/#Vercel_AI_ProviderUtils_PostToApi_PostFormDataToApiAsync__1_System_String_System_Net_Http_MultipartFormDataContent_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_).
After a failed or abandoned request every source stream is released.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parts` | [IReadOnlyList&lt;MultipartStreamPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` |  |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostMultipartStreamToApi.cs#L95)
