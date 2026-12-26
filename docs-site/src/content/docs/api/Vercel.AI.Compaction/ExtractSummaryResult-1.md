---
title: "ExtractSummaryResult<TMessage>"
description: "Result of ExtractSummary<TMessage>(IReadOnlyList<TMessage>). Maps to ExtractSummaryResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "ExtractSummaryResult<TMessage>"
  hidden: true
---

<a id="Vercel_AI_Compaction_ExtractSummaryResult_1"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class ExtractSummaryResult<TMessage> where TMessage : ModelMessage
```


Result of [ExtractSummary&lt;TMessage&gt;(IReadOnlyList&lt;TMessage&gt;)](/api/Vercel.AI.Compaction/SummaryMessages/#Vercel_AI_Compaction_SummaryMessages_ExtractSummary__1_System_Collections_Generic_IReadOnlyList___0__). Maps to `ExtractSummaryResult`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TMessage` |  |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L10)

## Properties

<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_Messages_"></a>
<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_Messages"></a>

### Messages


```csharp
public IReadOnlyList<TMessage> Messages { get; }
```


All messages excluding any marked summary messages, preserving order.

**Value:** [IReadOnlyList&lt;TMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L31)

<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_Summary_"></a>
<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_Summary"></a>

### Summary


```csharp
public TMessage? Summary { get; }
```


The most recent marked summary message found, or null if none exist.

**Value:** `TMessage`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L25)

<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_SummaryIndex_"></a>
<a id="Vercel_AI_Compaction_ExtractSummaryResult_1_SummaryIndex"></a>

### SummaryIndex


```csharp
public int SummaryIndex { get; }
```


The index of [Summary](#Vercel_AI_Compaction_ExtractSummaryResult_1_Summary) in the input list, or -1 if none exist.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/SummaryMessage.cs#L28)
