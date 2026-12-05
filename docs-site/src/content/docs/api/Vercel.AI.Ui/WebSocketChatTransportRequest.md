---
title: "WebSocketChatTransportRequest"
description: "A client-to-server frame used by WebSocketChatTransport. Maps to WebSocketChatTransportRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public abstract class WebSocketChatTransportRequest
```


A client-to-server frame used by [WebSocketChatTransport](/api/Vercel.AI.Ui/WebSocketChatTransport/). Maps to `WebSocketChatTransportRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [WebSocketChatTransportAbortRequest](/api/Vercel.AI.Ui/WebSocketChatTransportAbortRequest/), [WebSocketChatTransportResumeRequest](/api/Vercel.AI.Ui/WebSocketChatTransportResumeRequest/), [WebSocketChatTransportSendRequest](/api/Vercel.AI.Ui/WebSocketChatTransportSendRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L45)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_RequestId_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_RequestId"></a>

### RequestId


```csharp
public string RequestId { get; }
```


The ID that correlates the frames of one request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L57)

<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_Type_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_Type"></a>

### Type


```csharp
public string Type { get; }
```


The frame type: [Send](/api/Vercel.AI.Ui/WebSocketChatTransportFrameType/#Vercel_AI_Ui_WebSocketChatTransportFrameType_Send), [Resume](/api/Vercel.AI.Ui/WebSocketChatTransportFrameType/#Vercel_AI_Ui_WebSocketChatTransportFrameType_Resume) or [Abort](/api/Vercel.AI.Ui/WebSocketChatTransportFrameType/#Vercel_AI_Ui_WebSocketChatTransportFrameType_Abort).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L54)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_ToJson_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportRequest_ToJson"></a>

### ToJson()


```csharp
public abstract JsonObject ToJson()
```


The JSON of the frame, as the transport sends it.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L60)
