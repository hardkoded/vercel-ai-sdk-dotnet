---
title: "ResponseHandlers"
description: "Response handlers for binary, event stream, and error responses. Maps to createBinaryResponseHandler, createBinaryStreamResponseHandler, createEventSourceRes..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponseHandlers"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ResponseHandlers"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class ResponseHandlers
```


Response handlers for binary, event stream, and error responses.
Maps to `createBinaryResponseHandler`, `createBinaryStreamResponseHandler`,
`createEventSourceResponseHandler`, `createJsonErrorResponseHandler`,
and `createStatusCodeErrorResponseHandler`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L85)

## Methods

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateBinaryResponseAsync_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateBinaryResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Threading_CancellationToken_"></a>

### CreateBinaryResponseAsync(HttpResponseMessage, string, object?, CancellationToken)


```csharp
public static Task<ResponseHandlerResult<byte[]>> CreateBinaryResponseAsync(HttpResponseMessage response, string url, object? requestBodyValues = null, CancellationToken cancellationToken = default)
```


Reads the body as bytes. Maps to `createBinaryResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ResponseHandlerResult&lt;byte\[\]&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [ApiException](/api/Vercel.AI.Provider/ApiException/) | The response has no body. |
| [DownloadError](/api/Vercel.AI.Util/DownloadError/) | The body is larger than [DefaultMaxBytes](/api/Vercel.AI.Util/Download/#Vercel_AI_Util_Download_DefaultMaxBytes). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L370)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateBinaryStreamResponseAsync_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateBinaryStreamResponseAsync_System_Net_Http_HttpResponseMessage_"></a>

### CreateBinaryStreamResponseAsync(HttpResponseMessage)


```csharp
public static Task<ResponseHandlerResult<Stream>> CreateBinaryStreamResponseAsync(HttpResponseMessage response)
```


Passes the body through as a stream. A read failure of the body is rethrown as a retryable
[ApiException](/api/Vercel.AI.Provider/ApiException/). The stream owns the response and releases it when disposed.
Maps to `createBinaryStreamResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |

**Returns:** [Task&lt;ResponseHandlerResult&lt;Stream&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [EmptyResponseBodyError](/api/Vercel.AI.Util/EmptyResponseBodyError/) | The response has no body. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L405)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateEventSourceResponseAsync_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateEventSourceResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Text_Json_Nodes_JsonNode_System_Threading_CancellationToken_System_Int32_"></a>

### CreateEventSourceResponseAsync(HttpResponseMessage, string, object?, JsonNode?, CancellationToken, int)


```csharp
public static Task<ResponseHandlerResult<IAsyncEnumerable<JsonParseResult>>> CreateEventSourceResponseAsync(HttpResponseMessage response, string url, object? requestBodyValues, JsonNode? schema, CancellationToken cancellationToken = default, int maxEventSize = 67108864)
```


Parses a Server-Sent Event body into JSON values. A read failure on the successful response is
rethrown as a retryable [ApiException](/api/Vercel.AI.Provider/ApiException/) that keeps the status, URL, headers, and cause.
An event larger than `maxEventSize` characters fails the stream with a
[ParseError](/api/Vercel.AI.ProviderUtils/ParseError/) and releases the response.
Maps to `createEventSourceResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `schema` | [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `maxEventSize` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [Task&lt;ResponseHandlerResult&lt;IAsyncEnumerable&lt;JsonParseResult&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [EmptyResponseBodyError](/api/Vercel.AI.Util/EmptyResponseBodyError/) | The response has no body. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L464)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonErrorResponseAsync_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonErrorResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Text_Json_Nodes_JsonNode_System_Func_System_Text_Json_JsonElement_System_String__System_Threading_CancellationToken_"></a>

### `CreateJsonErrorResponseAsync(HttpResponseMessage, string, object?, JsonNode?, Func<JsonElement, string>, CancellationToken)`


```csharp
public static Task<ApiException> CreateJsonErrorResponseAsync(HttpResponseMessage response, string url, object? requestBodyValues, JsonNode? errorSchema, Func<JsonElement, string> errorToMessage, CancellationToken cancellationToken = default)
```


Builds an [ApiException](/api/Vercel.AI.Provider/ApiException/) from an error response whose body is JSON.
The message comes from `errorToMessage`. When the body is not valid for the schema, the status text is used.
Maps to `createJsonErrorResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `errorSchema` | [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode) |  |
| `errorToMessage` | [Func&lt;JsonElement, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ApiException&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [DownloadError](/api/Vercel.AI.Util/DownloadError/) | The body is larger than [DefaultMaxBytes](/api/Vercel.AI.Util/Download/#Vercel_AI_Util_Download_DefaultMaxBytes). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L543)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonErrorResponseHandler_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonErrorResponseHandler_System_Text_Json_Nodes_JsonNode_System_Func_System_Text_Json_JsonElement_System_String__"></a>

### `CreateJsonErrorResponseHandler(JsonNode?, Func<JsonElement, string>)`


```csharp
public static ResponseHandler<Exception> CreateJsonErrorResponseHandler(JsonNode? errorSchema, Func<JsonElement, string> errorToMessage)
```


Creates a handler of failed responses that builds the error with [CreateJsonErrorResponseAsync(HttpResponseMessage, string, object, JsonNode, Func&lt;JsonElement, string&gt;, CancellationToken)](#Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonErrorResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Text_Json_Nodes_JsonNode_System_Func_System_Text_Json_JsonElement_System_String__System_Threading_CancellationToken_). Maps to `createJsonErrorResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `errorSchema` | [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode) |  |
| `errorToMessage` | [Func&lt;JsonElement, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** `ResponseHandler&lt;Exception&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L520)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonResponseHandler_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateJsonResponseHandler__1_System_Func_System_Object___0__System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `CreateJsonResponseHandler<T>(Func<object?, T>?, IReadOnlyList<string>?)`


```csharp
public static ResponseHandler<JsonResponseHandlerResult<T>> CreateJsonResponseHandler<T>(Func<object?, T>? validate = null, IReadOnlyList<string>? experimentalBinaryFields = null)
```


Creates a handler that parses a JSON body and validates it with `validate`. Maps to `createJsonResponseHandler`.
`validate` receives the parsed body as [bool](https://learn.microsoft.com/dotnet/api/system.boolean), [double](https://learn.microsoft.com/dotnet/api/system.double), [string](https://learn.microsoft.com/dotnet/api/system.string),
[List&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1) of objects, [Dictionary&lt;TKey, TValue&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2) of objects, or `null`. With
`experimentalBinaryFields` it also holds the decoded [byte](https://learn.microsoft.com/dotnet/api/system.byte) arrays in place of their placeholders.
A `validate` of `null` returns that value as it is. When the validation fails, the error holds the placeholders, never the bytes.
See [ReadJsonAsync(HttpResponseMessage, JsonNode, CancellationToken, IReadOnlyList&lt;string&gt;)](/api/Vercel.AI.ProviderUtils/JsonStreams/#Vercel_AI_ProviderUtils_JsonStreams_ReadJsonAsync_System_Net_Http_HttpResponseMessage_System_Text_Json_Nodes_JsonNode_System_Threading_CancellationToken_System_Collections_Generic_IReadOnlyList_System_String__) for the paths.
A body that is not valid JSON, or a validation that fails, throws an [ApiException](/api/Vercel.AI.Provider/ApiException/) with the message
`Invalid JSON response`, whose cause is a [JsonParseException](/api/Vercel.AI.ProviderUtils/JsonParseException/) or a [TypeValidationException](/api/Vercel.AI.ProviderUtils/TypeValidationException/).

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `validate` | [Func&lt;object, T&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `experimentalBinaryFields` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** `ResponseHandler&lt;JsonResponseHandlerResult&lt;T&gt;&gt;`

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | A path in `experimentalBinaryFields` is not valid. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L252)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateStatusCodeErrorResponseAsync_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateStatusCodeErrorResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Threading_CancellationToken_"></a>

### CreateStatusCodeErrorResponseAsync(HttpResponseMessage, string, object?, CancellationToken)


```csharp
public static Task<ApiException> CreateStatusCodeErrorResponseAsync(HttpResponseMessage response, string url, object? requestBodyValues = null, CancellationToken cancellationToken = default)
```


Builds an [ApiException](/api/Vercel.AI.Provider/ApiException/) whose message is the status text.
Maps to `createStatusCodeErrorResponseHandler`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ApiException&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [DownloadError](/api/Vercel.AI.Util/DownloadError/) | The body is larger than [DefaultMaxBytes](/api/Vercel.AI.Util/Download/#Vercel_AI_Util_Download_DefaultMaxBytes). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L593)

<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateStatusCodeErrorResponseHandler_"></a>
<a id="Vercel_AI_ProviderUtils_ResponseHandlers_CreateStatusCodeErrorResponseHandler"></a>

### CreateStatusCodeErrorResponseHandler()


```csharp
public static ResponseHandler<Exception> CreateStatusCodeErrorResponseHandler()
```


Creates a handler of failed responses that builds the error with [CreateStatusCodeErrorResponseAsync(HttpResponseMessage, string, object, CancellationToken)](#Vercel_AI_ProviderUtils_ResponseHandlers_CreateStatusCodeErrorResponseAsync_System_Net_Http_HttpResponseMessage_System_String_System_Object_System_Threading_CancellationToken_). Maps to `createStatusCodeErrorResponseHandler`.

**Returns:** `ResponseHandler&lt;Exception&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L507)
