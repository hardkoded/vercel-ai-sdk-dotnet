---
title: "GetBatchStatusOptions"
description: "Options for GetBatchStatusAsync(GetBatchStatusOptions, CancellationToken). Upstream GetBatchStatusOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GetBatchStatusOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_GetBatchStatusOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public class GetBatchStatusOptions : BatchCallOptions
```


Options for [GetBatchStatusAsync(GetBatchStatusOptions, CancellationToken)](/api/Vercel.AI.Operations/Batch/#Vercel_AI_Operations_Batch_GetBatchStatusAsync_Vercel_AI_Operations_GetBatchStatusOptions_System_Threading_CancellationToken_). Upstream `GetBatchStatusOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchCallOptions](/api/Vercel.AI.Operations/BatchCallOptions/)

**Derived:** [GetBatchResultsOptions](/api/Vercel.AI.Operations/GetBatchResultsOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1052)

## Properties

<a id="Vercel_AI_Operations_GetBatchStatusOptions_Batch_"></a>
<a id="Vercel_AI_Operations_GetBatchStatusOptions_Batch"></a>

### Batch


```csharp
public BatchReference? Batch { get; set; }
```


Batch reference.

**Value:** [BatchReference](/api/Vercel.AI.Operations/BatchReference/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1058)

<a id="Vercel_AI_Operations_GetBatchStatusOptions_MaxRetries_"></a>
<a id="Vercel_AI_Operations_GetBatchStatusOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum retries after the first attempt. Default is 2.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1064)

<a id="Vercel_AI_Operations_GetBatchStatusOptions_Provider_"></a>
<a id="Vercel_AI_Operations_GetBatchStatusOptions_Provider"></a>

### Provider


```csharp
public ApiOrProvider<IBatchApi, IBatchProvider>? Provider { get; set; }
```


Batch API or a provider that exposes one. Null uses [Default](/api/Vercel.AI.Operations/BatchModels/#Vercel_AI_Operations_BatchModels_Default).

**Value:** `ApiOrProvider&lt;IBatchApi, IBatchProvider&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1055)

<a id="Vercel_AI_Operations_GetBatchStatusOptions_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_GetBatchStatusOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider-specific options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1061)
