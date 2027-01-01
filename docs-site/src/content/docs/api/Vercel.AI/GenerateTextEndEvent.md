---
title: "GenerateTextEndEvent"
description: "The event of a finished generateText or streamText call. Maps to GenerateTextEndEvent and StreamTextEndEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateTextEndEvent"
  hidden: true
---

<a id="Vercel_AI_GenerateTextEndEvent"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class GenerateTextEndEvent : IOperationEndEvent
```


The event of a finished `generateText` or `streamText` call. Maps to `GenerateTextEndEvent` and
`StreamTextEndEvent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IOperationEndEvent](/api/Vercel.AI/IOperationEndEvent/)

[OnEnd](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_OnEnd) and the `OnEnd` callback of a telemetry integration receive it. It holds the
values of the result of the call, except that [Reasoning](#Vercel_AI_GenerateTextEndEvent_Reasoning) holds model message parts.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L19)

## Constructors

<a id="Vercel_AI_GenerateTextEndEvent__ctor_"></a>
<a id="Vercel_AI_GenerateTextEndEvent__ctor_Vercel_AI_GenerateTextResult_"></a>

### GenerateTextEndEvent(GenerateTextResult)


```csharp
public GenerateTextEndEvent(GenerateTextResult result)
```


Creates the event of a finished call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `result` | [GenerateTextResult](/api/Vercel.AI/GenerateTextResult/) | The result of the call. Its [Output](/api/Vercel.AI/GenerateTextResult/#Vercel_AI_GenerateTextResult_Output) is not copied. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L25)

## Properties

<a id="Vercel_AI_GenerateTextEndEvent_AiVersion_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_AiVersion"></a>

### AiVersion


```csharp
public string? AiVersion { get; init; }
```


The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to `aiVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L134)

<a id="Vercel_AI_GenerateTextEndEvent_CallId_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_CallId"></a>

### CallId


```csharp
public string CallId { get; }
```


Unique identifier of this generation call. Maps to `callId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L31)

<a id="Vercel_AI_GenerateTextEndEvent_Content_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Content"></a>

### Content


```csharp
public IReadOnlyList<GeneratedContent> Content { get; }
```


Content from every step. Maps to `content`.

**Value:** [IReadOnlyList&lt;GeneratedContent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L46)

<a id="Vercel_AI_GenerateTextEndEvent_DynamicToolCalls_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_DynamicToolCalls"></a>

### DynamicToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> DynamicToolCalls { get; }
```


Dynamic tool calls from every step. Maps to `dynamicToolCalls`.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L73)

<a id="Vercel_AI_GenerateTextEndEvent_DynamicToolResults_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_DynamicToolResults"></a>

### DynamicToolResults


```csharp
public IReadOnlyList<ExecutedTool> DynamicToolResults { get; }
```


Dynamic tool results from every step. Maps to `dynamicToolResults`.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L82)

<a id="Vercel_AI_GenerateTextEndEvent_Files_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Files"></a>

### Files


```csharp
public IReadOnlyList<GeneratedFile> Files { get; }
```


Files from every step. Maps to `files`.

**Value:** [IReadOnlyList&lt;GeneratedFile&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L61)

<a id="Vercel_AI_GenerateTextEndEvent_FinalStep_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_FinalStep"></a>

### FinalStep


```csharp
public StepResult FinalStep { get; }
```


The final step. Maps to `finalStep`.

**Value:** [StepResult](/api/Vercel.AI/StepResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L115)

<a id="Vercel_AI_GenerateTextEndEvent_FinishReason_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_FinishReason"></a>

### FinishReason


```csharp
public FinishReason FinishReason { get; }
```


Finish reason of the final step. Maps to `finishReason`.

**Value:** [FinishReason](/api/Vercel.AI.Provider/FinishReason/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L85)

<a id="Vercel_AI_GenerateTextEndEvent_FunctionId_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_FunctionId"></a>

### FunctionId


```csharp
public string? FunctionId { get; init; }
```


The [FunctionId](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_FunctionId) of the call. Set only on events sent to telemetry integrations. Maps to `functionId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L131)

<a id="Vercel_AI_GenerateTextEndEvent_Model_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Model"></a>

### Model


```csharp
public StepModel Model { get; }
```


Information about the model that produced the final step. Maps to `model`.

**Value:** [StepModel](/api/Vercel.AI/StepModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L37)

<a id="Vercel_AI_GenerateTextEndEvent_Output_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Output"></a>

### Output


```csharp
public JsonElement? Output { get; init; }
```


The parsed output of a `streamText` call with an output setting, when parsing succeeded. It is
&lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; on the event of `generateText` and on the event that telemetry integrations receive.
Maps to `output` of `StreamTextEndEvent`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L122)

<a id="Vercel_AI_GenerateTextEndEvent_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata of the final step. Deprecated upstream: use `FinalStep.ProviderMetadata`. Maps to `providerMetadata`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L106)

<a id="Vercel_AI_GenerateTextEndEvent_RawFinishReason_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_RawFinishReason"></a>

### RawFinishReason


```csharp
public string? RawFinishReason { get; }
```


The finish reason of the final step, as the provider reported it. Maps to `rawFinishReason`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L88)

<a id="Vercel_AI_GenerateTextEndEvent_Reasoning_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Reasoning"></a>

### Reasoning


```csharp
public IReadOnlyList<AssistantContentPart> Reasoning { get; }
```


The reasoning of the final step, as model message parts: see [Reasoning](/api/Vercel.AI/StepResult/#Vercel_AI_StepResult_Reasoning). The result of the call
holds the same reasoning as content parts. Deprecated upstream: use `FinalStep.Reasoning`. Maps to `reasoning`.

**Value:** [IReadOnlyList&lt;AssistantContentPart&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L55)

<a id="Vercel_AI_GenerateTextEndEvent_ReasoningText_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ReasoningText"></a>

### ReasoningText


```csharp
public string? ReasoningText { get; }
```


Reasoning text of the final step. Deprecated upstream: use `FinalStep.ReasoningText`. Maps to `reasoningText`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L58)

<a id="Vercel_AI_GenerateTextEndEvent_RecordInputs_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_RecordInputs"></a>

### RecordInputs


```csharp
public bool? RecordInputs { get; init; }
```


Whether input recording was enabled for the call, as [RecordInputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordInputs) set it. Set only on events sent to telemetry integrations. Maps to `recordInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L125)

<a id="Vercel_AI_GenerateTextEndEvent_RecordOutputs_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_RecordOutputs"></a>

### RecordOutputs


```csharp
public bool? RecordOutputs { get; init; }
```


Whether output recording was enabled for the call, as [RecordOutputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordOutputs) set it. Set only on events sent to telemetry integrations. Maps to `recordOutputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L128)

<a id="Vercel_AI_GenerateTextEndEvent_Request_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Request"></a>

### Request


```csharp
public LanguageModelRequestMetadata Request { get; }
```


Request information of the final step. Deprecated upstream: use `FinalStep.Request`. Maps to `request`.

**Value:** [LanguageModelRequestMetadata](/api/Vercel.AI/LanguageModelRequestMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L100)

<a id="Vercel_AI_GenerateTextEndEvent_Response_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Response"></a>

### Response


```csharp
public StepResponse Response { get; }
```


Response information of the final step. Deprecated upstream: use `FinalStep.Response`. Maps to `response`.

**Value:** [StepResponse](/api/Vercel.AI/StepResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L103)

<a id="Vercel_AI_GenerateTextEndEvent_ResponseMessages_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ResponseMessages"></a>

### ResponseMessages


```csharp
public IReadOnlyList<ModelMessage> ResponseMessages { get; }
```


The messages the call added to the conversation. Maps to `responseMessages`.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L109)

<a id="Vercel_AI_GenerateTextEndEvent_RuntimeContext_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_RuntimeContext"></a>

### RuntimeContext


```csharp
public IReadOnlyDictionary<string, object?> RuntimeContext { get; }
```


Runtime context from the final step. Deprecated upstream: use `FinalStep.RuntimeContext`. Maps to `runtimeContext`.

**Value:** [IReadOnlyDictionary&lt;string, object&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L43)

<a id="Vercel_AI_GenerateTextEndEvent_Sources_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Sources"></a>

### Sources


```csharp
public IReadOnlyList<Source> Sources { get; }
```


Sources from every step. Maps to `sources`.

**Value:** [IReadOnlyList&lt;Source&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L64)

<a id="Vercel_AI_GenerateTextEndEvent_StaticToolCalls_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_StaticToolCalls"></a>

### StaticToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> StaticToolCalls { get; }
```


Static tool calls from every step. Maps to `staticToolCalls`.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L70)

<a id="Vercel_AI_GenerateTextEndEvent_StaticToolResults_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_StaticToolResults"></a>

### StaticToolResults


```csharp
public IReadOnlyList<ExecutedTool> StaticToolResults { get; }
```


Static tool results from every step. Maps to `staticToolResults`.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L79)

<a id="Vercel_AI_GenerateTextEndEvent_StepNumber_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_StepNumber"></a>

### StepNumber


```csharp
public int StepNumber { get; }
```


Zero-based index of the final step. Maps to `stepNumber`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L34)

<a id="Vercel_AI_GenerateTextEndEvent_Steps_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Steps"></a>

### Steps


```csharp
public IReadOnlyList<StepResult> Steps { get; }
```


Every step. Maps to `steps`.

**Value:** [IReadOnlyList&lt;StepResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L112)

<a id="Vercel_AI_GenerateTextEndEvent_StoppedBy_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_StoppedBy"></a>

### StoppedBy


```csharp
public StoppedBy? StoppedBy { get; }
```


Why the generation stopped its tool loop. Maps to `stoppedBy`.

**Value:** `StoppedBy?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L91)

<a id="Vercel_AI_GenerateTextEndEvent_Text_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Text"></a>

### Text


```csharp
public string Text { get; }
```


Text from the final step. Maps to `text`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L49)

<a id="Vercel_AI_GenerateTextEndEvent_Timestamp_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Timestamp"></a>

### Timestamp


```csharp
public long? Timestamp { get; init; }
```


Time at which the event occurred, in milliseconds since the Unix epoch. Set when events are reported after they happened, for example when a durable workflow reports a run that spanned several processes. Integrations use it instead of the current time when present. Maps to `timestamp`.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L137)

<a id="Vercel_AI_GenerateTextEndEvent_ToolCalls_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ToolCalls"></a>

### ToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> ToolCalls { get; }
```


Tool calls from every step. Maps to `toolCalls`.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L67)

<a id="Vercel_AI_GenerateTextEndEvent_ToolResults_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ToolResults"></a>

### ToolResults


```csharp
public IReadOnlyList<ExecutedTool> ToolResults { get; }
```


Tool results from every step. Maps to `toolResults`.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L76)

<a id="Vercel_AI_GenerateTextEndEvent_ToolsContext_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_ToolsContext"></a>

### ToolsContext


```csharp
public IReadOnlyDictionary<string, JsonElement> ToolsContext { get; }
```


Tool context from the final step. Deprecated upstream: use `FinalStep.ToolsContext`. Maps to `toolsContext`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L40)

<a id="Vercel_AI_GenerateTextEndEvent_Usage_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Usage"></a>

### Usage


```csharp
public LanguageModelUsage Usage { get; }
```


Usage summed across steps. Maps to `usage`.

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L94)

<a id="Vercel_AI_GenerateTextEndEvent_Warnings_"></a>
<a id="Vercel_AI_GenerateTextEndEvent_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<CallWarning> Warnings { get; }
```


Warnings from every step. Maps to `warnings`.

**Value:** [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/GenerateTextEndEvent.cs#L97)
