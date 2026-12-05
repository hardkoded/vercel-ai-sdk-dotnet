---
title: "WebSocketChatTransportSendRequest"
description: "A send frame. Maps to WebSocketChatTransportSendRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportSendRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class WebSocketChatTransportSendRequest : WebSocketChatTransportRequest
```


A `send` frame. Maps to `WebSocketChatTransportSendRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L64)

## Constructors

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest__ctor_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest__ctor_System_String_System_String_System_String_"></a>

### WebSocketChatTransportSendRequest(string, string, string)


```csharp
public WebSocketChatTransportSendRequest(string requestId, string id, string trigger)
```


Creates a frame.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `requestId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `trigger` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L67)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Body_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Body"></a>

### Body


```csharp
public JsonObject Body { get; init; }
```


The extra body properties.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L91)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Headers_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


The request headers, lower-case names.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L87)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Id_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Id"></a>

### Id


```csharp
public string Id { get; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L75)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_MessageId_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


The ID of the message to regenerate, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L81)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Messages_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The conversation history.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L84)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Metadata_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Metadata"></a>

### Metadata


```csharp
public JsonNode? Metadata { get; init; }
```


The metadata given with the request, or null.

**Value:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L94)

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Trigger_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_Trigger"></a>

### Trigger


```csharp
public string Trigger { get; }
```


The trigger: [SubmitMessage](/api/Vercel.AI.Ui/ChatTrigger/#Vercel_AI_Ui_ChatTrigger_SubmitMessage) or [RegenerateMessage](/api/Vercel.AI.Ui/ChatTrigger/#Vercel_AI_Ui_ChatTrigger_RegenerateMessage).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L78)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_ToJson_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportSendRequest_ToJson"></a>

### ToJson()


```csharp
public override JsonObject ToJson()
```


The JSON of the frame, as the transport sends it.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L97)
