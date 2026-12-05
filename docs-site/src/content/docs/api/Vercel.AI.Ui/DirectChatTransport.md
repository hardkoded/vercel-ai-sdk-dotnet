---
title: "DirectChatTransport"
description: "A transport that directly communicates with an IAgent in-process, without going through HTTP. Useful for server-side rendering, testing without network and s..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DirectChatTransport"
  hidden: true
---

<a id="Vercel_AI_Ui_DirectChatTransport"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class DirectChatTransport : IChatTransport
```


A transport that directly communicates with an [IAgent](/api/Vercel.AI/IAgent/) in-process, without going through HTTP.
Useful for server-side rendering, testing without network and single-process applications. Maps to `DirectChatTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L51)

## Constructors

<a id="Vercel_AI_Ui_DirectChatTransport__ctor_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport__ctor_Vercel_AI_Ui_DirectChatTransportOptions_"></a>

### DirectChatTransport(DirectChatTransportOptions)


```csharp
public DirectChatTransport(DirectChatTransportOptions options)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [DirectChatTransportOptions](/api/Vercel.AI.Ui/DirectChatTransportOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L57)

## Properties

<a id="Vercel_AI_Ui_DirectChatTransport_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public bool ResumeStreamIsReplay { get; }
```


Whether reconnecting returns the complete response from its beginning.
Complete replays must reset the streaming message state before processing the first start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L70)

## Methods

<a id="Vercel_AI_Ui_DirectChatTransport_Close_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_Close"></a>

### Close()


```csharp
public void Close()
```


Releases persistent resources owned by the transport. Maps to `close`.
The caller that creates a transport owns its lifecycle.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L73)

<a id="Vercel_AI_Ui_DirectChatTransport_ReconnectToStreamAsync_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_ReconnectToStreamAsync_Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L92)

<a id="Vercel_AI_Ui_DirectChatTransport_SendMessagesAsync_"></a>
<a id="Vercel_AI_Ui_DirectChatTransport_SendMessagesAsync_Vercel_AI_Ui_ChatTransportSendMessagesOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L76)
