---
title: "RequestCredentials"
description: "The credentials modes of a chat request. Maps to RequestCredentials."
editUrl: false
prev: false
next: false
sidebar:
  label: "RequestCredentials"
  hidden: true
---

<a id="Vercel_AI_Ui_RequestCredentials"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class RequestCredentials
```


The `credentials` modes of a chat request. Maps to `RequestCredentials`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L15)

## Fields

<a id="Vercel_AI_Ui_RequestCredentials_Include"></a>

### Include


```csharp
public const string Include = "include"
```


Always send credentials.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L24)

<a id="Vercel_AI_Ui_RequestCredentials_Omit"></a>

### Omit


```csharp
public const string Omit = "omit"
```


Never send credentials.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L18)

<a id="Vercel_AI_Ui_RequestCredentials_SameOrigin"></a>

### SameOrigin


```csharp
public const string SameOrigin = "same-origin"
```


Send credentials to the same origin. The default.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/HttpChatTransport.cs#L21)
