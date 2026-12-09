---
title: "MessageValidationIssueCode"
description: "Machine-readable codes for issues returned by ValidateModelMessages(ValidateModelMessagesOptions). Maps to MessageValidationIssueCode."
editUrl: false
prev: false
next: false
sidebar:
  label: "MessageValidationIssueCode"
  hidden: true
---

<a id="Vercel_AI_Compaction_MessageValidationIssueCode"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public enum MessageValidationIssueCode
```


Machine-readable codes for issues returned by [ValidateModelMessages(ValidateModelMessagesOptions)](/api/Vercel.AI.Compaction/ModelMessageValidation/#Vercel_AI_Compaction_ModelMessageValidation_ValidateModelMessages_Vercel_AI_Compaction_ValidateModelMessagesOptions_). Maps to `MessageValidationIssueCode`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L11)

## Fields

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_DuplicateApprovalResponse"></a>

### DuplicateApprovalResponse


```csharp
DuplicateApprovalResponse = 11
```


An approval request has two responses. Maps to `duplicate-approval-response`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L47)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_DuplicateToolCall"></a>

### DuplicateToolCall


```csharp
DuplicateToolCall = 4
```


A tool call id is used again while its call is unresolved. Maps to `duplicate-tool-call`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L26)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_DuplicateToolResult"></a>

### DuplicateToolResult


```csharp
DuplicateToolResult = 6
```


A tool call has two results. Maps to `duplicate-tool-result`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L32)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_EmptyHistory"></a>

### EmptyHistory


```csharp
EmptyHistory = 1
```


The history is empty although the previous history was not. Maps to `empty-history`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L17)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_EmptyMessage"></a>

### EmptyMessage


```csharp
EmptyMessage = 2
```


A message has no content. Maps to `empty-message`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L20)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_InvalidSchema"></a>

### InvalidSchema


```csharp
InvalidSchema = 0
```


A message or part is malformed. Maps to `invalid-schema`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L14)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_MissingToolResult"></a>

### MissingToolResult


```csharp
MissingToolResult = 7
```


A tool call has no result. Maps to `missing-tool-result`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L35)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_OrphanedApprovalRequest"></a>

### OrphanedApprovalRequest


```csharp
OrphanedApprovalRequest = 9
```


An approval request references an unknown tool call. Maps to `orphaned-approval-request`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L41)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_OrphanedApprovalResponse"></a>

### OrphanedApprovalResponse


```csharp
OrphanedApprovalResponse = 10
```


An approval response has no matching request. Maps to `orphaned-approval-response`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L44)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_OrphanedToolResult"></a>

### OrphanedToolResult


```csharp
OrphanedToolResult = 5
```


A tool result has no matching tool call. Maps to `orphaned-tool-result`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L29)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_PendingToolCallChanged"></a>

### PendingToolCallChanged


```csharp
PendingToolCallChanged = 12
```


A pending tool call of the previous history changed. Maps to `pending-tool-call-changed`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L50)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_SystemMessageDisallowed"></a>

### SystemMessageDisallowed


```csharp
SystemMessageDisallowed = 3
```


A system message is not allowed. Maps to `system-message-disallowed`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L23)

<a id="Vercel_AI_Compaction_MessageValidationIssueCode_ToolNameMismatch"></a>

### ToolNameMismatch


```csharp
ToolNameMismatch = 8
```


A tool result names another tool than its call. Maps to `tool-name-mismatch`.

**Value:** [MessageValidationIssueCode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L38)
