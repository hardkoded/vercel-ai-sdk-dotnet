---
title: "SafeValidateWebSocketChatTransportRequestResult"
description: "The result of SafeValidateWebSocketChatTransportRequestAsync(JsonElement). Maps to SafeValidateWebSocketChatTransportRequestResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "SafeValidateWebSocketChatTransportRequestResult"
  hidden: true
---

<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class SafeValidateWebSocketChatTransportRequestResult
```


The result of [SafeValidateWebSocketChatTransportRequestAsync(JsonElement)](/api/Vercel.AI/Ai/#Vercel_AI_Ai_SafeValidateWebSocketChatTransportRequestAsync_System_Text_Json_JsonElement_). Maps to `SafeValidateWebSocketChatTransportRequestResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L240)

## Properties

<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Data_"></a>
<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Data"></a>

### Data


```csharp
public WebSocketChatTransportRequest? Data { get; }
```


The validated frame. Null on failure.

**Value:** [WebSocketChatTransportRequest](/api/Vercel.AI.Ui/WebSocketChatTransportRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L255)

<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Error_"></a>
<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Error"></a>

### Error


```csharp
public Exception? Error { get; }
```


The validation error. Null on success.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L258)

<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Success_"></a>
<a id="Vercel_AI_Ui_SafeValidateWebSocketChatTransportRequestResult_Success"></a>

### Success


```csharp
public bool Success { get; }
```


True when the frame is valid.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/WebSocketChatTransport.cs#L252)
