---
title: "ChatAddToolApprovalResponseOptions"
description: "Options of AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions). Maps to ChatAddToolApproveResponseFunction."
editUrl: false
prev: false
next: false
sidebar:
  label: "ChatAddToolApprovalResponseOptions"
  hidden: true
---

<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class ChatAddToolApprovalResponseOptions
```


Options of [AddToolApprovalResponseAsync(ChatAddToolApprovalResponseOptions)](/api/Vercel.AI.Ui/AbstractChat/#Vercel_AI_Ui_AbstractChat_AddToolApprovalResponseAsync_Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_). Maps to `ChatAddToolApproveResponseFunction`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L211)

## Properties

<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Approved_"></a>
<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Approved"></a>

### Approved


```csharp
public bool Approved { get; init; }
```


Whether the approval was granted or denied.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L217)

<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Id_"></a>
<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Id"></a>

### Id


```csharp
public string Id { get; init; }
```


The approval id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L214)

<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Options_"></a>
<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Options"></a>

### Options


```csharp
public ChatRequestOptions? Options { get; init; }
```


Request options to be used if [SendAutomaticallyWhen](/api/Vercel.AI.Ui/ChatInit/#Vercel_AI_Ui_ChatInit_SendAutomaticallyWhen) returns true.

**Value:** [ChatRequestOptions](/api/Vercel.AI.Ui/ChatRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L223)

<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Reason_"></a>
<a id="Vercel_AI_Ui_ChatAddToolApprovalResponseOptions_Reason"></a>

### Reason


```csharp
public string? Reason { get; init; }
```


Optional reason for the approval or denial.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/Chat.cs#L220)
