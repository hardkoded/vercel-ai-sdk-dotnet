---
title: "TokenUsageSnapshot"
description: "Snapshot of recorded token usage for persisting across turns or durable workflows. Maps to TokenUsageSnapshot."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsageSnapshot"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsageSnapshot"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class TokenUsageSnapshot
```


Snapshot of recorded token usage for persisting across turns or durable workflows. Maps to `TokenUsageSnapshot`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L60)

## Properties

<a id="Vercel_AI_Compaction_TokenUsageSnapshot_Records_"></a>
<a id="Vercel_AI_Compaction_TokenUsageSnapshot_Records"></a>

### Records


```csharp
public IReadOnlyList<TokenUsageRecord> Records { get; init; }
```


The recorded usage entries.

**Value:** [IReadOnlyList&lt;TokenUsageRecord&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L63)
