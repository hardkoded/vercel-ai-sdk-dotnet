---
title: "Batch"
description: "Batch operations. Maps to startBatch, getBatchStatus, getBatchResults, listBatches, and cancelBatch."
editUrl: false
prev: false
next: false
sidebar:
  label: "Batch"
  hidden: true
---

<a id="Vercel_AI_Operations_Batch"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public static class Batch
```


Batch operations. Maps to `startBatch`, `getBatchStatus`, `getBatchResults`, `listBatches`, and `cancelBatch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1087)

## Methods

<a id="Vercel_AI_Operations_Batch_CancelBatchAsync_"></a>
<a id="Vercel_AI_Operations_Batch_CancelBatchAsync_Vercel_AI_Operations_CancelBatchOptions_System_Threading_CancellationToken_"></a>

### CancelBatchAsync(CancelBatchOptions, CancellationToken)


```csharp
public static Task<BatchCancelResult> CancelBatchAsync(CancelBatchOptions options, CancellationToken cancellationToken = default)
```


Requests cancellation.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [CancelBatchOptions](/api/Vercel.AI.Operations/CancelBatchOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchCancelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1090)

<a id="Vercel_AI_Operations_Batch_GetAllBatchResultsAsync_"></a>
<a id="Vercel_AI_Operations_Batch_GetAllBatchResultsAsync_Vercel_AI_Operations_GetBatchResultsOptions_System_Threading_CancellationToken_"></a>

### GetAllBatchResultsAsync(GetBatchResultsOptions, CancellationToken)


```csharp
public static Task<IReadOnlyList<BatchItemResult>> GetAllBatchResultsAsync(GetBatchResultsOptions options, CancellationToken cancellationToken = default)
```


Reads every result of [GetBatchResults(GetBatchResultsOptions, CancellationToken)](#Vercel_AI_Operations_Batch_GetBatchResults_Vercel_AI_Operations_GetBatchResultsOptions_System_Threading_CancellationToken_) into a list.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GetBatchResultsOptions](/api/Vercel.AI.Operations/GetBatchResultsOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;BatchItemResult&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1421)

<a id="Vercel_AI_Operations_Batch_GetBatchResults_"></a>
<a id="Vercel_AI_Operations_Batch_GetBatchResults_Vercel_AI_Operations_GetBatchResultsOptions_System_Threading_CancellationToken_"></a>

### GetBatchResults(GetBatchResultsOptions, CancellationToken)


```csharp
public static AsyncIterableStream<BatchItemResult> GetBatchResults(GetBatchResultsOptions options, CancellationToken cancellationToken = default)
```


Opens results immediately and normalizes them as they are read. Each item is read from the provider only when
the caller asks for it. Stopping the enumeration early releases the provider response. A caller that does not
read the results calls [CancelAsync(object)](/api/Vercel.AI.Util/AsyncIterableStream-1/#Vercel_AI_Util_AsyncIterableStream_1_CancelAsync_System_Object_) to release it. While the results are
still opening, that call aborts the opening and does not wait for it. A timeout or a cancelled token releases the
response at once, also between two reads. The results can be read once. Use [GetAllBatchResultsAsync(GetBatchResultsOptions, CancellationToken)](#Vercel_AI_Operations_Batch_GetAllBatchResultsAsync_Vercel_AI_Operations_GetBatchResultsOptions_System_Threading_CancellationToken_) to read every result into a list.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GetBatchResultsOptions](/api/Vercel.AI.Operations/GetBatchResultsOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** `AsyncIterableStream&lt;BatchItemResult&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1371)

<a id="Vercel_AI_Operations_Batch_GetBatchResults__1_Vercel_AI_Operations_GetBatchResultsOptions_Vercel_AI_OutputSpec___0__System_Threading_CancellationToken_"></a>

### `GetBatchResults<TOutput>(GetBatchResultsOptions, OutputSpec<TOutput>, CancellationToken)`


```csharp
public static AsyncIterableStream<BatchItemResult<TOutput>> GetBatchResults<TOutput>(GetBatchResultsOptions options, OutputSpec<TOutput> output, CancellationToken cancellationToken = default)
```


Like [GetBatchResults(GetBatchResultsOptions, CancellationToken)](#Vercel_AI_Operations_Batch_GetBatchResults_Vercel_AI_Operations_GetBatchResultsOptions_System_Threading_CancellationToken_), but parses each text result with
`output` and exposes it as `TOutput`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GetBatchResultsOptions](/api/Vercel.AI.Operations/GetBatchResultsOptions/) |  |
| `output` | `OutputSpec&lt;TOutput&gt;` |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** `AsyncIterableStream&lt;BatchItemResult&lt;TOutput&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1388)

<a id="Vercel_AI_Operations_Batch_GetBatchStatusAsync_"></a>
<a id="Vercel_AI_Operations_Batch_GetBatchStatusAsync_Vercel_AI_Operations_GetBatchStatusOptions_System_Threading_CancellationToken_"></a>

### GetBatchStatusAsync(GetBatchStatusOptions, CancellationToken)


```csharp
public static Task<BatchStatus> GetBatchStatusAsync(GetBatchStatusOptions options, CancellationToken cancellationToken = default)
```


Reads the latest status.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GetBatchStatusOptions](/api/Vercel.AI.Operations/GetBatchStatusOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStatus&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1324)

<a id="Vercel_AI_Operations_Batch_ListBatchesAsync_"></a>
<a id="Vercel_AI_Operations_Batch_ListBatchesAsync_Vercel_AI_Operations_ListBatchesOptions_System_Threading_CancellationToken_"></a>

### ListBatchesAsync(ListBatchesOptions?, CancellationToken)


```csharp
public static Task<BatchListResult> ListBatchesAsync(ListBatchesOptions? options = null, CancellationToken cancellationToken = default)
```


Lists one page. `doListBatches` is invoked on the batch API instance.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ListBatchesOptions](/api/Vercel.AI.Operations/ListBatchesOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchListResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1124)

<a id="Vercel_AI_Operations_Batch_StartBatchAsync_"></a>
<a id="Vercel_AI_Operations_Batch_StartBatchAsync_Vercel_AI_Operations_StartBatchOptions_System_Threading_CancellationToken_"></a>

### StartBatchAsync(StartBatchOptions, CancellationToken)


```csharp
public static Task<BatchStartResult> StartBatchAsync(StartBatchOptions options, CancellationToken cancellationToken = default)
```


Validates and starts a batch.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StartBatchOptions](/api/Vercel.AI.Operations/StartBatchOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStartResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1178)
