---
title: "TokenUsage"
description: "Composable aggregator for actual provider-reported token usage across model requests and agent steps. It stores the input and output token consumption of eac..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenUsage"
  hidden: true
---

<a id="Vercel_AI_Compaction_TokenUsage"></a>

Namespace: [Vercel.AI.Compaction](/api/Vercel.AI.Compaction/)


```csharp
public sealed class TokenUsage
```


Composable aggregator for actual provider-reported token usage across model requests and agent steps. It stores the input and output token consumption of
each request and exposes per-request [Records](#Vercel_AI_Compaction_TokenUsage_Records), the latest request ([Last](#Vercel_AI_Compaction_TokenUsage_Last)), and cumulative [Totals](#Vercel_AI_Compaction_TokenUsage_Totals).
Maps to the object returned by `tokenUsage`. Safe to use from concurrent calls.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L88)

## Constructors

<a id="Vercel_AI_Compaction_TokenUsage__ctor_"></a>
<a id="Vercel_AI_Compaction_TokenUsage__ctor_Vercel_AI_Compaction_TokenUsageOptions_"></a>

### TokenUsage(TokenUsageOptions?)


```csharp
public TokenUsage(TokenUsageOptions? options = null)
```


Creates an aggregator. Maps to `tokenUsage`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [TokenUsageOptions](/api/Vercel.AI.Compaction/TokenUsageOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L94)

## Properties

<a id="Vercel_AI_Compaction_TokenUsage_Last_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_Last"></a>

### Last


```csharp
public TokenUsageRecord? Last { get; }
```


The most recently recorded request's usage, or null before the first response. Useful for checking the latest context size (`Last?.InputTokens`).

**Value:** [TokenUsageRecord](/api/Vercel.AI.Compaction/TokenUsageRecord/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L145)

<a id="Vercel_AI_Compaction_TokenUsage_Records_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_Records"></a>

### Records


```csharp
public IReadOnlyList<TokenUsageRecord> Records { get; }
```


All recorded per-request usage entries, in chronological order.

**Value:** [IReadOnlyList&lt;TokenUsageRecord&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L157)

<a id="Vercel_AI_Compaction_TokenUsage_Totals_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_Totals"></a>

### Totals


```csharp
public TokenUsageTotals Totals { get; }
```


Cumulative tokens consumed across all recorded requests.

**Value:** [TokenUsageTotals](/api/Vercel.AI.Compaction/TokenUsageTotals/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L169)

## Methods

<a id="Vercel_AI_Compaction_TokenUsage_OnStepEnd_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_OnStepEnd_Vercel_AI_StepResult_System_Threading_CancellationToken_"></a>

### OnStepEnd(StepResult, CancellationToken)


```csharp
public Task OnStepEnd(StepResult step, CancellationToken cancellationToken = default)
```


Bound callback assignable directly to `OnStepEnd` of a generate call, a stream call, or an agent. Records the usage of the step.
Maps to `onStepEnd`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `step` | [StepResult](/api/Vercel.AI/StepResult/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L133)

<a id="Vercel_AI_Compaction_TokenUsage_Record_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_Record_Vercel_AI_Provider_LanguageModelUsage_Vercel_AI_Compaction_TokenUsageRecordMeta_"></a>

### Record(LanguageModelUsage, TokenUsageRecordMeta?)


```csharp
public TokenUsageRecord Record(LanguageModelUsage usage, TokenUsageRecordMeta? meta = null)
```


Records actual provider-reported usage from a completed model response. Maps to `record`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `usage` | [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/) |  |
| `meta` | [TokenUsageRecordMeta](/api/Vercel.AI.Compaction/TokenUsageRecordMeta/) |  |

**Returns:** [TokenUsageRecord](/api/Vercel.AI.Compaction/TokenUsageRecord/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L100)

<a id="Vercel_AI_Compaction_TokenUsage_Reset_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_Reset"></a>

### Reset()


```csharp
public void Reset()
```


Clears all recorded usage entries. Maps to `reset`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L203)

<a id="Vercel_AI_Compaction_TokenUsage_ToJson_"></a>
<a id="Vercel_AI_Compaction_TokenUsage_ToJson"></a>

### ToJson()


```csharp
public TokenUsageSnapshot ToJson()
```


Returns a snapshot of all recorded usage entries. Maps to `toJSON`.

**Returns:** [TokenUsageSnapshot](/api/Vercel.AI.Compaction/TokenUsageSnapshot/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Messages/TokenUsage.cs#L212)
