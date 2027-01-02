---
title: "BatchCallOptions"
description: "Options every batch call takes. Maps to BatchCallOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "BatchCallOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_BatchCallOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public abstract class BatchCallOptions
```


Options every batch call takes. Maps to `BatchCallOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [CancelBatchOptions](/api/Vercel.AI.Operations/CancelBatchOptions/), [GetBatchStatusOptions](/api/Vercel.AI.Operations/GetBatchStatusOptions/), [ListBatchesOptions](/api/Vercel.AI.Operations/ListBatchesOptions/), [StartBatchOptions](/api/Vercel.AI.Operations/StartBatchOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L972)

## Properties

<a id="Vercel_AI_Operations_BatchCallOptions_AbortReason_"></a>
<a id="Vercel_AI_Operations_BatchCallOptions_AbortReason"></a>

### AbortReason


```csharp
public Exception? AbortReason { get; set; }
```


Exception thrown when [CancellationToken](#Vercel_AI_Operations_BatchCallOptions_CancellationToken) is already cancelled.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L983)

<a id="Vercel_AI_Operations_BatchCallOptions_CancellationToken_"></a>
<a id="Vercel_AI_Operations_BatchCallOptions_CancellationToken"></a>

### CancellationToken


```csharp
public CancellationToken CancellationToken { get; set; }
```


Cancels the call.

**Value:** [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L980)

<a id="Vercel_AI_Operations_BatchCallOptions_Headers_"></a>
<a id="Vercel_AI_Operations_BatchCallOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; set; }
```


Extra HTTP headers.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L986)

<a id="Vercel_AI_Operations_BatchCallOptions_TimeoutMs_"></a>
<a id="Vercel_AI_Operations_BatchCallOptions_TimeoutMs"></a>

### TimeoutMs


```csharp
public int? TimeoutMs { get; set; }
```


Total timeout in milliseconds.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L977)
