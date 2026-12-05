---
title: "PreparedSendMessagesRequest"
description: "Output of PrepareSendMessagesRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedSendMessagesRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PreparedSendMessagesRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PreparedSendMessagesRequest
```


Output of [PrepareSendMessagesRequest](/api/Vercel.AI.Ui/PrepareSendMessagesRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L85)

## Properties

<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Api_"></a>
<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Api"></a>

### Api


```csharp
public string? Api { get; init; }
```


Replaces the API URL when set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L97)

<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Body_"></a>
<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Body"></a>

### Body


```csharp
public JsonNode Body { get; init; }
```


The request body.

**Value:** [JsonNode](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L88)

<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Credentials_"></a>
<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


Replaces the credentials mode when set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L94)

<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Headers_"></a>
<a id="Vercel_AI_Ui_PreparedSendMessagesRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Replaces the request headers when set.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L91)
