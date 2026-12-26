---
title: "UIMessageCompletion"
description: "Checks on the last assistant message of a chat. Maps to last-assistant-message-is-complete-with-*.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "UIMessageCompletion"
  hidden: true
---

<a id="Vercel_AI_Ui_UIMessageCompletion"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public static class UIMessageCompletion
```


Checks on the last assistant message of a chat. Maps to `last-assistant-message-is-complete-with-*.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/LastAssistantMessageIsCompleteWithToolCalls.cs#L7)

## Methods

<a id="Vercel_AI_Ui_UIMessageCompletion_LastAssistantMessageIsCompleteWithApprovalResponses_"></a>
<a id="Vercel_AI_Ui_UIMessageCompletion_LastAssistantMessageIsCompleteWithApprovalResponses_System_Collections_Generic_IReadOnlyList_Vercel_AI_Ui_UIMessage__"></a>

### `LastAssistantMessageIsCompleteWithApprovalResponses(IReadOnlyList<UIMessage>)`


```csharp
public static bool LastAssistantMessageIsCompleteWithApprovalResponses(IReadOnlyList<UIMessage> messages)
```


Checks if the last message is an assistant message with completed tool call approvals.
The last step of the message must have at least one tool approval response and
all tool approvals must have a response.
Maps to `lastAssistantMessageIsCompleteWithApprovalResponses`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/LastAssistantMessageIsCompleteWithApprovalResponses.cs#L16)

<a id="Vercel_AI_Ui_UIMessageCompletion_LastAssistantMessageIsCompleteWithToolCalls_"></a>
<a id="Vercel_AI_Ui_UIMessageCompletion_LastAssistantMessageIsCompleteWithToolCalls_System_Collections_Generic_IReadOnlyList_Vercel_AI_Ui_UIMessage__"></a>

### `LastAssistantMessageIsCompleteWithToolCalls(IReadOnlyList<UIMessage>)`


```csharp
public static bool LastAssistantMessageIsCompleteWithToolCalls(IReadOnlyList<UIMessage> messages)
```


Checks if the last message is an assistant message with completed tool calls.
The last step of the message must have at least one tool invocation and
all tool invocations must have a result. Completed model text may follow
the tool invocation because client-side tool results update parts in place,
but trailing text without a completed stream state prevents resubmission.
Maps to `lastAssistantMessageIsCompleteWithToolCalls`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;UIMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/LastAssistantMessageIsCompleteWithToolCalls.cs#L17)
