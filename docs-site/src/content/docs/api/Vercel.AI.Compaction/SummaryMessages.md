---
title: "SummaryMessages"
description: "Summary message helpers for compaction. Maps to summary-message.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "SummaryMessages"
  hidden: true
---

<a id="Vercel_AI_Compaction_SummaryMessages"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public static class SummaryMessages
```


Summary message helpers for compaction. Maps to `summary-message.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L31)

## Methods

<a id="Vercel_AI_Compaction_SummaryMessages_CreateSummaryMessage_"></a>
<a id="Vercel_AI_Compaction_SummaryMessages_CreateSummaryMessage_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_UserContentPart__"></a>

### `CreateSummaryMessage(IReadOnlyList<UserContentPart>)`


```csharp
public static UserModelMessage CreateSummaryMessage(IReadOnlyList<UserContentPart> content)
```


Creates a `user` model message from content parts, marked as a compaction summary. Maps to `createSummaryMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `content` | [IReadOnlyList&lt;UserContentPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [UserModelMessage](/api/Vercel.AI.Provider/UserModelMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L55)

<a id="Vercel_AI_Compaction_SummaryMessages_CreateSummaryMessage_System_String_"></a>

### CreateSummaryMessage(string)


```csharp
public static UserModelMessage CreateSummaryMessage(string content)
```


Creates a `user` model message marked as a compaction summary. Maps to `createSummaryMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `content` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [UserModelMessage](/api/Vercel.AI.Provider/UserModelMessage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L49)

<a id="Vercel_AI_Compaction_SummaryMessages_ExtractSummary_"></a>
<a id="Vercel_AI_Compaction_SummaryMessages_ExtractSummary__1_System_Collections_Generic_IReadOnlyList___0__"></a>

### `ExtractSummary<TMessage>(IReadOnlyList<TMessage>)`


```csharp
public static ExtractSummaryResult<TMessage> ExtractSummary<TMessage>(IReadOnlyList<TMessage> messages) where TMessage : ModelMessage
```


Extracts marked summary messages from `messages` so a compaction strategy can fold the previous summary into an updated summary in place.
Maps to `extractSummary`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TMessage` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;TMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** `ExtractSummaryResult&lt;TMessage&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L75)

<a id="Vercel_AI_Compaction_SummaryMessages_IsSummaryMessage_"></a>
<a id="Vercel_AI_Compaction_SummaryMessages_IsSummaryMessage_Vercel_AI_Provider_ModelMessage_"></a>

### IsSummaryMessage(ModelMessage)


```csharp
public static bool IsSummaryMessage(ModelMessage message)
```


Returns true when `message` has [Summary](/api/Vercel.AI.Provider/ModelMessage/#Vercel_AI_Provider_ModelMessage_Summary) set to true. Maps to `isSummaryMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [ModelMessage](/api/Vercel.AI.Provider/ModelMessage/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L61)

<a id="Vercel_AI_Compaction_SummaryMessages_MarkSummaryMessage_"></a>
<a id="Vercel_AI_Compaction_SummaryMessages_MarkSummaryMessage__1___0_"></a>

### `MarkSummaryMessage<TMessage>(TMessage)`


```csharp
public static TMessage MarkSummaryMessage<TMessage>(TMessage message) where TMessage : ModelMessage
```


Marks any model message as a compaction summary by setting [Summary](/api/Vercel.AI.Provider/ModelMessage/#Vercel_AI_Provider_ModelMessage_Summary) to true on a copy of the message.
`Summary` is never forwarded to model providers. Preserves the message type and its provider options. Maps to `markSummaryMessage`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TMessage` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | `TMessage` |  |

**Returns:** `TMessage`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L37)
