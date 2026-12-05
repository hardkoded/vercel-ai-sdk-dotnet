---
title: "IQueuedMessagesChatState"
description: "A IChatState that keeps the queued messages itself. Maps to the optional experimentalqueuedMessages member of ChatState. A state that does not implement it k..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IQueuedMessagesChatState"
  hidden: true
---

<a id="Vercel_AI_Ui_IQueuedMessagesChatState"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public interface IQueuedMessagesChatState : IChatState
```


A [IChatState](/api/Vercel.AI.Ui/IChatState/) that keeps the queued messages itself. Maps to the optional
`experimental_queuedMessages` member of `ChatState`. A state that does not implement it
keeps the queue in the chat, without change notifications.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L76)
