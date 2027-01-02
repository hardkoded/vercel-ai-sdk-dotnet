---
title: "ApiException"
description: "The provider returned a non-success HTTP status after retries. This is the port's single API-call error type: upstream's APICallError (the former Util.ApiExc..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ApiException"
  hidden: true
---

<a id="Vercel_AI_Provider_ApiException"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class ApiException : AiSdkException, ISerializable
```


The provider returned a non-success HTTP status after retries. This is the port's single API-call error type:
upstream's `APICallError` (the former `Util.ApiException` was unified into it in #2366, so
`catch (ApiException)` and [IsInstance(object)](#Vercel_AI_Provider_ApiException_IsInstance_System_Object_) agree).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

**Derived:** [MetaVideoContentDeliveryError](/api/Vercel.AI.Meta/MetaVideoContentDeliveryError/), [AuthenticationException](/api/Vercel.AI.Provider/AuthenticationException/), [BadRequestException](/api/Vercel.AI.Provider/BadRequestException/), [InternalServerException](/api/Vercel.AI.Provider/InternalServerException/), [NotFoundException](/api/Vercel.AI.Provider/NotFoundException/), [PermissionDeniedException](/api/Vercel.AI.Provider/PermissionDeniedException/), [RateLimitException](/api/Vercel.AI.Provider/RateLimitException/), [UnprocessableEntityException](/api/Vercel.AI.Provider/UnprocessableEntityException/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L26)

## Constructors

<a id="Vercel_AI_Provider_ApiException__ctor_"></a>
<a id="Vercel_AI_Provider_ApiException__ctor_System_String_System_Int32_System_String_"></a>

### ApiException(string, int, string?)


```csharp
public ApiException(string message, int statusCode, string? responseBody)
```


Creates an API exception.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `responseBody` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L35)

<a id="Vercel_AI_Provider_ApiException__ctor_System_String_System_Int32_System_String_System_Exception_"></a>

### ApiException(string, int, string?, Exception)


```csharp
public ApiException(string message, int statusCode, string? responseBody, Exception innerException)
```


Creates an API exception caused by `innerException`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `responseBody` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `innerException` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L43)

<a id="Vercel_AI_Provider_ApiException__ctor_System_String_System_String_System_Object_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_Exception_System_Nullable_System_Boolean__System_Object_"></a>

### `ApiException(string, string?, object?, int?, IReadOnlyDictionary<string, string>?, string?, Exception?, bool?, object?)`


```csharp
public ApiException(string message, string? url, object? requestBodyValues, int? statusCode = null, IReadOnlyDictionary<string, string>? responseHeaders = null, string? responseBody = null, Exception? cause = null, bool? isRetryable = null, object? data = null)
```


Creates an API exception from a failed call's parts, the shape the former `Util.ApiException` had.
`statusCode` is null for connection failures that never got a response; [StatusCode](#Vercel_AI_Provider_ApiException_StatusCode)
then reads 0.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `statusCode` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `responseHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `responseBody` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |
| `isRetryable` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `data` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L60)

## Fields

<a id="Vercel_AI_Provider_ApiException_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_APICallError"
```


Marker of upstream's `APICallError`, kept for parity with the marker-based error checks.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L29)

## Properties

<a id="Vercel_AI_Provider_ApiException_Cause_"></a>
<a id="Vercel_AI_Provider_ApiException_Cause"></a>

### Cause


```csharp
public Exception? Cause { get; }
```


Underlying cause, when the exception was created with one. Maps to `APICallError.cause`.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L83)

<a id="Vercel_AI_Provider_ApiException_ErrorData_"></a>
<a id="Vercel_AI_Provider_ApiException_ErrorData"></a>

### ErrorData


```csharp
public object? ErrorData { get; init; }
```


The provider error parsed from the response body, when the handler could parse it.
Maps to `APICallError.data`. Named `ErrorData` because [Data](https://learn.microsoft.com/dotnet/api/system.exception.data) already exists.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L116)

<a id="Vercel_AI_Provider_ApiException_ErrorName_"></a>
<a id="Vercel_AI_Provider_ApiException_ErrorName"></a>

### ErrorName


```csharp
public string ErrorName { get; }
```


Upstream error name. Maps to `APICallError.name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L32)

<a id="Vercel_AI_Provider_ApiException_IsRetryable_"></a>
<a id="Vercel_AI_Provider_ApiException_IsRetryable"></a>

### IsRetryable


```csharp
public bool IsRetryable { get; init; }
```


True when the call can be retried. Defaults to 408, 409, 429, and 500 and above, like `APICallError.isRetryable`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L131)

<a id="Vercel_AI_Provider_ApiException_RequestBodyValues_"></a>
<a id="Vercel_AI_Provider_ApiException_RequestBodyValues"></a>

### RequestBodyValues


```csharp
public object? RequestBodyValues { get; init; }
```


Request body values the call was made with. Set by the response handlers.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L95)

<a id="Vercel_AI_Provider_ApiException_ResponseBody_"></a>
<a id="Vercel_AI_Provider_ApiException_ResponseBody"></a>

### ResponseBody


```csharp
public string? ResponseBody { get; }
```


Raw response body, when the provider sent one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L89)

<a id="Vercel_AI_Provider_ApiException_ResponseHeaders_"></a>
<a id="Vercel_AI_Provider_ApiException_ResponseHeaders"></a>

### ResponseHeaders


```csharp
public IReadOnlyDictionary<string, string>? ResponseHeaders { get; init; }
```


Response headers, when the handler had them.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L110)

<a id="Vercel_AI_Provider_ApiException_StatusCode_"></a>
<a id="Vercel_AI_Provider_ApiException_StatusCode"></a>

### StatusCode


```csharp
public int StatusCode { get; }
```


HTTP status code.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L86)

<a id="Vercel_AI_Provider_ApiException_Url_"></a>
<a id="Vercel_AI_Provider_ApiException_Url"></a>

### Url


```csharp
public string? Url { get; init; }
```


URL of the failed request. Set by the response handlers.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L92)

## Methods

<a id="Vercel_AI_Provider_ApiException_GetHeader_"></a>
<a id="Vercel_AI_Provider_ApiException_GetHeader_System_String_"></a>

### GetHeader(string?)


```csharp
public string? GetHeader(string? name)
```


Reads a response header, ignoring case.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L146)

<a id="Vercel_AI_Provider_ApiException_IsInstance_"></a>
<a id="Vercel_AI_Provider_ApiException_IsInstance_System_Object_"></a>

### IsInstance(object?)


```csharp
public static bool IsInstance(object? error)
```


Returns whether `error` is an API exception. Maps to `APICallError.isInstance`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/Errors.cs#L140)
