---
title: "TokenUsageRecordMeta"
description: "Optional metadata attached to a recorded usage entry. Maps to TokenUsageRecordMeta."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsageRecordMeta"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsageRecordMeta"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class TokenUsageRecordMeta
```


Optional metadata attached to a recorded usage entry. Maps to `TokenUsageRecordMeta`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L74)

## Properties

<a id="Vercel_AI_Compaction_TokenUsageRecordMeta_Label_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecordMeta_Label"></a>

### Label


```csharp
public string? Label { get; init; }
```


Label of the entry.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L80)

<a id="Vercel_AI_Compaction_TokenUsageRecordMeta_StepNumber_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecordMeta_StepNumber"></a>

### StepNumber


```csharp
public int? StepNumber { get; init; }
```


Step number of the entry.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L77)
