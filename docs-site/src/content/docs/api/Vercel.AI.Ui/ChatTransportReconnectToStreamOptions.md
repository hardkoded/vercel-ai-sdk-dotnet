---
title: "ChatTransportReconnectToStreamOptions"
description: "Options of ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatTransportReconnectToStreamOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatTransportReconnectToStreamOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatTransportReconnectToStreamOptions : ChatRequestOptions
```


Options of [ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions, CancellationToken)](/api/Vercel.AI.Ui/IChatTransport/#Vercel_AI_Ui_IChatTransport_ReconnectToStreamAsync_Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L40)

## Properties

<a id="Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_AbortSignal_"></a>
<a id="Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_AbortSignal"></a>

### AbortSignal


```csharp
public AbortSignal? AbortSignal { get; init; }
```


Signal to abort the reconnection request if needed.

**Value:** [AbortSignal](/api/Vercel.AI.Util/AbortSignal/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L46)

<a id="Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_ChatId_"></a>
<a id="Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_ChatId"></a>

### ChatId


```csharp
public string ChatId { get; init; }
```


Unique identifier for the chat session to reconnect to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/ChatTransport.cs#L43)
