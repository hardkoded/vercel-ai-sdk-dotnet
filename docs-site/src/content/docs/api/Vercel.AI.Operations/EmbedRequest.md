---
title: "EmbedRequest"
description: "Options for EmbedAsync(EmbedRequest, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "EmbedRequest"
  hidden: true
---

<a id="Vercel_AI_Operations_EmbedRequest"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class EmbedRequest : OperationRequest
```


Options for [EmbedAsync(EmbedRequest, CancellationToken)](/api/Vercel.AI.Operations/Embed/#Vercel_AI_Operations_Embed_EmbedAsync_Vercel_AI_Operations_EmbedRequest_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OperationRequest](/api/Vercel.AI.Operations/OperationRequest/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L439)

## Properties

<a id="Vercel_AI_Operations_EmbedRequest_Dimensions_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_Dimensions"></a>

### Dimensions


```csharp
public int? Dimensions { get; set; }
```


Requested output dimensions. Must be a positive integer. Support depends on the model.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L448)

<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalOnEnd_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalOnEnd"></a>

### ExperimentalOnEnd


```csharp
public Func<EmbedEndEvent, Task>? ExperimentalOnEnd { get; set; }
```


Deprecated alias of [OnEnd](#Vercel_AI_Operations_EmbedRequest_OnEnd).

**Value:** [Func&lt;EmbedEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L460)

<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalOnStart_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalOnStart"></a>

### ExperimentalOnStart


```csharp
public Func<EmbedStartEvent, Task>? ExperimentalOnStart { get; set; }
```


Deprecated alias of [OnStart](#Vercel_AI_Operations_EmbedRequest_OnStart).

**Value:** [Func&lt;EmbedStartEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L454)

<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalTelemetry_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_ExperimentalTelemetry"></a>

### ExperimentalTelemetry


```csharp
public TelemetryOptions? ExperimentalTelemetry { get; set; }
```


Deprecated alias of [Telemetry](#Vercel_AI_Operations_EmbedRequest_Telemetry).

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L466)

<a id="Vercel_AI_Operations_EmbedRequest_Model_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_Model"></a>

### Model


```csharp
public IEmbeddingCaller? Model { get; set; }
```


Embedding model.

**Value:** [IEmbeddingCaller](/api/Vercel.AI.Operations/IEmbeddingCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L442)

<a id="Vercel_AI_Operations_EmbedRequest_OnEnd_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_OnEnd"></a>

### OnEnd


```csharp
public Func<EmbedEndEvent, Task>? OnEnd { get; set; }
```


Called after the model.

**Value:** [Func&lt;EmbedEndEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L457)

<a id="Vercel_AI_Operations_EmbedRequest_OnStart_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_OnStart"></a>

### OnStart


```csharp
public Func<EmbedStartEvent, Task>? OnStart { get; set; }
```


Called before the model.

**Value:** [Func&lt;EmbedStartEvent, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L451)

<a id="Vercel_AI_Operations_EmbedRequest_Telemetry_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_Telemetry"></a>

### Telemetry


```csharp
public TelemetryOptions? Telemetry { get; set; }
```


Telemetry integration callbacks.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L463)

<a id="Vercel_AI_Operations_EmbedRequest_Value_"></a>
<a id="Vercel_AI_Operations_EmbedRequest_Value"></a>

### Value


```csharp
public string Value { get; set; }
```


Value to embed.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Embedding.cs#L445)
