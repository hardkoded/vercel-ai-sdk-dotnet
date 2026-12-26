---
title: "SendMessageInput"
description: "The message that SendMessageAsync(SendMessageInput, ChatRequestOptions, CancellationToken) sends. C# has no union types, so the three upstream shapes (a mess..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SendMessageInput"
  hidden: true
---

<a id="Vercel_AI_Ui_SendMessageInput"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class SendMessageInput
```


The message that [SendMessageAsync(SendMessageInput, ChatRequestOptions, CancellationToken)](/api/Vercel.AI.Ui/AbstractChat/#Vercel_AI_Ui_AbstractChat_SendMessageAsync_Vercel_AI_Ui_SendMessageInput_Vercel_AI_Ui_ChatRequestOptions_System_Threading_CancellationToken_) sends.
C# has no union types, so the three upstream shapes (a message with parts, `text` with files and `files`) share one class.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L157)

## Properties

<a id="Vercel_AI_Ui_SendMessageInput_Files_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Files"></a>

### Files


```csharp
public IReadOnlyList<FileUIPart>? Files { get; init; }
```


The files of the message.

**Value:** [IReadOnlyList&lt;FileUIPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L172)

<a id="Vercel_AI_Ui_SendMessageInput_Id_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Id"></a>

### Id


```csharp
public string? Id { get; init; }
```


The id of the message. Maps to `CreateUIMessage.id`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L160)

<a id="Vercel_AI_Ui_SendMessageInput_MessageId_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_MessageId"></a>

### MessageId


```csharp
public string? MessageId { get; init; }
```


The id of the user message to replace. The messages after it are removed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L178)

<a id="Vercel_AI_Ui_SendMessageInput_Metadata_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Metadata"></a>

### Metadata


```csharp
public JsonElement? Metadata { get; init; }
```


The metadata of the message.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L175)

<a id="Vercel_AI_Ui_SendMessageInput_Parts_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Parts"></a>

### Parts


```csharp
public IReadOnlyList<UIMessagePart>? Parts { get; init; }
```


The parts of the message. It cannot be combined with [Text](#Vercel_AI_Ui_SendMessageInput_Text) or [Files](#Vercel_AI_Ui_SendMessageInput_Files).

**Value:** [IReadOnlyList&lt;UIMessagePart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L166)

<a id="Vercel_AI_Ui_SendMessageInput_Role_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Role"></a>

### Role


```csharp
public UIMessageRole? Role { get; init; }
```


The role of the message. The default is [User](/api/Vercel.AI.Ui/UIMessageRole/#Vercel_AI_Ui_UIMessageRole_User).

**Value:** `UIMessageRole?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L163)

<a id="Vercel_AI_Ui_SendMessageInput_Text_"></a>
<a id="Vercel_AI_Ui_SendMessageInput_Text"></a>

### Text


```csharp
public string? Text { get; init; }
```


The text of the message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L169)
