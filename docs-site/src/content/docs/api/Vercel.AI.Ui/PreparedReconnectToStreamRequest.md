---
title: "PreparedReconnectToStreamRequest"
description: "Output of PrepareReconnectToStreamRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedReconnectToStreamRequest"
  hidden: true
---

<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PreparedReconnectToStreamRequest
```


Output of [PrepareReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L123)

## Properties

<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Api_"></a>
<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Api"></a>

### Api


```csharp
public string? Api { get; init; }
```


Replaces the reconnect URL when set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L132)

<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Credentials_"></a>
<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


Replaces the credentials mode when set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L129)

<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Headers_"></a>
<a id="Vercel_AI_Ui_PreparedReconnectToStreamRequest_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Replaces the request headers when set.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L126)
