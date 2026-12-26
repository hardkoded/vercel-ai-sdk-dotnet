---
title: "ChatTransportSendMessagesOptions"
description: "Options of SendMessagesAsync(ChatTransportSendMessagesOptions, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatTransportSendMessagesOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatTransportSendMessagesOptions : ChatRequestOptions
```


Options of [SendMessagesAsync(ChatTransportSendMessagesOptions, CancellationToken)](/api/Vercel.AI.Ui/IChatTransport/#Vercel_AI_Ui_IChatTransport_SendMessagesAsync_Vercel_AI_Ui_ChatTransportSendMessagesOptions_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L21)

## Properties

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_AbortSignal_"></a>
<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_AbortSignal"></a>

### AbortSignal


```csharp
public AbortSignal? AbortSignal { get; init; }
```


Signal to abort the request if needed.

**Value:** [AbortSignal](/api/Vercel.AI.Util/AbortSignal/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L36)

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_ChatId_"></a>
<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_ChatId"></a>

### ChatId


```csharp
public string ChatId { get; init; }
```


Unique identifier for the chat session.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L27)

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_MessageId_"></a>
<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


ID of the message to regenerate, or null for new messages.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L30)

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_Messages_"></a>
<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The conversation history.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L33)

<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_Trigger_"></a>
<a id="Vercel_AI_Ui_ChatTransportSendMessagesOptions_Trigger"></a>

### Trigger


```csharp
public string Trigger { get; init; }
```


The type of message submission: [SubmitMessage](/api/Vercel.AI.Ui/ChatTrigger/#Vercel_AI_Ui_ChatTrigger_SubmitMessage) or [RegenerateMessage](/api/Vercel.AI.Ui/ChatTrigger/#Vercel_AI_Ui_ChatTrigger_RegenerateMessage).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L24)
