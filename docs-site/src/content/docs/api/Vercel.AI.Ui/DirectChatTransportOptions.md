---
title: "DirectChatTransportOptions"
description: "Options of DirectChatTransport. Maps to DirectChatTransportOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "DirectChatTransportOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_DirectChatTransportOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public class DirectChatTransportOptions
```


Options of [DirectChatTransport](/api/Vercel.AI.Ui/DirectChatTransport/). Maps to `DirectChatTransportOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L16)

## Properties

<a id="Vercel_AI_Ui_DirectChatTransportOptions_Agent_"></a>
<a id="Vercel_AI_Ui_DirectChatTransportOptions_Agent"></a>

### Agent


```csharp
public IAgent? Agent { get; init; }
```


The agent to use for generating responses. Maps to `agent`.

**Value:** [IAgent](/api/Vercel.AI/IAgent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L19)

<a id="Vercel_AI_Ui_DirectChatTransportOptions_UIMessageStreamOptions_"></a>
<a id="Vercel_AI_Ui_DirectChatTransportOptions_UIMessageStreamOptions"></a>

### UIMessageStreamOptions


```csharp
public UIMessageStreamOptions? UIMessageStreamOptions { get; init; }
```


The UI message stream options, the `...UIMessageStreamOptions` rest of the upstream options.
Its [OnFinish](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/#Vercel_AI_AspNetCore_UIMessageStreamOptions_OnFinish) is ignored, and its
[OriginalMessages](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/#Vercel_AI_AspNetCore_UIMessageStreamOptions_OriginalMessages) default to the validated messages.

**Value:** [UIMessageStreamOptions](/api/Vercel.AI.AspNetCore/UIMessageStreamOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/DirectChatTransport.cs#L26)
