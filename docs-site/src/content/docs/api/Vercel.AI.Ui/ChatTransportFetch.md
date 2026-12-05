---
title: "ChatTransportFetch"
description: "Sends a chat request. Maps to FetchFunction. The default sends it with HttpClient."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatTransportFetch"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatTransportFetch"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public delegate Task<HttpResponseMessage> ChatTransportFetch(string url, ChatTransportRequestInit init)
```


Sends a chat request. Maps to `FetchFunction`. The default sends it with [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `init` | [ChatTransportRequestInit](/api/Vercel.AI.Ui/ChatTransportRequestInit/) |  |

**Returns:** [Task&lt;HttpResponseMessage&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L48)
