---
title: "WebSocketChatTransport"
description: "A IChatTransport that multiplexes correlated UI message streams over one persistent WebSocket connection. The server must implement the protocol represented..."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransport"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransport"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class WebSocketChatTransport : IChatTransport
```


A [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/) that multiplexes correlated UI message streams over one persistent WebSocket connection.
The server must implement the protocol represented by [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/) and
[WebSocketChatTransportResponse](/api/Vercel.AI.Ui/WebSocketChatTransportResponse/). Maps to `WebSocketChatTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L569)

## Constructors

<a id="Vercel_AI_Ui_WebSocketChatTransport__ctor_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransport__ctor_Vercel_AI_Ui_WebSocketChatTransportInitOptions_"></a>

### WebSocketChatTransport(WebSocketChatTransportInitOptions)


```csharp
public WebSocketChatTransport(WebSocketChatTransportInitOptions options)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [WebSocketChatTransportInitOptions](/api/Vercel.AI.Ui/WebSocketChatTransportInitOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L594)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransport_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransport_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public bool ResumeStreamIsReplay { get; }
```


Whether reconnecting returns the complete response from its beginning.
Complete replays must reset the streaming message state before processing the first start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L635)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransport_Close_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransport_Close"></a>

### Close()


```csharp
public void Close()
```


Closes the current connection and errors any active response streams.
A later request opens a new connection.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L903)

<a id="Vercel_AI_Ui_WebSocketChatTransport_ReconnectToStreamAsync_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransport_ReconnectToStreamAsync_Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_System_Threading_CancellationToken_"></a>

### ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions, CancellationToken)


```csharp
public Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(ChatTransportReconnectToStreamOptions options, CancellationToken cancellationToken = default)
```


Reconnects to an existing streaming response for the chat session.
Returns null if no active stream exists for the chat session.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ChatTransportReconnectToStreamOptions](/api/Vercel.AI.Ui/ChatTransportReconnectToStreamOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IAsyncEnumerable&lt;JsonObject&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L739)

<a id="Vercel_AI_Ui_WebSocketChatTransport_SendMessagesAsync_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransport_SendMessagesAsync_Vercel_AI_Ui_ChatTransportSendMessagesOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L638)
