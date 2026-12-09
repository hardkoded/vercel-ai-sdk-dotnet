---
title: "SplitMessagesResult"
description: "Lossless partition of a message list along atomic exchange boundaries. [..System, ..Custom, ..Older, ..Recent] preserves the exact input message order and re..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SplitMessagesResult"
  hidden: true
---

<a id="Vercel_AI_Compaction_SplitMessagesResult"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class SplitMessagesResult
```


Lossless partition of a message list along atomic exchange boundaries.
`[..System, ..Custom, ..Older, ..Recent]` preserves the exact input message order and references. Maps to `SplitMessagesResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L86)

## Properties

<a id="Vercel_AI_Compaction_SplitMessagesResult_Custom_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesResult_Custom"></a>

### Custom


```csharp
public IReadOnlyList<ModelMessage> Custom { get; }
```


Leading assistant messages that have only `custom` parts (for example OpenAI or Anthropic native compaction items)
that must remain ahead of any text summary.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L108)

<a id="Vercel_AI_Compaction_SplitMessagesResult_Older_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesResult_Older"></a>

### Older


```csharp
public IReadOnlyList<ModelMessage> Older { get; }
```


Older conversation messages safe to summarize, prune, or drop.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L111)

<a id="Vercel_AI_Compaction_SplitMessagesResult_Recent_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesResult_Recent"></a>

### Recent


```csharp
public IReadOnlyList<ModelMessage> Recent { get; }
```


Recent conversation messages kept verbatim along atomic exchange boundaries.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L114)

<a id="Vercel_AI_Compaction_SplitMessagesResult_System_"></a>
<a id="Vercel_AI_Compaction_SplitMessagesResult_System"></a>

### System


```csharp
public IReadOnlyList<ModelMessage> System { get; }
```


Leading `system` messages at the start of the messages.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/GroupMessageExchanges.cs#L102)
