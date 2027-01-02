---
title: "OpenAIBatchApi"
description: "OpenAI Batch API. Starts, reads, cancels, and lists Responses batches, and downloads their results."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIBatchApi"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIBatchApi"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIBatchApi : BatchResultsApiBase, IBatchApi
```


OpenAI Batch API. Starts, reads, cancels, and lists Responses batches, and downloads their results.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchResultsApiBase](/api/Vercel.AI.ProviderUtils/BatchResultsApiBase/)

**Implements:** [IBatchApi](/api/Vercel.AI.Operations/IBatchApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L18)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_CanCancel_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_CanCancel"></a>

### CanCancel


```csharp
public override bool CanCancel { get; }
```


True when cancellation is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L48)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_CanList_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_CanList"></a>

### CanList


```csharp
public override bool CanList { get; }
```


True when listing is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L51)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_Provider_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_Provider"></a>

### Provider


```csharp
public override string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L45)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_SupportedUrls_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_SupportedUrls"></a>

### SupportedUrls


```csharp
public override IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


Supported URL patterns (regular expression text) by media type for requests in this batch API.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L41)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoCancelAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoCancelAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoCancelAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchCancelResult> DoCancelAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Cancels a batch.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchCancelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L257)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoGetResultsAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoGetResultsAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoGetResultsAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<IAsyncEnumerable<BatchItem>> DoGetResultsAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Opens the result stream. Errors found while opening, such as a batch that is not complete, throw from the task.
Errors found while reading, such as a malformed row, throw from the stream.
Results that are cancelled before the first read get one enumerator that is disposed without being moved. A
sequence that already holds a resource, such as an HTTP response, releases it in that disposal. A C# iterator
does not: disposing one that never started runs none of its code.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IAsyncEnumerable&lt;BatchItem&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L347)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoGetStatusAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoGetStatusAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoGetStatusAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchStatus> DoGetStatusAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Reads status.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStatus&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L245)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoListAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoListAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoListAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchListResult> DoListAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Lists batches. The implementation is invoked on this instance.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchListResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L274)

<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoStartAsync_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchApi_DoStartAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoStartAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchStartResult> DoStartAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Uploads the requests as a JSONL input file, then creates a `/v1/responses` batch with a 24-hour completion window.
Every request must be a text request for the same model. `providerOptions.openai.inputFileExpiresAfter` sets the
input file TTL in seconds (3600 to 2592000, default 48 hours).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStartResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchApi.cs#L58)
