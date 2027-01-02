---
title: "TokenUsageRecord"
description: "Actual provider-reported token consumption for a single model request. Maps to TokenUsageRecord."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsageRecord"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsageRecord"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed record TokenUsageRecord : IEquatable<TokenUsageRecord>
```


Actual provider-reported token consumption for a single model request. Maps to `TokenUsageRecord`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;TokenUsageRecord&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L10)

## Properties

<a id="Vercel_AI_Compaction_TokenUsageRecord_CacheWriteTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_CacheWriteTokens"></a>

### CacheWriteTokens


```csharp
public double? CacheWriteTokens { get; init; }
```


Cache write input tokens, when reported by the provider.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L25)

<a id="Vercel_AI_Compaction_TokenUsageRecord_CachedInputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_CachedInputTokens"></a>

### CachedInputTokens


```csharp
public double? CachedInputTokens { get; init; }
```


Cached input tokens read, when reported by the provider.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L22)

<a id="Vercel_AI_Compaction_TokenUsageRecord_InputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_InputTokens"></a>

### InputTokens


```csharp
public double InputTokens { get; init; }
```


Provider-reported input tokens for this request.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L13)

<a id="Vercel_AI_Compaction_TokenUsageRecord_Label_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_Label"></a>

### Label


```csharp
public string? Label { get; init; }
```


Optional caller-supplied label (for example `compaction` or `step`).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L34)

<a id="Vercel_AI_Compaction_TokenUsageRecord_OutputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_OutputTokens"></a>

### OutputTokens


```csharp
public double OutputTokens { get; init; }
```


Provider-reported output tokens for this request.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L16)

<a id="Vercel_AI_Compaction_TokenUsageRecord_ReasoningTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_ReasoningTokens"></a>

### ReasoningTokens


```csharp
public double? ReasoningTokens { get; init; }
```


Reasoning output tokens, when reported by the provider.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L28)

<a id="Vercel_AI_Compaction_TokenUsageRecord_StepNumber_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_StepNumber"></a>

### StepNumber


```csharp
public int? StepNumber { get; init; }
```


Step number when recorded from `OnStepEnd`, or caller-supplied step index.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L31)

<a id="Vercel_AI_Compaction_TokenUsageRecord_TotalTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageRecord_TotalTokens"></a>

### TotalTokens


```csharp
public double TotalTokens { get; init; }
```


Provider-reported total tokens (`InputTokens + OutputTokens`).

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L19)
