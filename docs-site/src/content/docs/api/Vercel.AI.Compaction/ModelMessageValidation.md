---
title: "ModelMessageValidation"
description: "Validates a message history. Maps to validate-model-messages.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ModelMessageValidation"
  hidden: true
---

<a id="Vercel_AI_Compaction_ModelMessageValidation"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public static class ModelMessageValidation
```


Validates a message history. Maps to `validate-model-messages.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L139)

## Methods

<a id="Vercel_AI_Compaction_ModelMessageValidation_ValidateModelMessages_"></a>
<a id="Vercel_AI_Compaction_ModelMessageValidation_ValidateModelMessages_Vercel_AI_Compaction_ValidateModelMessagesOptions_"></a>

### ValidateModelMessages(ValidateModelMessagesOptions)


```csharp
public static ValidateModelMessagesResult ValidateModelMessages(ValidateModelMessagesOptions options)
```


Validates that a message history is structurally sound and obeys tool-call and result pairing, approval pairing, and pending-call preservation.
Returns a result with structured issues instead of throwing. Maps to `validateModelMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ValidateModelMessagesOptions](/api/Vercel.AI.Compaction/ValidateModelMessagesOptions/) |  |

**Returns:** [ValidateModelMessagesResult](/api/Vercel.AI.Compaction/ValidateModelMessagesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/ValidateModelMessages.cs#L159)
