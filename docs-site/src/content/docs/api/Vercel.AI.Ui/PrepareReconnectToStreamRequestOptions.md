---
title: "PrepareReconnectToStreamRequestOptions"
description: "Input of PrepareReconnectToStreamRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareReconnectToStreamRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class PrepareReconnectToStreamRequestOptions
```


Input of [PrepareReconnectToStreamRequest](/api/Vercel.AI.Ui/PrepareReconnectToStreamRequest/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L101)

## Properties

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Api_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Api"></a>

### Api


```csharp
public string Api { get; init; }
```


The API URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L119)

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Body_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Body"></a>

### Body


```csharp
public JsonObject? Body { get; init; }
```


The merged body properties, or null.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L110)

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Credentials_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Credentials"></a>

### Credentials


```csharp
public string? Credentials { get; init; }
```


The credentials mode, or null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L113)

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Headers_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


The merged request headers, or null.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L116)

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Id_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


The chat ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L104)

<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_RequestMetadata_"></a>
<a id="Vercel_AI_Ui_PrepareReconnectToStreamRequestOptions_RequestMetadata"></a>

### RequestMetadata


```csharp
public object? RequestMetadata { get; init; }
```


The metadata given with the request.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L107)
