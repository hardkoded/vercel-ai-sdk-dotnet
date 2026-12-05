---
title: "HttpChatTransport"
description: "Base of the transports that send chat messages over HTTP. Maps to HttpChatTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "HttpChatTransport"
  hidden: true
---

<a id="Vercel_AI_Ui_HttpChatTransport"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public abstract class HttpChatTransport : IChatTransport
```


Base of the transports that send chat messages over HTTP. Maps to `HttpChatTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IChatTransport](/api/Vercel.AI.Ui/IChatTransport/)

**Derived:** [DefaultChatTransport](/api/Vercel.AI.Ui/DefaultChatTransport/), [TextStreamChatTransport](/api/Vercel.AI.Ui/TextStreamChatTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L171)

## Constructors

<a id="Vercel_AI_Ui_HttpChatTransport__ctor_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport__ctor_Vercel_AI_Ui_HttpChatTransportInitOptions_"></a>

### HttpChatTransport(HttpChatTransportInitOptions?)


```csharp
protected HttpChatTransport(HttpChatTransportInitOptions? options = null)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [HttpChatTransportInitOptions](/api/Vercel.AI.Ui/HttpChatTransportInitOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L176)

## Properties

<a id="Vercel_AI_Ui_HttpChatTransport_Api_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Api"></a>

### Api


```csharp
protected string Api { get; }
```


The API URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L192)

<a id="Vercel_AI_Ui_HttpChatTransport_Body_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Body"></a>

### Body


```csharp
protected Resolvable<JsonObject>? Body { get; }
```


The extra body.

**Value:** `Resolvable&lt;JsonObject&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L201)

<a id="Vercel_AI_Ui_HttpChatTransport_Credentials_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Credentials"></a>

### Credentials


```csharp
protected Resolvable<string>? Credentials { get; }
```


The credentials mode.

**Value:** `Resolvable&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L195)

<a id="Vercel_AI_Ui_HttpChatTransport_Fetch_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Fetch"></a>

### Fetch


```csharp
protected ChatTransportFetch? Fetch { get; }
```


The custom fetch.

**Value:** [ChatTransportFetch](/api/Vercel.AI.Ui/ChatTransportFetch/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L204)

<a id="Vercel_AI_Ui_HttpChatTransport_Headers_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Headers"></a>

### Headers


```csharp
protected Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; }
```


The HTTP headers.

**Value:** `Resolvable&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L198)

<a id="Vercel_AI_Ui_HttpChatTransport_PrepareReconnectToStreamRequest_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_PrepareReconnectToStreamRequest"></a>

### PrepareReconnectToStreamRequest


```csharp
protected PrepareReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; }
```


Prepares reconnect requests.

**Value:** [PrepareReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L210)

<a id="Vercel_AI_Ui_HttpChatTransport_PrepareSendMessagesRequest_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_PrepareSendMessagesRequest"></a>

### PrepareSendMessagesRequest


```csharp
protected PrepareSendMessagesRequest? PrepareSendMessagesRequest { get; }
```


Prepares send-messages requests.

**Value:** [PrepareSendMessagesRequest](/api/Vercel.AI.Ui/PrepareSendMessagesRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L207)

<a id="Vercel_AI_Ui_HttpChatTransport_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public virtual bool ResumeStreamIsReplay { get; }
```


Whether reconnecting returns the complete response from its beginning.
Complete replays must reset the streaming message state before processing the first start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L189)

## Methods

<a id="Vercel_AI_Ui_HttpChatTransport_Close_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_Close"></a>

### Close()


```csharp
public virtual void Close()
```


Releases persistent resources owned by the transport. Maps to `close`.
The caller that creates a transport owns its lifecycle.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L213)

<a id="Vercel_AI_Ui_HttpChatTransport_ProcessResponseStream_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_ProcessResponseStream_System_IO_Stream_"></a>

### ProcessResponseStream(Stream)


```csharp
protected abstract IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream)
```


Turns the body of a successful response into UI message chunks.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream) |  |

**Returns:** [IAsyncEnumerable&lt;JsonObject&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L414)

<a id="Vercel_AI_Ui_HttpChatTransport_ReconnectToStreamAsync_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_ReconnectToStreamAsync_Vercel_AI_Ui_ChatTransportReconnectToStreamOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L325)

<a id="Vercel_AI_Ui_HttpChatTransport_SendMessagesAsync_"></a>
<a id="Vercel_AI_Ui_HttpChatTransport_SendMessagesAsync_Vercel_AI_Ui_ChatTransportSendMessagesOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L216)
