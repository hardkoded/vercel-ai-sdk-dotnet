---
title: "WebSocketChatTransportAbortRequest"
description: "An abort frame. Maps to WebSocketChatTransportAbortRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportAbortRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportAbortRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class WebSocketChatTransportAbortRequest : WebSocketChatTransportRequest
```


An `abort` frame. Maps to `WebSocketChatTransportAbortRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L181)

## Constructors

<a id="Vercel_AI_Ui_WebSocketChatTransportAbortRequest__ctor_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportAbortRequest__ctor_System_String_"></a>

### WebSocketChatTransportAbortRequest(string)


```csharp
public WebSocketChatTransportAbortRequest(string requestId)
```


Creates a frame.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `requestId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L184)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransportAbortRequest_ToJson_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportAbortRequest_ToJson"></a>

### ToJson()


```csharp
public override JsonObject ToJson()
```


The JSON of the frame, as the transport sends it.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L188)
