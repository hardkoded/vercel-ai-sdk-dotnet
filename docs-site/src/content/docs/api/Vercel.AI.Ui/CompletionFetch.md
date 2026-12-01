---
title: "CompletionFetch"
description: "Sends the completion request. The default sends it with HttpClient."
editUrl: false
prev: false
next: false
sidebar:
  label: "CompletionFetch"
  hidden: true
---

<a id="Vercel_AI_Ui_CompletionFetch"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public delegate Task<HttpResponseMessage> CompletionFetch(string url, CompletionRequestInit init)
```


Sends the completion request. The default sends it with [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `init` | [CompletionRequestInit](/api/Vercel.AI.Ui/CompletionRequestInit/) |  |

**Returns:** [Task&lt;HttpResponseMessage&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/CallCompletionApi.cs#L35)
