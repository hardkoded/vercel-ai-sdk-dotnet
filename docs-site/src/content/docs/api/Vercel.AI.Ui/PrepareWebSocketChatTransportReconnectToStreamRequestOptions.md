---
title: "PrepareWebSocketChatTransportReconnectToStreamRequestOptions"
description: "Input of PrepareWebSocketChatTransportReconnectToStreamRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareWebSocketChatTransportReconnectToStreamRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PrepareWebSocketChatTransportReconnectToStreamRequestOptions
```


Input of [PrepareWebSocketChatTransportReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareWebSocketChatTransportReconnectToStreamRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L308)

## Properties

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Body_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Body"></a>

### Body


```csharp
public JsonObject Body { get; init; }
```


The merged body properties.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L317)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Headers_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


The merged request headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L320)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Id_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L311)

<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_RequestMetadata_"></a>
<a id="Vercel_AI_Ui_PrepareWebSocketChatTransportReconnectToStreamRequestOptions_RequestMetadata"></a>

### RequestMetadata


```csharp
public object? RequestMetadata { get; init; }
```


The metadata given with the request.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L314)
