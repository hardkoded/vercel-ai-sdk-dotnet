---
title: "ChatTransportRequestInit"
description: "The request a HttpChatTransport passes to its fetch function. Maps to the RequestInit it builds."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatTransportRequestInit"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatTransportRequestInit"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatTransportRequestInit
```


The request a [HttpChatTransport](/api/Vercel.AI.Ui/HttpChatTransport/) passes to its fetch function. Maps to the `RequestInit` it builds.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L28)

## Properties

<a id="Vercel_AI_Ui_ChatTransportRequestInit_Body_"></a>
<a id="Vercel_AI_Ui_ChatTransportRequestInit_Body"></a>

### Body


```csharp
public string? Body { get; init; }
```


JSON request body, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L38)

<a id="Vercel_AI_Ui_ChatTransportRequestInit_Credentials_"></a>
<a id="Vercel_AI_Ui_ChatTransportRequestInit_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


The `credentials` mode, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L41)

<a id="Vercel_AI_Ui_ChatTransportRequestInit_Headers_"></a>
<a id="Vercel_AI_Ui_ChatTransportRequestInit_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string> Headers { get; init; }
```


Request headers, lower-case names.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L34)

<a id="Vercel_AI_Ui_ChatTransportRequestInit_Method_"></a>
<a id="Vercel_AI_Ui_ChatTransportRequestInit_Method"></a>

### Method


```csharp
public string Method { get; init; }
```


HTTP method: `POST` to send messages, `GET` to reconnect.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L31)

<a id="Vercel_AI_Ui_ChatTransportRequestInit_Signal_"></a>
<a id="Vercel_AI_Ui_ChatTransportRequestInit_Signal"></a>

### Signal


```csharp
public AbortSignal? Signal { get; init; }
```


Aborts when the request is cancelled.

**Value:** [AbortSignal](/api/Vercel.AI.Util/AbortSignal/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L44)
