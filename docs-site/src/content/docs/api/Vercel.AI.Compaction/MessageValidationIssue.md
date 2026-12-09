---
title: "MessageValidationIssue"
description: "A single validation issue discovered in a message history. Maps to MessageValidationIssue."
editUrl: false
prev: false
next: false
sidebar:
  label: "MessageValidationIssue"
  hidden: true
---

<a id="Vercel_AI_Compaction_MessageValidationIssue"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class MessageValidationIssue
```


A single validation issue discovered in a message history. Maps to `MessageValidationIssue`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L54)

## Properties

<a id="Vercel_AI_Compaction_MessageValidationIssue_ApprovalId_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_ApprovalId"></a>

### ApprovalId


```csharp
public string? ApprovalId { get; }
```


Approval id of the issue, when there is one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L89)

<a id="Vercel_AI_Compaction_MessageValidationIssue_Code_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_Code"></a>

### Code


```csharp
public MessageValidationIssueCode Code { get; }
```


The issue code.

**Value:** [MessageValidationIssueCode](/api/Vercel.AI.Compaction/MessageValidationIssueCode/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L74)

<a id="Vercel_AI_Compaction_MessageValidationIssue_Message_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_Message"></a>

### Message


```csharp
public string Message { get; }
```


A description of the issue.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L77)

<a id="Vercel_AI_Compaction_MessageValidationIssue_MessageIndex_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_MessageIndex"></a>

### MessageIndex


```csharp
public int? MessageIndex { get; }
```


Index of the message with the issue, when there is one.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L80)

<a id="Vercel_AI_Compaction_MessageValidationIssue_PartIndex_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_PartIndex"></a>

### PartIndex


```csharp
public int? PartIndex { get; }
```


Index of the part with the issue, when there is one.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L83)

<a id="Vercel_AI_Compaction_MessageValidationIssue_ToolCallId_"></a>
<a id="Vercel_AI_Compaction_MessageValidationIssue_ToolCallId"></a>

### ToolCallId


```csharp
public string? ToolCallId { get; }
```


Tool call id of the issue, when there is one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L86)
