---
title: "PrepareWebSocketChatTransportReconnectToStreamRequest"
description: "Customizes resume request frames before they are transmitted. Maps to PrepareWebSocketChatTransportReconnectToStreamRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareWebSocketChatTransportReconnectToStreamRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public delegate Task<PreparedWebSocketChatTransportReconnectToStreamRequest> PrepareWebSocketChatTransportReconnectToStreamRequest(PrepareWebSocketChatTransportReconnectToStreamRequestOptions options)
```


Customizes resume request frames before they are transmitted. Maps to `PrepareWebSocketChatTransportReconnectToStreamRequest`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [PrepareWebSocketChatTransportReconnectToStreamRequestOptions](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequestOptions/) |  |

**Returns:** [Task&lt;PreparedWebSocketChatTransportReconnectToStreamRequest&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L340)
