---
title: "DirectChatTransport<TCallOptions>"
description: "A DirectChatTransport for an agent that takes call options. Maps to DirectChatTransport with a CALL_OPTIONS type."
editUrl: false
prev: false
next: false
sidebar:
  label: "DirectChatTransport<TCallOptions>"
  hidden: true
---

<a id="Vercel_AI_Ui_DirectChatTransport_1"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class DirectChatTransport<TCallOptions> : IChatTransport
```


A [DirectChatTransport](/api/Vercel.AI.Ui/DirectChatTransport/) for an agent that takes call options. Maps to `DirectChatTransport` with a `CALL_OPTIONS` type.

**Type parameters**

| Name | Description |
| --- | --- |
| `TCallOptions` | The type of the call options of the agent. Maps to `CALL_OPTIONS`. |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L103)

## Constructors

<a id="Vercel_AI_Ui_DirectChatTransport_1__ctor_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_1__ctor_Vercel_AI_Ui_DirectChatTransportOptions__0__"></a>

### `DirectChatTransport(DirectChatTransportOptions<TCallOptions>)`


```csharp
public DirectChatTransport(DirectChatTransportOptions<TCallOptions> options)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | `DirectChatTransportOptions&lt;TCallOptions&gt;` |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L110)

## Properties

<a id="Vercel_AI_Ui_DirectChatTransport_1_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_1_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public bool ResumeStreamIsReplay { get; }
```


Whether reconnecting returns the complete response from its beginning.
Complete replays must reset the streaming message state before processing the first start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L124)

## Methods

<a id="Vercel_AI_Ui_DirectChatTransport_1_Close_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_1_Close"></a>

### Close()


```csharp
public void Close()
```


Releases persistent resources owned by the transport. Maps to `close`.
The caller that creates a transport owns its lifecycle.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L127)

<a id="Vercel_AI_Ui_DirectChatTransport_1_ReconnectToStreamAsync_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_1_ReconnectToStreamAsync_Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_System_Threading_CancellationToken_"></a>

### ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions, CancellationToken)


```csharp
public Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions options, CancellationToken cancellationToken = default)
```


Direct transport does not support reconnection since there is no persistent server-side stream to reconnect to.
Always returns null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ChatTransportReconnectToStreamOptions](/api/Vercel.AI.Ui/ChatTransportReconnectToStreamOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IAsyncEnumerable&lt;JsonObject&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L147)

<a id="Vercel_AI_Ui_DirectChatTransport_1_SendMessagesAsync_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_1_SendMessagesAsync_Vercel_AI_Ui_ChatTransportSendMessagesOptions_System_Threading_CancellationToken_"></a>

### SendMessagesAsync(ChatTransportSendMessagesOptions, CancellationToken)


```csharp
public Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(ChatTransportSendMessagesOptions options, CancellationToken cancellationToken = default)
```


Sends messages to the chat API endpoint and returns the streaming response.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ChatTransportSendMessagesOptions](/api/Vercel.AI.Ui/ChatTransportSendMessagesOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IAsyncEnumerable&lt;JsonObject&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L130)
