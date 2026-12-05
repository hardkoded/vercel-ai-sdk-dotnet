---
title: "PrepareWebSocketChatTransportSendMessagesRequest"
description: "Customizes send request frames before they are transmitted. Maps to PrepareWebSocketChatTransportSendMessagesRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareWebSocketChatTransportSendMessagesRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public delegate Task<PreparedWebSocketChatTransportSendMessagesRequest> PrepareWebSocketChatTransportSendMessagesRequest(PrepareWebSocketChatTransportSendMessagesRequestOptions options)
```


Customizes send request frames before they are transmitted. Maps to `PrepareWebSocketChatTransportSendMessagesRequest`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [PrepareWebSocketChatTransportSendMessagesRequestOptions](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequestOptions/) |  |

**Returns:** [Task&lt;PreparedWebSocketChatTransportSendMessagesRequest&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L335)
