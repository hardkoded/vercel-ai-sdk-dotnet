---
title: "ResponseHandler<TResult>"
description: "Handles a response. Maps to upstream's ResponseHandler. <code class=\"typeparamref\">TResult</code> is the handled result, such as a ResponseHandlerResult%601..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponseHandler<TResult>"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ResponseHandler_1"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public delegate Task<TResult> ResponseHandler<TResult>(HttpResponseMessage response, string url, object? requestBodyValues, CancellationToken cancellationToken)
```


Handles a response. Maps to upstream's `ResponseHandler`. &lt;code class="typeparamref"&gt;TResult&lt;/code&gt; is the handled result, such as a
`ResponseHandlerResult%601` or a `JsonResponseHandlerResult%601`. A handler of failed responses returns the error to throw.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestBodyValues` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ResponseHandlers.cs#L59)
