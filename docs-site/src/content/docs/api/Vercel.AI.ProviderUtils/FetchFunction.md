---
title: "FetchFunction"
description: "Sends a request. Maps to FetchFunction. The default sends it with HttpClient."
editUrl: false
prev: false
next: false
sidebar:
  label: "FetchFunction"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_FetchFunction"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public delegate Task<HttpResponseMessage> FetchFunction(string url, FetchRequestInit init)
```


Sends a request. Maps to `FetchFunction`. The default sends it with [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `init` | [FetchRequestInit](/api/Vercel.AI.ProviderUtils/FetchRequestInit/) |  |

**Returns:** [Task&lt;HttpResponseMessage&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/FetchFunction.cs#L30)
