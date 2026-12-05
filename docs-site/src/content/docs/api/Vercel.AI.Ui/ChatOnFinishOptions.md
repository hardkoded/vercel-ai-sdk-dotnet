---
title: "ChatOnFinishOptions"
description: "Options of OnFinish. Maps to the argument of ChatOnFinishCallback."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatOnFinishOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatOnFinishOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatOnFinishOptions
```


Options of [OnFinish](/api/Vercel.AI.Ui/ChatInit/#Vercel_AI_Ui_ChatInit_OnFinish). Maps to the argument of `ChatOnFinishCallback`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L83)

## Properties

<a id="Vercel_AI_Ui_ChatOnFinishOptions_FinishReason_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_FinishReason"></a>

### FinishReason


```csharp
public string? FinishReason { get; init; }
```


The reason why the generation finished, as the `finish` chunk carries it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L101)

<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsAbort_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsAbort"></a>

### IsAbort


```csharp
public bool IsAbort { get; init; }
```


Whether the request has been aborted.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L92)

<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsDisconnect_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsDisconnect"></a>

### IsDisconnect


```csharp
public bool IsDisconnect { get; init; }
```


Whether the request has been ended by a network error.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L95)

<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsError_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_IsError"></a>

### IsError


```csharp
public bool IsError { get; init; }
```


Whether the request has been ended by an error.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L98)

<a id="Vercel_AI_Ui_ChatOnFinishOptions_Message_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_Message"></a>

### Message


```csharp
public UIMessage Message { get; init; }
```


The assistant message that was streamed.

**Value:** [UIMessage](/api/Vercel.AI.Ui/UIMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L86)

<a id="Vercel_AI_Ui_ChatOnFinishOptions_Messages_"></a>
<a id="Vercel_AI_Ui_ChatOnFinishOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<UIMessage> Messages { get; init; }
```


The full chat history, including the assistant message.

**Value:** [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L89)
