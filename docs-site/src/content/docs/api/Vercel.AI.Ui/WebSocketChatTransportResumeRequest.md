---
title: "WebSocketChatTransportResumeRequest"
description: "A resume frame. Maps to WebSocketChatTransportResumeRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebSocketChatTransportResumeRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class WebSocketChatTransportResumeRequest : WebSocketChatTransportRequest
```


A `resume` frame. Maps to `WebSocketChatTransportResumeRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L130)

## Constructors

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest__ctor_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest__ctor_System_String_System_String_"></a>

### WebSocketChatTransportResumeRequest(string, string)


```csharp
public WebSocketChatTransportResumeRequest(string requestId, string id)
```


Creates a frame.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `requestId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L133)

## Properties

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Body_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Body"></a>

### Body


```csharp
public JsonObject Body { get; init; }
```


The extra body properties.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L150)

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Headers_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


The request headers, lower-case names.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L146)

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Id_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Id"></a>

### Id


```csharp
public string Id { get; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L140)

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_LastSequence_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_LastSequence"></a>

### LastSequence


```csharp
public long? LastSequence { get; init; }
```


Omitted by this transport to request a complete UI message replay.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L143)

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Metadata_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_Metadata"></a>

### Metadata


```csharp
public JsonNode? Metadata { get; init; }
```


The metadata given with the request, or null.

**Value:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L153)

## Methods

<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_ToJson_"></a>
<a id="Vercel_AI_Ui_WebSocketChatTransportResumeRequest_ToJson"></a>

### ToJson()


```csharp
public override JsonObject ToJson()
```


The JSON of the frame, as the transport sends it.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L156)
