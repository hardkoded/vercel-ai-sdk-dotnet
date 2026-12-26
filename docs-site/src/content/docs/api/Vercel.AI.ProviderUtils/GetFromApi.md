---
title: "GetFromApi"
description: "Sends a GET request and handles the response. Maps to getFromApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "GetFromApi"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_GetFromApi"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class GetFromApi
```


Sends a GET request and handles the response. Maps to `getFromApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetFromApi.cs#L11)

## Methods

<a id="Vercel_AI_ProviderUtils_GetFromApi_GetFromApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_GetFromApi_GetFromApiAsync__1_System_String_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_System_Nullable_System_Boolean__System_String_System_String_"></a>

### `GetFromApiAsync<TResult>(string, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?, bool?, string?, string?)`


```csharp
public static Task<TResult> GetFromApiAsync<TResult>(string url, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null, bool? validateUrl = null, string? credentialedOrigin = null, string? trustedOrigin = null)
```


Sends a GET request. A failed response throws the error of `failedResponseHandler`. A transport failure goes
through [HandleFetchError(Exception, string, object)](/api/Vercel.AI.ProviderUtils/FetchErrors/#Vercel_AI_ProviderUtils_FetchErrors_HandleFetchError_System_Exception_System_String_System_Object_).

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) | URL to request. |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` | Handles a successful response. |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` | Builds the error of a failed response. |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Request headers. A header whose value is `null` is left out. |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancellation token. Maps to `abortSignal`. |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) | Fetch to send with. Defaults to [GetOriginalFetch()](/api/Vercel.AI.ProviderUtils/FetchFunctions/#Vercel_AI_ProviderUtils_FetchFunctions_GetOriginalFetch). |
| `validateUrl` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | `true` when `url` is untrusted (for example taken from a provider response body): it is routed through [FetchWithValidatedRedirectsAsync(string, HeaderCollection, CancellationToken, int, DownloadFetch, string)](/api/Vercel.AI.Util/Download/#Vercel_AI_Util_Download_FetchWithValidatedRedirectsAsync_System_String_Vercel_AI_Util_HeaderCollection_System_Threading_CancellationToken_System_Int32_Vercel_AI_Util_DownloadFetch_System_String_), which rejects private, loopback, and link-local targets and re-validates redirect hops. A blocked URL throws [DownloadError](/api/Vercel.AI.Util/DownloadError/). `false` only for a URL built from a developer-configured endpoint. `null` behaves like `false`. |
| `credentialedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) | When set, `headers` are sent only if `url` is same-origin with it. The user-agent suffix is always kept. |
| `trustedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) | A developer-configured origin, such as the provider's base URL, that is exempt from URL validation when `validateUrl` is `true`. Never derive it from response data. |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetFromApi.cs#L36)
