---
title: "MessageExchange"
description: "An atomic unit of messages that should not be split apart when slicing or compacting conversation history. Maps to MessageExchange."
editUrl: false
prev: false
next: false
sidebar:
  label: "MessageExchange"
  hidden: true
---

<a id="Vercel_AI_Compaction_MessageExchange"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class MessageExchange
```


An atomic unit of messages that should not be split apart when slicing or compacting conversation history. Maps to `MessageExchange`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L29)

## Properties

<a id="Vercel_AI_Compaction_MessageExchange_EndIndex_"></a>
<a id="Vercel_AI_Compaction_MessageExchange_EndIndex"></a>

### EndIndex


```csharp
public int EndIndex { get; }
```


Exclusive end index in the original message list.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L54)

<a id="Vercel_AI_Compaction_MessageExchange_Kind_"></a>
<a id="Vercel_AI_Compaction_MessageExchange_Kind"></a>

### Kind


```csharp
public MessageExchangeKind Kind { get; }
```


The kind of exchange.

**Value:** [MessageExchangeKind](/api/Vercel.AI.Compaction/MessageExchangeKind/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L45)

<a id="Vercel_AI_Compaction_MessageExchange_Messages_"></a>
<a id="Vercel_AI_Compaction_MessageExchange_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage> Messages { get; }
```


The messages of the exchange.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L48)

<a id="Vercel_AI_Compaction_MessageExchange_StartIndex_"></a>
<a id="Vercel_AI_Compaction_MessageExchange_StartIndex"></a>

### StartIndex


```csharp
public int StartIndex { get; }
```


Inclusive start index in the original message list.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L51)
