---
title: "PreparedWebSocketChatTransportSendMessagesRequest"
description: "Output of PrepareWebSocketChatTransportSendMessagesRequest. Each property replaces the default when set."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedWebSocketChatTransportSendMessagesRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PreparedWebSocketChatTransportSendMessagesRequest
```


Output of [PrepareWebSocketChatTransportSendMessagesRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequest/). Each property replaces the default when set.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L295)

## Properties

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Body_"></a>
<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Body"></a>

### Body


```csharp
public JsonObject? Body { get; init; }
```


Replaces the body of the frame.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L301)

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Headers_"></a>
<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Replaces the headers of the frame.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L304)

<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Messages_"></a>
<a id="Vercel_AI_Ui_PreparedWebSocketChatTransportSendMessagesRequest_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage>? Messages { get; init; }
```


Replaces the messages of the frame.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L298)
