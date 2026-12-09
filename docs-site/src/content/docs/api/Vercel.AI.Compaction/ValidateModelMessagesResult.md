---
title: "ValidateModelMessagesResult"
description: "Structured validation result returned by ValidateModelMessages(ValidateModelMessagesOptions). Maps to ValidateModelMessagesResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "ValidateModelMessagesResult"
  hidden: true
---

<a id="Vercel_AI_Compaction_ValidateModelMessagesResult"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class ValidateModelMessagesResult
```


Structured validation result returned by [ValidateModelMessages(ValidateModelMessagesOptions)](/api/Vercel.AI.Compaction/ModelMessageValidation/#Vercel_AI_Compaction_ModelMessageValidation_ValidateModelMessages_Vercel_AI_Compaction_ValidateModelMessagesOptions_). Maps to `ValidateModelMessagesResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L115)

## Properties

<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Issues_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Issues"></a>

### Issues


```csharp
public IReadOnlyList<MessageValidationIssue> Issues { get; }
```


The issues found. Empty when [Valid](#Vercel_AI_Compaction_ValidateModelMessagesResult_Valid) is true.

**Value:** [IReadOnlyList&lt;MessageValidationIssue&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L135)

<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Messages_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage> Messages { get; }
```


A copy of the validated messages when [Valid](#Vercel_AI_Compaction_ValidateModelMessagesResult_Valid) is true, otherwise empty.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L132)

<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Valid_"></a>
<a id="Vercel_AI_Compaction_ValidateModelMessagesResult_Valid"></a>

### Valid


```csharp
public bool Valid { get; }
```


Whether the history is valid.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L129)
