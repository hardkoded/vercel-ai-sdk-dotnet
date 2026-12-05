---
title: "PrepareWebSocketChatTransportSendMessagesRequestOptions"
description: "Input of PrepareWebSocketChatTransportSendMessagesRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareWebSocketChatTransportSendMessagesRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PrepareWebSocketChatTransportSendMessagesRequestOptions
```


Input of [PrepareWebSocketChatTransportSendMessagesRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportSendMessagesRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L269)

## Properties

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Body_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Body"></a>

### Body


```csharp
public JsonObject Body { get; init; }
```


The merged body properties.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L281)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Headers_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


The merged request headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L284)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Id_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L272)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_MessageId_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


The ID of the message to regenerate, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L291)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Messages_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The conversation history.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L275)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_RequestMetadata_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_RequestMetadata"></a>

### RequestMetadata


```csharp
public object? RequestMetadata { get; init; }
```


The metadata given with the request.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L278)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Trigger_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportSendMessagesRequestOptions_Trigger"></a>

### Trigger


```csharp
public string Trigger { get; init; }
```


The trigger of the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L288)
