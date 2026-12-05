---
title: "WebSocketChatTransportFrameType"
description: "The type values of the frames of WebSocketChatTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportFrameType"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class WebSocketChatTransportFrameType
```


The `type` values of the frames of [WebSocketChatTransport](/api/Vercel.AI.Ui/WebSocketChatTransport/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L17)

## Fields

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Abort"></a>

### Abort


```csharp
public const string Abort = "abort"
```


Client to server: abort a request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L26)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Chunk"></a>

### Chunk


```csharp
public const string Chunk = "chunk"
```


Server to client: one UI message chunk.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L32)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_End"></a>

### End


```csharp
public const string End = "end"
```


Server to client: the response of a request ended.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L35)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Error"></a>

### Error


```csharp
public const string Error = "error"
```


Server to client: the request failed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L38)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_NoActive"></a>

### NoActive


```csharp
public const string NoActive = "no-active"
```


Server to client: a resume request found no active stream.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L41)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Resume"></a>

### Resume


```csharp
public const string Resume = "resume"
```


Client to server: resume the response stream of a chat.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L23)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Send"></a>

### Send


```csharp
public const string Send = "send"
```


Client to server: send messages.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L20)

<a id="Vercel_AI_Ui_WebSocketChatTransportFrameType_Start"></a>

### Start


```csharp
public const string Start = "start"
```


Server to client: the response of a request started.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L29)
