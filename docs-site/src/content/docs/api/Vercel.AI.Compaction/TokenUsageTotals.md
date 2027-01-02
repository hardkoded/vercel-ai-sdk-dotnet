---
title: "TokenUsageTotals"
description: "Cumulative provider-reported token consumption across all recorded requests. Maps to TokenUsageTotals."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsageTotals"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsageTotals"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed record TokenUsageTotals : IEquatable<TokenUsageTotals>
```


Cumulative provider-reported token consumption across all recorded requests. Maps to `TokenUsageTotals`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;TokenUsageTotals&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L38)

## Properties

<a id="Vercel_AI_Compaction_TokenUsageTotals_CacheWriteTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_CacheWriteTokens"></a>

### CacheWriteTokens


```csharp
public double CacheWriteTokens { get; init; }
```


Total cache write input tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L53)

<a id="Vercel_AI_Compaction_TokenUsageTotals_CachedInputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_CachedInputTokens"></a>

### CachedInputTokens


```csharp
public double CachedInputTokens { get; init; }
```


Total cached input tokens read.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L50)

<a id="Vercel_AI_Compaction_TokenUsageTotals_InputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_InputTokens"></a>

### InputTokens


```csharp
public double InputTokens { get; init; }
```


Total input tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L41)

<a id="Vercel_AI_Compaction_TokenUsageTotals_OutputTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_OutputTokens"></a>

### OutputTokens


```csharp
public double OutputTokens { get; init; }
```


Total output tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L44)

<a id="Vercel_AI_Compaction_TokenUsageTotals_ReasoningTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_ReasoningTokens"></a>

### ReasoningTokens


```csharp
public double ReasoningTokens { get; init; }
```


Total reasoning output tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L56)

<a id="Vercel_AI_Compaction_TokenUsageTotals_TotalTokens_"></a>
<a id="Vercel_AI_Compaction_TokenUsageTotals_TotalTokens"></a>

### TotalTokens


```csharp
public double TotalTokens { get; init; }
```


Total tokens.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L47)
