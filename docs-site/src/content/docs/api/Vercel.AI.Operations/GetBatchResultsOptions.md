---
title: "GetBatchResultsOptions"
description: "Options for Batch.GetBatchResults. Upstream GetBatchResultsOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GetBatchResultsOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_GetBatchResultsOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class GetBatchResultsOptions : GetBatchStatusOptions
```


Options for `Batch.GetBatchResults`. Upstream `GetBatchResultsOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchCallOptions](/api/Vercel.AI.Operations/BatchCallOptions/) → [GetBatchStatusOptions](/api/Vercel.AI.Operations/GetBatchStatusOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1067)

## Properties

<a id="Vercel_AI_Operations_GetBatchResultsOptions_Download_"></a>
<a id="Vercel_AI_Operations_GetBatchResultsOptions_Download"></a>

### Download


```csharp
public Func<string, CancellationToken, Task<DownloadedMedia>>? Download { get; set; }
```


Downloads file URLs inside results. Without it, the built-in download fetches them.

**Value:** [Func&lt;string, CancellationToken, Task&lt;DownloadedMedia&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1082)

<a id="Vercel_AI_Operations_GetBatchResultsOptions_Output_"></a>
<a id="Vercel_AI_Operations_GetBatchResultsOptions_Output"></a>

### Output


```csharp
public OutputSpec? Output { get; set; }
```


The output specification that was passed to [StartBatchAsync(StartBatchOptions, CancellationToken)](/api/Vercel.AI.Operations/Batch/#Vercel_AI_Operations_Batch_StartBatchAsync_Vercel_AI_Operations_StartBatchOptions_System_Threading_CancellationToken_). When set, the text of each
successful item is parsed and validated with it.

**Value:** [OutputSpec](/api/Vercel.AI/OutputSpec/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1079)

<a id="Vercel_AI_Operations_GetBatchResultsOptions_Tools_"></a>
<a id="Vercel_AI_Operations_GetBatchResultsOptions_Tools"></a>

### Tools


```csharp
public IReadOnlyList<Tool>? Tools { get; set; }
```


Tools used to parse the tool calls in results. They are not executed. A provider tool with
[SupportsDeferredResults](/api/Vercel.AI/Tool/#Vercel_AI_Tool_SupportsDeferredResults) also accepts a tool result without a call. Maps to `tools`.

**Value:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1073)
