---
title: "TokenUsageOptions"
description: "Options for TokenUsage. Maps to TokenUsageOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsageOptions"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsageOptions"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class TokenUsageOptions
```


Options for [TokenUsage](/api/Vercel.AI.Compaction/TokenUsage/). Maps to `TokenUsageOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L67)

## Properties

<a id="Vercel_AI_Compaction_TokenUsageOptions_Snapshot_"></a>
<a id="Vercel_AI_Compaction_TokenUsageOptions_Snapshot"></a>

### Snapshot


```csharp
public TokenUsageSnapshot? Snapshot { get; init; }
```


Snapshot previously produced by [ToJson()](/api/Vercel.AI.Compaction/TokenUsage/#Vercel_AI_Compaction_TokenUsage_ToJson) to resume aggregating usage across requests or durable sessions.

**Value:** [TokenUsageSnapshot](/api/Vercel.AI.Compaction/TokenUsageSnapshot/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L70)
