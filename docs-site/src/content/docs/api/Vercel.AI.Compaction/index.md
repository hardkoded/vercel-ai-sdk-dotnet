---
title: "Vercel.AI.Compaction"
description: "Helpers that compact long conversations: token usage, summary messages, exchange splitting, tool result mapping, and history validation."
editUrl: false
sidebar:
  label: "Vercel.AI.Compaction"
---

[API reference](/api/)

Helpers that compact long conversations: token usage, summary messages, exchange splitting, tool result mapping, and history validation.

## Classes

| Type | Summary |
| --- | --- |
| [ExtractSummaryResult&lt;TMessage&gt;](/api/Vercel.AI.Compaction/ExtractSummaryResult-1/) | Result of ExtractSummary&lt;TMessage&gt;(IReadOnlyList&lt;TMessage&gt;). Maps to ExtractSummaryResult. |
| [MapToolResultContext](/api/Vercel.AI.Compaction/MapToolResultContext/) | Context passed to the MapToolResults(IReadOnlyList&lt;ModelMessage&gt;, Func&lt;MapToolResultContext, ToolModelMessage&gt;) transform callback for each tool-result part. Maps to MapToolResultContext. |
| [MessageExchange](/api/Vercel.AI.Compaction/MessageExchange/) | An atomic unit of messages that should not be split apart when slicing or compacting conversation history. Maps to MessageExchange. |
| [MessageExchanges](/api/Vercel.AI.Compaction/MessageExchanges/) | Groups messages into atomic exchanges and splits them for compaction. Maps to group-message-exchanges.ts. |
| [MessageValidationIssue](/api/Vercel.AI.Compaction/MessageValidationIssue/) | A single validation issue discovered in a message history. Maps to MessageValidationIssue. |
| [ModelMessageValidation](/api/Vercel.AI.Compaction/ModelMessageValidation/) | Validates a message history. Maps to validate-model-messages.ts. |
| [SplitMessagesOptions](/api/Vercel.AI.Compaction/SplitMessagesOptions/) | Options of SplitMessages(SplitMessagesOptions). Maps to SplitMessagesOptions. |
| [SplitMessagesResult](/api/Vercel.AI.Compaction/SplitMessagesResult/) | Lossless partition of a message list along atomic exchange boundaries. [..System, ..Custom, ..Older, ..Recent] preserves the exact input message order and references. Maps to SplitMessagesResult. |
| [SummaryMessages](/api/Vercel.AI.Compaction/SummaryMessages/) | Summary message helpers for compaction. Maps to summary-message.ts. |
| [TokenUsage](/api/Vercel.AI.Compaction/TokenUsage/) | Composable aggregator for actual provider-reported token usage across model requests and agent steps. It stores the input and output token consumption of each request and exposes per-request Records, the latest request (Last), and cumulative Totals. Maps to the object returned by tokenUsage. Safe to use from concurrent calls. |
| [TokenUsageOptions](/api/Vercel.AI.Compaction/TokenUsageOptions/) | Options for TokenUsage. Maps to TokenUsageOptions. |
| [TokenUsageRecord](/api/Vercel.AI.Compaction/TokenUsageRecord/) | Actual provider-reported token consumption for a single model request. Maps to TokenUsageRecord. |
| [TokenUsageRecordMeta](/api/Vercel.AI.Compaction/TokenUsageRecordMeta/) | Optional metadata attached to a recorded usage entry. Maps to TokenUsageRecordMeta. |
| [TokenUsageSnapshot](/api/Vercel.AI.Compaction/TokenUsageSnapshot/) | Snapshot of recorded token usage for persisting across turns or durable workflows. Maps to TokenUsageSnapshot. |
| [TokenUsageTotals](/api/Vercel.AI.Compaction/TokenUsageTotals/) | Cumulative provider-reported token consumption across all recorded requests. Maps to TokenUsageTotals. |
| [ToolResultMapping](/api/Vercel.AI.Compaction/ToolResultMapping/) | Transforms tool results in a message list. Maps to map-tool-results.ts. |
| [ValidateModelMessagesOptions](/api/Vercel.AI.Compaction/ValidateModelMessagesOptions/) | Options of ValidateModelMessages(ValidateModelMessagesOptions). Maps to ValidateModelMessagesOptions. |
| [ValidateModelMessagesResult](/api/Vercel.AI.Compaction/ValidateModelMessagesResult/) | Structured validation result returned by ValidateModelMessages(ValidateModelMessagesOptions). Maps to ValidateModelMessagesResult. |

## Enums

| Type | Summary |
| --- | --- |
| [MessageExchangeKind](/api/Vercel.AI.Compaction/MessageExchangeKind/) | Classification of an atomic exchange group returned by GroupMessageExchanges(IReadOnlyList&lt;ModelMessage&gt;). Maps to MessageExchangeKind. |
| [MessageValidationIssueCode](/api/Vercel.AI.Compaction/MessageValidationIssueCode/) | Machine-readable codes for issues returned by ValidateModelMessages(ValidateModelMessagesOptions). Maps to MessageValidationIssueCode. |
