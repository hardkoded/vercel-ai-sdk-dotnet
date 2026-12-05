---
title: "HttpChatTransportInitOptions"
description: "Options of HttpChatTransport. Maps to HttpChatTransportInitOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "HttpChatTransportInitOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class HttpChatTransportInitOptions
```


Options of [HttpChatTransport](/api/Vercel.AI.Ui/HttpChatTransport/). Maps to `HttpChatTransportInitOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [DefaultChatTransportInitOptions](/api/Vercel.AI.Ui/DefaultChatTransportInitOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L146)

## Properties

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Api_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Api"></a>

### Api


```csharp
public string? Api { get; init; }
```


The API URL. Defaults to `/api/chat`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L149)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Body_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Body"></a>

### Body


```csharp
public Resolvable<JsonObject>? Body { get; init; }
```


Extra body object to send with the API request.

**Value:** `Resolvable&lt;JsonObject&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L158)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Credentials_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Credentials"></a>

### Credentials


```csharp
public Resolvable<string>? Credentials { get; init; }
```


The credentials mode: `omit`, `same-origin` or `include`.

**Value:** `Resolvable&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L152)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Fetch_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Fetch"></a>

### Fetch


```csharp
public ChatTransportFetch? Fetch { get; init; }
```


Custom fetch implementation, for middleware or tests.

**Value:** [ChatTransportFetch](/api/Vercel.AI.Ui/ChatTransportFetch/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L161)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Headers_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_Headers"></a>

### Headers


```csharp
public Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; init; }
```


HTTP headers to send with the API request.

**Value:** `Resolvable&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L155)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_PrepareReconnectToStreamRequest_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_PrepareReconnectToStreamRequest"></a>

### PrepareReconnectToStreamRequest


```csharp
public PrepareReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; init; }
```


Prepares the headers, credentials or URL of a reconnect request.

**Value:** [PrepareReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L167)

<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_PrepareSendMessagesRequest_"></a>
<a id="Vercel_AI_Ui_HttpChatTransportInitOptions_PrepareSendMessagesRequest"></a>

### PrepareSendMessagesRequest


```csharp
public PrepareSendMessagesRequest? PrepareSendMessagesRequest { get; init; }
```


Prepares the request body, headers, credentials or URL of a send-messages request.

**Value:** [PrepareSendMessagesRequest](/api/Vercel.AI.Ui/PrepareSendMessagesRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L164)
