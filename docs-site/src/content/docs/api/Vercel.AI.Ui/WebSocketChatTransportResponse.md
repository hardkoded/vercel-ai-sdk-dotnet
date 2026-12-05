---
title: "WebSocketChatTransportResponse"
description: "A server-to-client frame used by WebSocketChatTransport. Maps to WebSocketChatTransportResponse."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportResponse"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class WebSocketChatTransportResponse
```


A server-to-client frame used by [WebSocketChatTransport](/api/Vercel.AI.Ui/WebSocketChatTransport/). Maps to `WebSocketChatTransportResponse`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L192)

## Constructors

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse__ctor_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse__ctor_System_String_System_String_"></a>

### WebSocketChatTransportResponse(string, string)


```csharp
public WebSocketChatTransportResponse(string type, string requestId)
```


Creates a frame of the given [WebSocketChatTransportFrameType](/api/Vercel.AI.Ui/WebSocketChatTransportFrameType/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `requestId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L195)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Chunk_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Chunk"></a>

### Chunk


```csharp
public JsonObject? Chunk { get; init; }
```


The UI message chunk of a `chunk` frame.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L211)

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_ErrorText_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_ErrorText"></a>

### ErrorText


```csharp
public string? ErrorText { get; init; }
```


The text of an `error` frame.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L214)

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_RequestId_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_RequestId"></a>

### RequestId


```csharp
public string RequestId { get; }
```


The ID of the request the frame answers.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L205)

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Sequence_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Sequence"></a>

### Sequence


```csharp
public long? Sequence { get; init; }
```


The sequence number of a `chunk` frame, starting at 0.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L208)

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Type_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_Type"></a>

### Type


```csharp
public string Type { get; }
```


The frame type: start, chunk, end, error or no-active.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L202)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_ToJson_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResponse_ToJson"></a>

### ToJson()


```csharp
public JsonObject ToJson()
```


The JSON of the frame.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L217)
