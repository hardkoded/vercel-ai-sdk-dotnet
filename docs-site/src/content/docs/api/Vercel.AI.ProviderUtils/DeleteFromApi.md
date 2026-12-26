---
title: "DeleteFromApi"
description: "Sends a DELETE request. Maps to deleteFromApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeleteFromApi"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_DeleteFromApi"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class DeleteFromApi
```


Sends a DELETE request. Maps to `deleteFromApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/DeleteFromApi.cs#L10)

## Methods

<a id="Vercel_AI_ProviderUtils_DeleteFromApi_DeleteFromApiAsync_"></a>
<a id="Vercel_AI_ProviderUtils_DeleteFromApi_DeleteFromApiAsync__1_System_String_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_"></a>

### `DeleteFromApiAsync<TResult>(string, ResponseHandler<TResult>, ResponseHandler<Exception>, IReadOnlyDictionary<string, string?>?, CancellationToken, FetchFunction?)`


```csharp
public static Task<TResult> DeleteFromApiAsync<TResult>(string url, ResponseHandler<TResult> successfulResponseHandler, ResponseHandler<Exception> failedResponseHandler, IReadOnlyDictionary<string, string?>? headers = null, CancellationToken abortSignal = default, FetchFunction? fetch = null)
```


Sends a DELETE request. For URLs built from developer-configured endpoints only: there is no untrusted-URL validation path
(use [GetFromApiAsync&lt;TResult&gt;(string, ResponseHandler&lt;TResult&gt;, ResponseHandler&lt;Exception&gt;, IReadOnlyDictionary&lt;string, string&gt;, CancellationToken, FetchFunction, bool?, string, string)](/api/Vercel.AI.ProviderUtils/GetFromApi/#Vercel_AI_ProviderUtils_GetFromApi_GetFromApiAsync__1_System_String_Vercel_AI_ProviderUtils_ResponseHandler___0__Vercel_AI_ProviderUtils_ResponseHandler_System_Exception__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_Vercel_AI_ProviderUtils_FetchFunction_System_Nullable_System_Boolean__System_String_System_String_) with `validateUrl` for response-supplied URLs).

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `successfulResponseHandler` | `ResponseHandler&lt;TResult&gt;` |  |
| `failedResponseHandler` | `ResponseHandler&lt;Exception&gt;` |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `abortSignal` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `fetch` | [FetchFunction](/api/Vercel.AI.ProviderUtils/FetchFunction/) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/DeleteFromApi.cs#L16)
