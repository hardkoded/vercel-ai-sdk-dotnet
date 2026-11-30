---
title: "GatewayBatchApi"
description: "AI Gateway batch API. Downloads the JSONL results of a batch."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayBatchApi"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayBatchApi"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayBatchApi : BatchResultsApiBase, IBatchApi
```


AI Gateway batch API. Downloads the JSONL results of a batch.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchResultsApiBase](/api/Vercel.AI.ProviderUtils/BatchResultsApiBase/)

**Implements:** [IBatchApi](/api/Vercel.AI.Operations/IBatchApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayBatchApi_CanCancel_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_CanCancel"></a>

### CanCancel


```csharp
public override bool CanCancel { get; }
```


True when cancellation is implemented.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L31)

<a id="Vercel_AI_Gateway_GatewayBatchApi_Provider_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_Provider"></a>

### Provider


```csharp
public override string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L24)

<a id="Vercel_AI_Gateway_GatewayBatchApi_SupportedUrls_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_SupportedUrls"></a>

### SupportedUrls


```csharp
public override IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


Supported URL patterns (regular expression text) by media type for requests in this batch API.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L27)

## Methods

<a id="Vercel_AI_Gateway_GatewayBatchApi_DoCancelAsync_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_DoCancelAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoCancelAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchCancelResult> DoCancelAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Requests cancellation; status and partial results remain separate reads. Maps to `doCancelBatch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchCancelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L160)

<a id="Vercel_AI_Gateway_GatewayBatchApi_DoGetResultsAsync_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_DoGetResultsAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoGetResultsAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<IAsyncEnumerable<BatchItem>> DoGetResultsAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Streams the per-request results of a terminal Gateway batch job (`POST {baseURL}/batch/results`, `application/x-ndjson`).
The route responds 400 while the batch is non-terminal. Maps to `doGetBatchResults`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IAsyncEnumerable&lt;BatchItem&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L197)

<a id="Vercel_AI_Gateway_GatewayBatchApi_DoGetStatusAsync_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_DoGetStatusAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoGetStatusAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchStatus> DoGetStatusAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Retrieves the lifecycle status of a Gateway batch job (`POST {baseURL}/batch/status`). Maps to `doGetBatchStatus`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStatus&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L134)

<a id="Vercel_AI_Gateway_GatewayBatchApi_DoStartAsync_"></a>
<a id="Vercel_AI_Gateway_GatewayBatchApi_DoStartAsync_Vercel_AI_Operations_BatchOperationCall_System_Threading_CancellationToken_"></a>

### DoStartAsync(BatchOperationCall, CancellationToken)


```csharp
public override Task<BatchStartResult> DoStartAsync(BatchOperationCall call, CancellationToken cancellationToken)
```


Starts a durable batch of text-generation requests through the Gateway's async batch surface
(`POST {baseURL}/batch/start`). Maps to `doStartBatch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [BatchOperationCall](/api/Vercel.AI.Operations/BatchOperationCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;BatchStartResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBatchApi.cs#L37)
