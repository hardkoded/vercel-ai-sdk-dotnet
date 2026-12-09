---
title: "MessageExchanges"
description: "Groups messages into atomic exchanges and splits them for compaction. Maps to group-message-exchanges.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "MessageExchanges"
  hidden: true
---

<a id="Vercel_AI_Compaction_MessageExchanges"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public static class MessageExchanges
```


Groups messages into atomic exchanges and splits them for compaction. Maps to `group-message-exchanges.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L118)

## Methods

<a id="Vercel_AI_Compaction_MessageExchanges_GroupMessageExchanges_"></a>
<a id="Vercel_AI_Compaction_MessageExchanges_GroupMessageExchanges_System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_ModelMessage__"></a>

### `GroupMessageExchanges(IReadOnlyList<ModelMessage>)`


```csharp
public static IReadOnlyList<MessageExchange> GroupMessageExchanges(IReadOnlyList<ModelMessage> messages)
```


Groups `messages` into atomic exchanges so callers never split an assistant tool call or approval request away from its corresponding
tool results or approval responses. The grouping is lossless: the messages of the exchanges, in order, are the input messages. Maps to `groupMessageExchanges`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [IReadOnlyList&lt;MessageExchange&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L139)

<a id="Vercel_AI_Compaction_MessageExchanges_IsCustomMessage_"></a>
<a id="Vercel_AI_Compaction_MessageExchanges_IsCustomMessage_Vercel_AI_Provider_ModelMessage_"></a>

### IsCustomMessage(ModelMessage)


```csharp
public static bool IsCustomMessage(ModelMessage message)
```


Returns true when `message` is an assistant message that has only provider `custom` parts (such as native compaction checkpoints).
Maps to `isCustomMessage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [ModelMessage](/api/Vercel.AI.Provider/ModelMessage/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L124)

<a id="Vercel_AI_Compaction_MessageExchanges_SplitMessages_"></a>
<a id="Vercel_AI_Compaction_MessageExchanges_SplitMessages_Vercel_AI_Compaction_SplitMessagesOptions_"></a>

### SplitMessages(SplitMessagesOptions)


```csharp
public static SplitMessagesResult SplitMessages(SplitMessagesOptions options)
```


Splits messages into system, custom, older, and recent messages without breaking tool-call and tool-result or approval exchanges. Maps to `splitMessages`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SplitMessagesOptions](/api/Vercel.AI.Compaction/SplitMessagesOptions/) |  |

**Returns:** [SplitMessagesResult](/api/Vercel.AI.Compaction/SplitMessagesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L253)
