---
title: "CancelBatchOptions"
description: "Options for CancelBatchAsync(CancelBatchOptions, CancellationToken). Upstream CancelBatchOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "CancelBatchOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_CancelBatchOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class CancelBatchOptions : BatchCallOptions
```


Options for [CancelBatchAsync(CancelBatchOptions, CancellationToken)](/api/Vercel.AI.Operations/Batch/#Vercel_AI_Operations_Batch_CancelBatchAsync_Vercel_AI_Operations_CancelBatchOptions_System_Threading_CancellationToken_). Upstream `CancelBatchOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchCallOptions](/api/Vercel.AI.Operations/BatchCallOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1019)

## Properties

<a id="Vercel_AI_Operations_CancelBatchOptions_Batch_"></a>
<a id="Vercel_AI_Operations_CancelBatchOptions_Batch"></a>

### Batch


```csharp
public BatchReference? Batch { get; set; }
```


Batch to cancel.

**Value:** [BatchReference](/api/Vercel.AI.Operations/BatchReference/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1025)

<a id="Vercel_AI_Operations_CancelBatchOptions_Provider_"></a>
<a id="Vercel_AI_Operations_CancelBatchOptions_Provider"></a>

### Provider


```csharp
public ApiOrProvider<IBatchApi, IBatchProvider>? Provider { get; set; }
```


Batch API or a provider that exposes one. Null uses [Default](/api/Vercel.AI.Operations/BatchModels/#Vercel_AI_Operations_BatchModels_Default).

**Value:** `ApiOrProvider&lt;IBatchApi, IBatchProvider&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1022)

<a id="Vercel_AI_Operations_CancelBatchOptions_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_CancelBatchOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider-specific options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1028)
