---
title: "ListBatchesOptions"
description: "Options for ListBatchesAsync(ListBatchesOptions, CancellationToken). Upstream ListBatchesOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ListBatchesOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_ListBatchesOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class ListBatchesOptions : BatchCallOptions
```


Options for [ListBatchesAsync(ListBatchesOptions, CancellationToken)](/api/Vercel.AI.Operations/Batch/#Vercel_AI_Operations_Batch_ListBatchesAsync_Vercel_AI_Operations_ListBatchesOptions_System_Threading_CancellationToken_). Upstream `ListBatchesOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchCallOptions](/api/Vercel.AI.Operations/BatchCallOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1032)

## Properties

<a id="Vercel_AI_Operations_ListBatchesOptions_Cursor_"></a>
<a id="Vercel_AI_Operations_ListBatchesOptions_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


Page cursor.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1044)

<a id="Vercel_AI_Operations_ListBatchesOptions_Limit_"></a>
<a id="Vercel_AI_Operations_ListBatchesOptions_Limit"></a>

### Limit


```csharp
public int? Limit { get; set; }
```


Page size.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1041)

<a id="Vercel_AI_Operations_ListBatchesOptions_MaxRetries_"></a>
<a id="Vercel_AI_Operations_ListBatchesOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum retries after the first attempt. Default is 2.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1047)

<a id="Vercel_AI_Operations_ListBatchesOptions_Provider_"></a>
<a id="Vercel_AI_Operations_ListBatchesOptions_Provider"></a>

### Provider


```csharp
public ApiOrProvider<IBatchApi, IBatchProvider>? Provider { get; set; }
```


Batch API or a provider that exposes one. Null uses [Default](/api/Vercel.AI.Operations/BatchModels/#Vercel_AI_Operations_BatchModels_Default).

**Value:** `ApiOrProvider&lt;IBatchApi, IBatchProvider&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1035)

<a id="Vercel_AI_Operations_ListBatchesOptions_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_ListBatchesOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider-specific options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1038)
