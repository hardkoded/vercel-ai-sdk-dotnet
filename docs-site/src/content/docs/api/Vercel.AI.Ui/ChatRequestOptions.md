---
title: "ChatRequestOptions"
description: "Per-request options of a chat. Maps to ChatRequestOptions of chat.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatRequestOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class ChatRequestOptions
```


Per-request options of a chat. Maps to `ChatRequestOptions` of `chat.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [ChatRegenerateOptions](/api/Vercel.AI.Ui/ChatRegenerateOptions/), [ChatTransportReconnectToStreamOptions](/api/Vercel.AI.Ui/ChatTransportReconnectToStreamOptions/), [ChatTransportSendMessagesOptions](/api/Vercel.AI.Ui/ChatTransportSendMessagesOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L15)

## Properties

<a id="Vercel_AI_Ui_ChatRequestOptions_Body_"></a>
<a id="Vercel_AI_Ui_ChatRequestOptions_Body"></a>

### Body


```csharp
public JsonObject? Body { get; init; }
```


Additional body JSON properties to send to the API endpoint.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L21)

<a id="Vercel_AI_Ui_ChatRequestOptions_Headers_"></a>
<a id="Vercel_AI_Ui_ChatRequestOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Additional headers to pass to the API endpoint.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L18)

<a id="Vercel_AI_Ui_ChatRequestOptions_Metadata_"></a>
<a id="Vercel_AI_Ui_ChatRequestOptions_Metadata"></a>

### Metadata


```csharp
public object? Metadata { get; init; }
```


Custom metadata to attach to the request.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L24)
