---
title: "EmbedManyRequest"
description: "Options for EmbedManyAsync(EmbedManyRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbedManyRequest"
  hidden: true
---

<a id="Vercel_AI_Operations_EmbedManyRequest"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class EmbedManyRequest : OperationRequest
```


Options for [EmbedManyAsync(EmbedManyRequest, CancellationToken)](/api/Vercel.AI.Operations/EmbedMany/#Vercel_AI_Operations_EmbedMany_EmbedManyAsync_Vercel_AI_Operations_EmbedManyRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OperationRequest](/api/Vercel.AI.Operations/OperationRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L461)

## Properties

<a id="Vercel_AI_Operations_EmbedManyRequest_Dimensions_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


Requested output dimensions. Must be a positive integer. Support depends on the model.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L470)

<a id="Vercel_AI_Operations_EmbedManyRequest_MaxParallelCalls_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_MaxParallelCalls"></a>

### MaxParallelCalls


```csharp
public int? MaxParallelCalls { get; set; }
```


Concurrent chunks when the model supports parallel calls. Null means unlimited.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L473)

<a id="Vercel_AI_Operations_EmbedManyRequest_Model_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_Model"></a>

### Model


```csharp
public IEmbeddingCaller? Model { get; set; }
```


Embedding model.

**Value:** [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L464)

<a id="Vercel_AI_Operations_EmbedManyRequest_OnEnd_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_OnEnd"></a>

### OnEnd


```csharp
public Func<EmbedEndEvent, Task>? OnEnd { get; set; }
```


Called after every chunk returns.

**Value:** [Func&lt;EmbedEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L479)

<a id="Vercel_AI_Operations_EmbedManyRequest_OnStart_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_OnStart"></a>

### OnStart


```csharp
public Func<EmbedStartEvent, Task>? OnStart { get; set; }
```


Called before the model.

**Value:** [Func&lt;EmbedStartEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L476)

<a id="Vercel_AI_Operations_EmbedManyRequest_Telemetry_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_Telemetry"></a>

### Telemetry


```csharp
public TelemetryOptions? Telemetry { get; set; }
```


Telemetry integration callbacks.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L482)

<a id="Vercel_AI_Operations_EmbedManyRequest_Values_"></a>
<a id="Vercel_AI_Operations_EmbedManyRequest_Values"></a>

### Values


```csharp
public IReadOnlyList<string> Values { get; set; }
```


Values to embed.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L467)
