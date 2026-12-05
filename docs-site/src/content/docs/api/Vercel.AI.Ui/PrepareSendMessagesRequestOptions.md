---
title: "PrepareSendMessagesRequestOptions"
description: "Input of PrepareSendMessagesRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareSendMessagesRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PrepareSendMessagesRequestOptions
```


Input of [PrepareSendMessagesRequest](/api/Vercel.AI.Ui/PrepareSendMessagesRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L54)

## Properties

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Api_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Api"></a>

### Api


```csharp
public string Api { get; init; }
```


The API URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L75)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Body_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Body"></a>

### Body


```csharp
public JsonObject? Body { get; init; }
```


The merged body properties, or null.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L66)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Credentials_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


The credentials mode, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L69)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Headers_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


The merged request headers, or null.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L72)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Id_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L57)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_MessageId_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


The ID of the message to regenerate, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L81)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Messages_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The conversation history.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L60)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_RequestMetadata_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_RequestMetadata"></a>

### RequestMetadata


```csharp
public object? RequestMetadata { get; init; }
```


The metadata given with the request.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L63)

<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Trigger_"></a>
<a id="Vercel_AI_Ui_PrepareSendMessagesRequestOptions_Trigger"></a>

### Trigger


```csharp
public string Trigger { get; init; }
```


The trigger of the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L78)
