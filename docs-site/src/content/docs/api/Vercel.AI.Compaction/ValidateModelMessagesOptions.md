---
title: "ValidateModelMessagesOptions"
description: "Options of ValidateModelMessages(ValidateModelMessagesOptions). Maps to ValidateModelMessagesOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ValidateModelMessagesOptions"
  hidden: true
---

<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class ValidateModelMessagesOptions
```


Options of [ValidateModelMessages(ValidateModelMessagesOptions)](/api/Vercel.AI.Compaction/ModelMessageValidation/#Vercel_AI_Compaction_ModelMessageValidation_ValidateModelMessages_Vercel_AI_Compaction_ValidateModelMessagesOptions_). Maps to `ValidateModelMessagesOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L93)

## Properties

<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_AllowSystemMessages_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_AllowSystemMessages"></a>

### AllowSystemMessages


```csharp
public bool AllowSystemMessages { get; init; }
```


Whether `system` messages are allowed inside [Messages](#Vercel_AI_Compaction_ValidateModelMessagesOptions_Messages). Default is true.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L105)

<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_AllowTrailingPendingToolCalls_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_AllowTrailingPendingToolCalls"></a>

### AllowTrailingPendingToolCalls


```csharp
public bool AllowTrailingPendingToolCalls { get; init; }
```


Whether trailing unresolved client tool calls at the end of [Messages](#Vercel_AI_Compaction_ValidateModelMessagesOptions_Messages) are permitted (for example, when pausing
for client-side tool execution or human approval). Default is true.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L111)

<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_Messages_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage> Messages { get; init; }
```


The message history to validate.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L96)

<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_PreviousMessages_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesOptions_PreviousMessages"></a>

### PreviousMessages


```csharp
public IReadOnlyList<ModelMessage>? PreviousMessages { get; init; }
```


When set, verifies that a non-empty history was not reduced to an empty list, that every pending (unresolved) client tool call
from [PreviousMessages](#Vercel_AI_Compaction_ValidateModelMessagesOptions_PreviousMessages) is preserved unchanged, and that no previously completed tool call became pending again.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L102)
