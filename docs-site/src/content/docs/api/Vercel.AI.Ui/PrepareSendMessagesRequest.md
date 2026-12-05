---
title: "PrepareSendMessagesRequest"
description: "Prepares the send-messages request. Maps to PrepareSendMessagesRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareSendMessagesRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareSendMessagesRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public delegate Task<PreparedSendMessagesRequest> PrepareSendMessagesRequest(PrepareSendMessagesRequestOptions options)
```


Prepares the send-messages request. Maps to `PrepareSendMessagesRequest`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [PrepareSendMessagesRequestOptions](/api/Vercel.AI.Ui/PrepareSendMessagesRequestOptions/) |  |

**Returns:** [Task&lt;PreparedSendMessagesRequest&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L136)
