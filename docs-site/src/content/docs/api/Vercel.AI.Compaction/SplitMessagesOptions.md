---
title: "SplitMessagesOptions"
description: "Options of SplitMessages(SplitMessagesOptions). Maps to SplitMessagesOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "SplitMessagesOptions"
  hidden: true
---

<a id="Vercel_AI_Compaction_SplitMessagesOptions"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class SplitMessagesOptions
```


Options of [SplitMessages(SplitMessagesOptions)](/api/Vercel.AI.Compaction/MessageExchanges/#Vercel_AI_Compaction_MessageExchanges_SplitMessages_Vercel_AI_Compaction_SplitMessagesOptions_). Maps to `SplitMessagesOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L58)

## Properties

<a id="Vercel_AI_Compaction_SplitMessagesOptions_CountTokens_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesOptions_CountTokens"></a>

### CountTokens


```csharp
public Func<IReadOnlyList<ModelMessage>, int>? CountTokens { get; init; }
```


Deterministic token counter for a message slice. Required with [MaxRecentTokens](#Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens).

**Value:** [Func&lt;IReadOnlyList&lt;ModelMessage&gt;, int&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L79)

<a id="Vercel_AI_Compaction_SplitMessagesOptions_KeepCurrentTurn_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesOptions_KeepCurrentTurn"></a>

### KeepCurrentTurn


```csharp
public bool KeepCurrentTurn { get; init; }
```


When true (default), keeps the current in-progress user turn (starting at the last non-summary user message through the end of history) intact in
[Recent](/api/Vercel.AI.Compaction/SplitMessagesResult/#Vercel_AI_Compaction_SplitMessagesResult_Recent), even if it exceeds [KeepRecentExchanges](#Vercel_AI_Compaction_SplitMessagesOptions_KeepRecentExchanges) or [MaxRecentTokens](#Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L67)

<a id="Vercel_AI_Compaction_SplitMessagesOptions_KeepRecentExchanges_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesOptions_KeepRecentExchanges"></a>

### KeepRecentExchanges


```csharp
public int? KeepRecentExchanges { get; init; }
```


Number of trailing atomic exchanges to retain in [Recent](/api/Vercel.AI.Compaction/SplitMessagesResult/#Vercel_AI_Compaction_SplitMessagesResult_Recent). Required without [MaxRecentTokens](#Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens).
With [MaxRecentTokens](#Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens) it is an optional upper bound on how many trailing exchanges to retain within the budget.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L73)

<a id="Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesOptions_MaxRecentTokens"></a>

### MaxRecentTokens


```csharp
public int? MaxRecentTokens { get; init; }
```


Maximum token budget for the recent exchanges, measured with [CountTokens](#Vercel_AI_Compaction_SplitMessagesOptions_CountTokens).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L76)

<a id="Vercel_AI_Compaction_SplitMessagesOptions_Messages_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesOptions_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage> Messages { get; init; }
```


The conversation messages to partition.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L61)
