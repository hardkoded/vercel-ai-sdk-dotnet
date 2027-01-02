---
title: "StartBatchOptions"
description: "Options for StartBatchAsync(StartBatchOptions, CancellationToken). Upstream StartBatchOptions. Starting a batch never retries, so there is no MaxRetries."
editUrl: false
prev: false
next: false
sidebar:
  label: "StartBatchOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_StartBatchOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class StartBatchOptions : BatchCallOptions
```


Options for [StartBatchAsync(StartBatchOptions, CancellationToken)](/api/Vercel.AI.Operations/Batch/#Vercel_AI_Operations_Batch_StartBatchAsync_Vercel_AI_Operations_StartBatchOptions_System_Threading_CancellationToken_). Upstream `StartBatchOptions`. Starting a batch never retries,
so there is no `MaxRetries`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [BatchCallOptions](/api/Vercel.AI.Operations/BatchCallOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L994)

## Properties

<a id="Vercel_AI_Operations_StartBatchOptions_Output_"></a>
<a id="Vercel_AI_Operations_StartBatchOptions_Output"></a>

### Output


```csharp
public OutputSpec? Output { get; set; }
```


Specification for structured data in the text responses. Its response format is sent with every text request
in the batch; image requests ignore it. Pass the same value to `GetBatchResults` to parse and
validate each result.

**Value:** [OutputSpec](/api/Vercel.AI/OutputSpec/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1010)

<a id="Vercel_AI_Operations_StartBatchOptions_Provider_"></a>
<a id="Vercel_AI_Operations_StartBatchOptions_Provider"></a>

### Provider


```csharp
public ApiOrProvider<IBatchApi, IBatchProvider>? Provider { get; set; }
```


Batch API or a provider that exposes one. Null uses [Default](/api/Vercel.AI.Operations/BatchModels/#Vercel_AI_Operations_BatchModels_Default).

**Value:** `ApiOrProvider&lt;IBatchApi, IBatchProvider&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L997)

<a id="Vercel_AI_Operations_StartBatchOptions_ProviderOptions_"></a>
<a id="Vercel_AI_Operations_StartBatchOptions_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider-specific options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1003)

<a id="Vercel_AI_Operations_StartBatchOptions_Requests_"></a>
<a id="Vercel_AI_Operations_StartBatchOptions_Requests"></a>

### Requests


```csharp
public IReadOnlyList<BatchRequest>? Requests { get; set; }
```


Requests to start.

**Value:** [IReadOnlyList&lt;BatchRequest&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1000)

<a id="Vercel_AI_Operations_StartBatchOptions_WebhookUrl_"></a>
<a id="Vercel_AI_Operations_StartBatchOptions_WebhookUrl"></a>

### WebhookUrl


```csharp
public string? WebhookUrl { get; set; }
```


URL the provider notifies when the batch reaches a terminal state.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L1013)
