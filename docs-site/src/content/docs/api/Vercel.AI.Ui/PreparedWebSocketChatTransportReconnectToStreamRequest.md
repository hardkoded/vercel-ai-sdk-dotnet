---
title: "PreparedWebSocketChatTransportReconnectToStreamRequest"
description: "Output of PrepareWebSocketChatTransportReconnectToStreamRequest. Each property replaces the default when set."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedWebSocketChatTransportReconnectToStreamRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportReconnectToStreamRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PreparedWebSocketChatTransportReconnectToStreamRequest
```


Output of [PrepareWebSocketChatTransportReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequest/). Each property replaces the default when set.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L325)

## Properties

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportReconnectToStreamRequest_Body_"></a>
<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportReconnectToStreamRequest_Body"></a>

### Body


```csharp
public JsonObject? Body { get; init; }
```


Replaces the body of the frame.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L328)

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportReconnectToStreamRequest_Headers_"></a>
<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportReconnectToStreamRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Replaces the headers of the frame.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L331)
