---
title: "DefaultChatTransportInitOptions"
description: "Options of DefaultChatTransport."
editUrl: false
prev: false
next: false
sidebar:
  label: "DefaultChatTransportInitOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_DefaultChatTransportInitOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class DefaultChatTransportInitOptions : HttpChatTransportInitOptions
```


Options of [DefaultChatTransport](/api/Vercel.AI.Ui/DefaultChatTransport/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [HttpChatTransportInitOptions](/api/Vercel.AI.Ui/HttpChatTransportInitOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L12)

## Properties

<a id="Vercel_AI_Ui_DefaultChatTransportInitOptions_ResumeStreamIsReplay_"></a>
<a id="Vercel_AI_Ui_DefaultChatTransportInitOptions_ResumeStreamIsReplay"></a>

### ResumeStreamIsReplay


```csharp
public bool ResumeStreamIsReplay { get; init; }
```


Whether resumed streams replay the response from the beginning. Defaults to true.
Set to false for endpoints that only continue the interrupted response, even when they emit a start chunk.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DefaultChatTransport.cs#L18)
