---
title: "CreateUIApiCallError"
description: "Builds the error for a failed UI request. Maps to createUIApiCallError."
editUrl: false
prev: false
next: false
sidebar:
  label: "CreateUIApiCallError"
  hidden: true
---

<a id="Vercel_AI_Ui_CreateUIApiCallError"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class CreateUIApiCallError
```


Builds the error for a failed UI request. Maps to `createUIApiCallError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CreateUIApiCallError.cs#L11)

## Methods

<a id="Vercel_AI_Ui_CreateUIApiCallError_CreateAsync_"></a>
<a id="Vercel_AI_Ui_CreateUIApiCallError_CreateAsync_System_Net_Http_HttpResponseMessage_System_String_System_String_System_Threading_CancellationToken_"></a>

### CreateAsync(HttpResponseMessage, string, string, CancellationToken)


```csharp
public static Task<ApiCallError> CreateAsync(HttpResponseMessage response, string url, string fallbackMessage, CancellationToken cancellationToken = default)
```


Reads the body of &lt;code class="paramref"&gt;response&lt;/code&gt; and wraps it in an [ApiCallError](/api/Vercel.AI.Util/ApiCallError/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `fallbackMessage` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ApiCallError&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CreateUIApiCallError.cs#L14)
