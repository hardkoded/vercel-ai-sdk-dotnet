---
title: "ChatRegenerateOptions"
description: "Options of RegenerateAsync(ChatRegenerateOptions, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatRegenerateOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatRegenerateOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatRegenerateOptions : ChatRequestOptions
```


Options of [RegenerateAsync(ChatRegenerateOptions, CancellationToken)](/api/Vercel.AI.Ui/AbstractChat/#Vercel_AI_Ui_AbstractChat_RegenerateAsync_Vercel_AI_Ui_ChatRegenerateOptions_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L182)

## Properties

<a id="Vercel_AI_Ui_ChatRegenerateOptions_MessageId_"></a>
<a id="Vercel_AI_Ui_ChatRegenerateOptions_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


The id of the message to regenerate. The default is the last message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L185)
