---
title: "GenerateTextResult"
description: "Result of generateText."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateTextResult"
  hidden: true
---

<a id="Vercel_AI_GenerateTextResult"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class GenerateTextResult : IOperationEndEvent
```


Result of `generateText`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IOperationEndEvent](/api/Vercel.AI/IOperationEndEvent/)

**Derived:** [GenerateTextResult&lt;TOutput&gt;](/api/Vercel.AI/GenerateTextResult-1/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2703)

## Constructors

<a id="Vercel_AI_GenerateTextResult__ctor_"></a>
<a id="Vercel_AI_GenerateTextResult__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_Vercel_AI_StepResult__Vercel_AI_Provider_FinishReason_Vercel_AI_Provider_LanguageModelUsage_System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_Vercel_AI_Provider_GeneratedSource__System_Nullable_System_Text_Json_JsonElement__"></a>

### `GenerateTextResult(string, string?, IReadOnlyList<StepResult>, FinishReason, LanguageModelUsage, JsonElement?, IReadOnlyList<GeneratedSource>, JsonElement?)`


```csharp
public GenerateTextResult(string text, string? reasoningText, IReadOnlyList<StepResult> steps, FinishReason finishReason, LanguageModelUsage usage, JsonElement? output, IReadOnlyList<GeneratedSource> sources, JsonElement? providerMetadata = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `reasoningText` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `steps` | [IReadOnlyList&lt;StepResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `finishReason` | [FinishReason](/api/Vercel.AI.Provider/FinishReason/) |  |
| `usage` | [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/) |  |
| `output` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `sources` | [IReadOnlyList&lt;GeneratedSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2724)

## Properties

<a id="Vercel_AI_GenerateTextResult_AiVersion_"></a>
<a id="Vercel_AI_GenerateTextResult_AiVersion"></a>

### AiVersion


```csharp
public string? AiVersion { get; init; }
```


The version of the SDK that emitted the event. Set only on events sent to telemetry integrations. Maps to `aiVersion`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2913)

<a id="Vercel_AI_GenerateTextResult_CallId_"></a>
<a id="Vercel_AI_GenerateTextResult_CallId"></a>

### CallId


```csharp
public string CallId { get; }
```


Unique identifier of this generation call. Maps to `callId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2773)

<a id="Vercel_AI_GenerateTextResult_Content_"></a>
<a id="Vercel_AI_GenerateTextResult_Content"></a>

### Content


```csharp
public IReadOnlyList<GeneratedContent> Content { get; }
```


Content from every step. See [Content](/api/Vercel.AI/StepResult/#Vercel_AI_StepResult_Content). Maps to `content`.

**Value:** [IReadOnlyList&lt;GeneratedContent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2852)

<a id="Vercel_AI_GenerateTextResult_DynamicToolCalls_"></a>
<a id="Vercel_AI_GenerateTextResult_DynamicToolCalls"></a>

### DynamicToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> DynamicToolCalls { get; }
```


Dynamic tool calls from every step. Maps to `dynamicToolCalls`.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2804)

<a id="Vercel_AI_GenerateTextResult_DynamicToolResults_"></a>
<a id="Vercel_AI_GenerateTextResult_DynamicToolResults"></a>

### DynamicToolResults


```csharp
public IReadOnlyList<ExecutedTool> DynamicToolResults { get; }
```


Dynamic tool results from every step. Maps to `dynamicToolResults`.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2812)

<a id="Vercel_AI_GenerateTextResult_Files_"></a>
<a id="Vercel_AI_GenerateTextResult_Files"></a>

### Files


```csharp
public IReadOnlyList<GeneratedFile> Files { get; }
```


Files from every step.

**Value:** [IReadOnlyList&lt;GeneratedFile&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2894)

<a id="Vercel_AI_GenerateTextResult_FinalStep_"></a>
<a id="Vercel_AI_GenerateTextResult_FinalStep"></a>

### FinalStep


```csharp
public StepResult FinalStep { get; }
```


The last completed step.

**Value:** [StepResult](/api/Vercel.AI/StepResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2819)

<a id="Vercel_AI_GenerateTextResult_FinishReason_"></a>
<a id="Vercel_AI_GenerateTextResult_FinishReason"></a>

### FinishReason


```csharp
public FinishReason FinishReason { get; }
```


Finish reason of the last step.

**Value:** [FinishReason](/api/Vercel.AI.Provider/FinishReason/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2858)

<a id="Vercel_AI_GenerateTextResult_FunctionId_"></a>
<a id="Vercel_AI_GenerateTextResult_FunctionId"></a>

### FunctionId


```csharp
public string? FunctionId { get; init; }
```


The [FunctionId](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_FunctionId) of the call. Set only on events sent to telemetry integrations. Maps to `functionId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2910)

<a id="Vercel_AI_GenerateTextResult_Model_"></a>
<a id="Vercel_AI_GenerateTextResult_Model"></a>

### Model


```csharp
public StepModel Model { get; }
```


Information about the model that produced the final step. Maps to `model`.

**Value:** [StepModel](/api/Vercel.AI/StepModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2785)

<a id="Vercel_AI_GenerateTextResult_ModelId_"></a>
<a id="Vercel_AI_GenerateTextResult_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; }
```


Model id of the model that produced the final step. Maps to `model.modelId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2782)

<a id="Vercel_AI_GenerateTextResult_Output_"></a>
<a id="Vercel_AI_GenerateTextResult_Output"></a>

### Output


```csharp
public JsonElement? Output { get; }
```


Parsed structured output, when [Object&lt;TOutput&gt;(JsonElement, string, string)](/api/Vercel.AI/OutputSpec/#Vercel_AI_OutputSpec_Object__1_System_Text_Json_JsonElement_System_String_System_String_) was used.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2870)

<a id="Vercel_AI_GenerateTextResult_Provider_"></a>
<a id="Vercel_AI_GenerateTextResult_Provider"></a>

### Provider


```csharp
public string? Provider { get; }
```


Provider id of the model that produced the final step. Maps to `model.provider`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2779)

<a id="Vercel_AI_GenerateTextResult_ProviderMetadata_"></a>
<a id="Vercel_AI_GenerateTextResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider metadata from the last step.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2882)

<a id="Vercel_AI_GenerateTextResult_RawFinishReason_"></a>
<a id="Vercel_AI_GenerateTextResult_RawFinishReason"></a>

### RawFinishReason


```csharp
public string? RawFinishReason { get; }
```


The finish reason of the final step, as the provider reported it. Maps to `rawFinishReason`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2816)

<a id="Vercel_AI_GenerateTextResult_Reasoning_"></a>
<a id="Vercel_AI_GenerateTextResult_Reasoning"></a>

### Reasoning


```csharp
public IReadOnlyList<GeneratedContent> Reasoning { get; }
```


The reasoning parts and reasoning files of the final step. Maps to `reasoning`.

**Value:** [IReadOnlyList&lt;GeneratedContent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2788)

<a id="Vercel_AI_GenerateTextResult_ReasoningText_"></a>
<a id="Vercel_AI_GenerateTextResult_ReasoningText"></a>

### ReasoningText


```csharp
public string? ReasoningText { get; }
```


Reasoning from the last step.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2849)

<a id="Vercel_AI_GenerateTextResult_RecordInputs_"></a>
<a id="Vercel_AI_GenerateTextResult_RecordInputs"></a>

### RecordInputs


```csharp
public bool? RecordInputs { get; init; }
```


Whether input recording was enabled for the call, as [RecordInputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordInputs) set it. Set only on events sent to telemetry integrations. Maps to `recordInputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2904)

<a id="Vercel_AI_GenerateTextResult_RecordOutputs_"></a>
<a id="Vercel_AI_GenerateTextResult_RecordOutputs"></a>

### RecordOutputs


```csharp
public bool? RecordOutputs { get; init; }
```


Whether output recording was enabled for the call, as [RecordOutputs](/api/Vercel.AI/TelemetryOptions/#Vercel_AI_TelemetryOptions_RecordOutputs) set it. Set only on events sent to telemetry integrations. Maps to `recordOutputs`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2907)

<a id="Vercel_AI_GenerateTextResult_Request_"></a>
<a id="Vercel_AI_GenerateTextResult_Request"></a>

### Request


```csharp
public LanguageModelRequestMetadata Request { get; }
```


Additional request information of the last step. Maps to `request`. `Body` and `Messages` are set only when [Include](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_Include) asks for them.

**Value:** [LanguageModelRequestMetadata](/api/Vercel.AI/LanguageModelRequestMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2885)

<a id="Vercel_AI_GenerateTextResult_Response_"></a>
<a id="Vercel_AI_GenerateTextResult_Response"></a>

### Response


```csharp
public StepResponse Response { get; }
```


Additional response information of the last step. Maps to `response`.

**Value:** [StepResponse](/api/Vercel.AI/StepResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2888)

<a id="Vercel_AI_GenerateTextResult_ResponseMessages_"></a>
<a id="Vercel_AI_GenerateTextResult_ResponseMessages"></a>

### ResponseMessages


```csharp
public IReadOnlyList<ModelMessage> ResponseMessages { get; init; }
```


Messages this call added to the conversation: the assistant message of each step, with any tool approval request, and the
tool results the client ran. Pass them back with the caller's approval responses to continue the conversation.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2900)

<a id="Vercel_AI_GenerateTextResult_RuntimeContext_"></a>
<a id="Vercel_AI_GenerateTextResult_RuntimeContext"></a>

### RuntimeContext


```csharp
public IReadOnlyDictionary<string, object?> RuntimeContext { get; }
```


Runtime context from the final step. Maps to `runtimeContext`.

**Value:** [IReadOnlyDictionary&lt;string, object&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2794)

<a id="Vercel_AI_GenerateTextResult_Sources_"></a>
<a id="Vercel_AI_GenerateTextResult_Sources"></a>

### Sources


```csharp
public IReadOnlyList<GeneratedSource> Sources { get; }
```


Sources from every step.

**Value:** [IReadOnlyList&lt;GeneratedSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2879)

<a id="Vercel_AI_GenerateTextResult_StaticToolCalls_"></a>
<a id="Vercel_AI_GenerateTextResult_StaticToolCalls"></a>

### StaticToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> StaticToolCalls { get; }
```


Static tool calls from every step. Maps to `staticToolCalls`.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2800)

<a id="Vercel_AI_GenerateTextResult_StaticToolResults_"></a>
<a id="Vercel_AI_GenerateTextResult_StaticToolResults"></a>

### StaticToolResults


```csharp
public IReadOnlyList<ExecutedTool> StaticToolResults { get; }
```


Static tool results from every step. Maps to `staticToolResults`.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2808)

<a id="Vercel_AI_GenerateTextResult_StepNumber_"></a>
<a id="Vercel_AI_GenerateTextResult_StepNumber"></a>

### StepNumber


```csharp
public int StepNumber { get; }
```


Zero-based index of the final step. Maps to `stepNumber`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2776)

<a id="Vercel_AI_GenerateTextResult_Steps_"></a>
<a id="Vercel_AI_GenerateTextResult_Steps"></a>

### Steps


```csharp
public IReadOnlyList<StepResult> Steps { get; }
```


Every step.

**Value:** [IReadOnlyList&lt;StepResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2855)

<a id="Vercel_AI_GenerateTextResult_StoppedBy_"></a>
<a id="Vercel_AI_GenerateTextResult_StoppedBy"></a>

### StoppedBy


```csharp
public StoppedBy? StoppedBy { get; init; }
```


Why the generation stopped its tool loop, e.g. because of a stop condition. `GenerateTextAsync`, `StreamTextAsync`,
and `ToolLoopAgent` always set it. Maps to `stoppedBy`.

**Value:** `StoppedBy?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2864)

<a id="Vercel_AI_GenerateTextResult_Text_"></a>
<a id="Vercel_AI_GenerateTextResult_Text"></a>

### Text


```csharp
public string Text { get; }
```


Text from the last step.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2846)

<a id="Vercel_AI_GenerateTextResult_Timestamp_"></a>
<a id="Vercel_AI_GenerateTextResult_Timestamp"></a>

### Timestamp


```csharp
public long? Timestamp { get; init; }
```


Time at which the event occurred, in milliseconds since the Unix epoch. Set when events are reported after they happened, for example when a durable workflow reports a run that spanned several processes. Integrations use it instead of the current time when present. Maps to `timestamp`.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2916)

<a id="Vercel_AI_GenerateTextResult_ToolCalls_"></a>
<a id="Vercel_AI_GenerateTextResult_ToolCalls"></a>

### ToolCalls


```csharp
public IReadOnlyList<GeneratedToolCall> ToolCalls { get; }
```


Tool calls from every step.

**Value:** [IReadOnlyList&lt;GeneratedToolCall&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2873)

<a id="Vercel_AI_GenerateTextResult_ToolResults_"></a>
<a id="Vercel_AI_GenerateTextResult_ToolResults"></a>

### ToolResults


```csharp
public IReadOnlyList<ExecutedTool> ToolResults { get; }
```


Tool results from every step.

**Value:** [IReadOnlyList&lt;ExecutedTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2876)

<a id="Vercel_AI_GenerateTextResult_ToolsContext_"></a>
<a id="Vercel_AI_GenerateTextResult_ToolsContext"></a>

### ToolsContext


```csharp
public IReadOnlyDictionary<string, JsonElement> ToolsContext { get; }
```


Tool context from the final step. Maps to `toolsContext`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2791)

<a id="Vercel_AI_GenerateTextResult_TotalUsage_"></a>
<a id="Vercel_AI_GenerateTextResult_TotalUsage"></a>

### TotalUsage


```csharp
public LanguageModelUsage TotalUsage { get; }
```


Usage summed across steps. Maps to the deprecated `totalUsage`; same as [Usage](#Vercel_AI_GenerateTextResult_Usage).

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2797)

<a id="Vercel_AI_GenerateTextResult_Usage_"></a>
<a id="Vercel_AI_GenerateTextResult_Usage"></a>

### Usage


```csharp
public LanguageModelUsage Usage { get; }
```


Usage summed across steps.

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2867)

<a id="Vercel_AI_GenerateTextResult_Warnings_"></a>
<a id="Vercel_AI_GenerateTextResult_Warnings"></a>

### Warnings


```csharp
public IReadOnlyList<CallWarning> Warnings { get; }
```


Warnings from every step.

**Value:** [IReadOnlyList&lt;CallWarning&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L2891)
