---
title: "LegacyOpenTelemetry"
description: "Telemetry integration that records the ai.* attribute spans of the previous AI SDK telemetry on an ActivitySource. Maps to LegacyOpenTelemetry in packages/ot..."
editUrl: false
prev: false
next: false
sidebar:
  label: "LegacyOpenTelemetry"
  hidden: true
---

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry"></a>

Namespace: [Vercel.AI.OpenTelemetry](/api/Vercel.AI.OpenTelemetry/)


```csharp
public class LegacyOpenTelemetry : ITelemetry
```


Telemetry integration that records the `ai.*` attribute spans of the previous AI SDK telemetry on an
[ActivitySource](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitysource). Maps to `LegacyOpenTelemetry` in `packages/otel/src/legacy-open-telemetry.ts`. Pass it in
[Integrations](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_Integrations) or register it with [RegisterTelemetry(params ITelemetry\[\])](/api/Vercel.AI/TelemetryRegistry/#Vercel_AI_TelemetryRegistry_RegisterTelemetry_Vercel_AI_ITelemetry___).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ITelemetry](/api/Vercel.AI/ITelemetry/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L30)

## Constructors

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry__ctor_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry__ctor_Vercel_AI_OpenTelemetry_LegacyOpenTelemetryOptions_"></a>

### LegacyOpenTelemetry(LegacyOpenTelemetryOptions?)


```csharp
public LegacyOpenTelemetry(LegacyOpenTelemetryOptions? options = null)
```


Creates the integration.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LegacyOpenTelemetryOptions](/api/Vercel.AI.OpenTelemetry/LegacyOpenTelemetryOptions/) | Options. Null uses the defaults. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L58)

## Properties

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExecuteLanguageModelCall_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExecuteLanguageModelCall"></a>

### ExecuteLanguageModelCall


```csharp
public IExecuteLanguageModelCall? ExecuteLanguageModelCall { get; }
```


Runs the provider call of a model call in an integration-specific context, so auto-instrumented provider requests can be
associated with the model work. Maps to `executeLanguageModelCall`.

**Value:** [IExecuteLanguageModelCall](/api/Vercel.AI/IExecuteLanguageModelCall/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L367)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExecuteTool_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExecuteTool"></a>

### ExecuteTool


```csharp
public IExecuteTool? ExecuteTool { get; }
```


Runs the `execute` function of a tool in an integration-specific context, so nested calls become children of the tool
span. Maps to `executeTool`.

**Value:** [IExecuteTool](/api/Vercel.AI/IExecuteTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L370)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExperimentalDurable_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_ExperimentalDurable"></a>

### ExperimentalDurable


```csharp
public IDurableTelemetry? ExperimentalDurable { get; }
```


Captures a serializable tracing identity before the model calls of a durable run. Return `null` to preserve live per-model
operations when the integration cannot reconstruct a run span across processes. Integrations without this hook receive the recorded
lifecycle after completion. Maps to `experimental_durable`.

**Value:** [IDurableTelemetry](/api/Vercel.AI/IDurableTelemetry/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L64)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnAbort_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnAbort"></a>

### OnAbort


```csharp
public Func<StreamAbortContext, CancellationToken, Task>? OnAbort { get; }
```


Called when a streamed generation is aborted before it completes. Maps to `onAbort`.

**Value:** [Func&lt;StreamAbortContext, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L295)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecideEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecideEnd"></a>

### OnDecideEnd


```csharp
public virtual Func<DecideEvent, CancellationToken, Task>? OnDecideEnd { get; }
```


Called when an experimental decision completes. Maps to `experimental_onDecideEnd`.

**Value:** [Func&lt;DecideEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L342)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecideStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecideStart"></a>

### OnDecideStart


```csharp
public virtual Func<DecideEvent, CancellationToken, Task>? OnDecideStart { get; }
```


Called when an experimental decision begins. Maps to `experimental_onDecideStart`.

**Value:** [Func&lt;DecideEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L318)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecisionModelCallEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecisionModelCallEnd"></a>

### OnDecisionModelCallEnd


```csharp
public virtual Func<DecisionModelEvent, CancellationToken, Task>? OnDecisionModelCallEnd { get; }
```


Called after the decision model response has been validated. Maps to `experimental_onDecisionModelCallEnd`.

**Value:** [Func&lt;DecisionModelEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L334)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecisionModelCallStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnDecisionModelCallStart"></a>

### OnDecisionModelCallStart


```csharp
public virtual Func<DecisionModelEvent, CancellationToken, Task>? OnDecisionModelCallStart { get; }
```


Called before the decision model call begins. Maps to `experimental_onDecisionModelCallStart`.

**Value:** [Func&lt;DecisionModelEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L326)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEmbedEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEmbedEnd"></a>

### OnEmbedEnd


```csharp
public Func<EmbeddingModelCallEndEvent, CancellationToken, Task>? OnEmbedEnd { get; }
```


Called after each `doEmbed` call of `embed` and `embedMany`. Maps to `onEmbedEnd`.

**Value:** [Func&lt;EmbeddingModelCallEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L271)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEmbedStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEmbedStart"></a>

### OnEmbedStart


```csharp
public Func<EmbeddingModelCallStartEvent, CancellationToken, Task>? OnEmbedStart { get; }
```


Called before each `doEmbed` call of `embed` and `embedMany`. Maps to `onEmbedStart`.

**Value:** [Func&lt;EmbeddingModelCallStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L263)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnEnd"></a>

### OnEnd


```csharp
public Func<IOperationEndEvent, CancellationToken, Task>? OnEnd { get; }
```


Called when an operation completes. Maps to `onEnd`. Receives a [GenerateTextEndEvent](/api/Vercel.AI/GenerateTextEndEvent/), a [GenerateObjectEndEvent&lt;T&gt;](/api/Vercel.AI.GenerateObject/GenerateObjectEndEvent-1/),
an [EmbedEndEvent](/api/Vercel.AI.Operations/EmbedEndEvent/), a [RerankEndEvent](/api/Vercel.AI.Operations/RerankEndEvent/), a [GenerateSpeechEndEvent](/api/Vercel.AI.Operations/GenerateSpeechEndEvent/) or a [TranscriptionEndEvent](/api/Vercel.AI.Operations/TranscriptionEndEvent/).

**Value:** [Func&lt;IOperationEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L213)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnError_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnError"></a>

### OnError


```csharp
public Func<TelemetryErrorEvent, CancellationToken, Task>? OnError { get; }
```


Called when an unrecoverable error occurs during the generation. Maps to `onError`.

**Value:** [Func&lt;TelemetryErrorEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L303)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractEnd"></a>

### OnExtractEnd


```csharp
public Func<ExtractEndEvent, CancellationToken, Task>? OnExtractEnd { get; }
```


Called when an experimental extraction completes. Maps to `experimental_onExtractEnd`.

**Value:** [Func&lt;ExtractEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L364)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractStart"></a>

### OnExtractStart


```csharp
public Func<ExtractStartEvent, CancellationToken, Task>? OnExtractStart { get; }
```


Called when an experimental extraction begins. Maps to `experimental_onExtractStart`.

**Value:** [Func&lt;ExtractStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L350)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractionModelCallEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractionModelCallEnd"></a>

### OnExtractionModelCallEnd


```csharp
public Func<ExtractionModelCallEndEvent, CancellationToken, Task>? OnExtractionModelCallEnd { get; }
```


Called after the extraction model response has been validated. Maps to `experimental_onExtractionModelCallEnd`.

**Value:** [Func&lt;ExtractionModelCallEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L360)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractionModelCallStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnExtractionModelCallStart"></a>

### OnExtractionModelCallStart


```csharp
public Func<ExtractionModelCallStartEvent, CancellationToken, Task>? OnExtractionModelCallStart { get; }
```


Called before the extraction model call begins. Maps to `experimental_onExtractionModelCallStart`.

**Value:** [Func&lt;ExtractionModelCallStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L353)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnLanguageModelCallEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnLanguageModelCallEnd"></a>

### OnLanguageModelCallEnd


```csharp
public Func<LanguageModelCallEndEvent, CancellationToken, Task>? OnLanguageModelCallEnd { get; }
```


Called after each provider model call returns, before tools run. Maps to `onLanguageModelCallEnd`.

**Value:** [Func&lt;LanguageModelCallEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L315)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnLanguageModelCallStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnLanguageModelCallStart"></a>

### OnLanguageModelCallStart


```csharp
public Func<LanguageModelCallStartEvent, CancellationToken, Task>? OnLanguageModelCallStart { get; }
```


Called before each provider model call. Maps to `onLanguageModelCallStart`.

**Value:** [Func&lt;LanguageModelCallStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L311)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnObjectStepEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnObjectStepEnd"></a>

### OnObjectStepEnd


```csharp
public Func<GenerateObjectStepEndEvent, CancellationToken, Task>? OnObjectStepEnd { get; }
```


Called after the model call of `generateObject` and `streamObject`. Maps to `onObjectStepEnd`.

**Value:** [Func&lt;GenerateObjectStepEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L165)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnObjectStepStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnObjectStepStart"></a>

### OnObjectStepStart


```csharp
public Func<GenerateObjectStepStartEvent, CancellationToken, Task>? OnObjectStepStart { get; }
```


Called before the model call of `generateObject` and `streamObject`. Maps to `onObjectStepStart`.

**Value:** [Func&lt;GenerateObjectStepStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L157)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnRerankEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnRerankEnd"></a>

### OnRerankEnd


```csharp
public Func<RerankingModelCallEndEvent, CancellationToken, Task>? OnRerankEnd { get; }
```


Called after the `doRerank` call of `rerank`. Maps to `onRerankEnd`.

**Value:** [Func&lt;RerankingModelCallEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L287)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnRerankStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnRerankStart"></a>

### OnRerankStart


```csharp
public Func<RerankingModelCallStartEvent, CancellationToken, Task>? OnRerankStart { get; }
```


Called before the `doRerank` call of `rerank`. Maps to `onRerankStart`.

**Value:** [Func&lt;RerankingModelCallStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L279)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStart"></a>

### OnStart


```csharp
public Func<IOperationStartEvent, CancellationToken, Task>? OnStart { get; }
```


Called when an operation begins, before any model call. Maps to `onStart`. Receives a [GenerateTextStartEvent](/api/Vercel.AI/GenerateTextStartEvent/), a [GenerateObjectStartEvent](/api/Vercel.AI.GenerateObject/GenerateObjectStartEvent/), an [EmbedStartEvent](/api/Vercel.AI.Operations/EmbedStartEvent/), a [RerankStartEvent](/api/Vercel.AI.Operations/RerankStartEvent/), a [GenerateSpeechStartEvent](/api/Vercel.AI.Operations/GenerateSpeechStartEvent/) or a [TranscriptionStartEvent](/api/Vercel.AI.Operations/TranscriptionStartEvent/).

**Value:** [Func&lt;IOperationStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L67)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepEnd"></a>

### OnStepEnd


```csharp
public Func<StepResult, CancellationToken, Task>? OnStepEnd { get; }
```


Called when a step completes. Maps to `onStepEnd`.

**Value:** [Func&lt;StepResult, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L197)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepError_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepError"></a>

### OnStepError


```csharp
public Func<GenerateTextStepErrorEvent, CancellationToken, Task>? OnStepError { get; }
```


Called when a step ends with an error before it produces a step result. Maps to `onStepError`.

**Value:** [Func&lt;GenerateTextStepErrorEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L205)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStepStart"></a>

### OnStepStart


```csharp
public Func<GenerateTextStepStartEvent, CancellationToken, Task>? OnStepStart { get; }
```


Called when a step begins, before the provider is called. Maps to `onStepStart`.

**Value:** [Func&lt;GenerateTextStepStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L173)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStreamTranscriptionEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStreamTranscriptionEnd"></a>

### OnStreamTranscriptionEnd


```csharp
public Func<StreamTranscriptionEndEvent, CancellationToken, Task>? OnStreamTranscriptionEnd { get; }
```


Called when a stream transcription completes. Maps to `experimental_onStreamTranscriptionEnd`.

**Value:** [Func&lt;StreamTranscriptionEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L141)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStreamTranscriptionStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnStreamTranscriptionStart"></a>

### OnStreamTranscriptionStart


```csharp
public Func<StreamTranscriptionStartEvent, CancellationToken, Task>? OnStreamTranscriptionStart { get; }
```


Called when a stream transcription begins. Maps to `experimental_onStreamTranscriptionStart`.

**Value:** [Func&lt;StreamTranscriptionStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L118)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnToolExecutionEnd_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnToolExecutionEnd"></a>

### OnToolExecutionEnd


```csharp
public Func<ToolExecutionEndEvent, CancellationToken, Task>? OnToolExecutionEnd { get; }
```


Called when a tool execution completes, with a result or an error. Maps to `onToolExecutionEnd`.

**Value:** [Func&lt;ToolExecutionEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L189)

<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnToolExecutionStart_"></a>
<a id="Vercel_AI_OpenTelemetry_LegacyOpenTelemetry_OnToolExecutionStart"></a>

### OnToolExecutionStart


```csharp
public Func<ToolExecutionStartEvent, CancellationToken, Task>? OnToolExecutionStart { get; }
```


Called when a tool execution begins, before the tool runs. Maps to `onToolExecutionStart`.

**Value:** [Func&lt;ToolExecutionStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenTelemetry/LegacyOpenTelemetry.cs#L181)
