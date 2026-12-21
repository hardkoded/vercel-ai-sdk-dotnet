---
title: "WebSocketChatTransportInitOptions"
description: "Options for WebSocketChatTransport. Maps to WebSocketChatTransportInitOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportInitOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class WebSocketChatTransportInitOptions
```


Options for [WebSocketChatTransport](/api/Vercel.AI.Ui/WebSocketChatTransport/). Maps to `WebSocketChatTransportInitOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L345)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Body_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Body"></a>

### Body


```csharp
public Resolvable<JsonObject>? Body { get; init; }
```


Extra application data included in each send and resume request.

**Value:** `Resolvable&lt;JsonObject&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L365)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Headers_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Headers"></a>

### Headers


```csharp
public Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; init; }
```


Headers included in each application-level request frame.
Browser WebSocket APIs cannot set handshake headers. Use cookies, query parameters, or subprotocols for handshake authentication.

**Value:** `Resolvable&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L362)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Params_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Params"></a>

### Params


```csharp
public Resolvable<IReadOnlyDictionary<string, string>>? Params { get; init; }
```


Query parameters appended when a new connection is opened.

**Value:** `Resolvable&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L356)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_PrepareReconnectToStreamRequest_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_PrepareReconnectToStreamRequest"></a>

### PrepareReconnectToStreamRequest


```csharp
public PrepareWebSocketChatTransportReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; init; }
```


Customizes resume request frames before they are transmitted.

**Value:** [PrepareWebSocketChatTransportReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L374)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_PrepareSendMessagesRequest_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_PrepareSendMessagesRequest"></a>

### PrepareSendMessagesRequest


```csharp
public PrepareWebSocketChatTransportSendMessagesRequest? PrepareSendMessagesRequest { get; init; }
```


Customizes send request frames before they are transmitted.

**Value:** [PrepareWebSocketChatTransportSendMessagesRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L371)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Protocols_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Protocols"></a>

### Protocols


```csharp
public IReadOnlyList<string>? Protocols { get; init; }
```


Optional WebSocket subprotocols used during the connection handshake.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L353)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Url_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_Url"></a>

### Url


```csharp
public string Url { get; init; }
```


WebSocket endpoint URL. HTTP(S) URLs are converted to WS(S). Unlike in a browser, it must be absolute.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L350)

<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_WebSocket_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportInitOptions_WebSocket"></a>

### WebSocket


```csharp
public WebSocketFactory? WebSocket { get; init; }
```


Custom WebSocket implementation. Maps to `webSocket`.

**Value:** [WebSocketFactory](/api/Vercel.AI.ProviderUtils/WebSocketFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L368)
