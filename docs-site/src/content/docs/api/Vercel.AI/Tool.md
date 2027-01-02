---
title: "Tool"
description: "A tool the model can call. Maps to tool()."
editUrl: false
prev: false
next: false
sidebar:
  label: "Tool"
  hidden: true
---

<a id="Vercel_AI_Tool"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class Tool
```


A tool the model can call. Maps to `tool()`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L14)

## Constructors

<a id="Vercel_AI_Tool__ctor_"></a>
<a id="Vercel_AI_Tool__ctor_System_String_System_String_System_Text_Json_JsonElement_System_Func_System_Text_Json_JsonElement_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_String___System_Nullable_System_Boolean__"></a>

### `Tool(string, string?, JsonElement, Func<JsonElement, CancellationToken, Task<string>>?, bool?)`


```csharp
public Tool(string name, string? description, JsonElement inputSchema, Func<JsonElement, CancellationToken, Task<string>>? execute, bool? strict = null)
```


Creates a function tool.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `inputSchema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `execute` | [Func&lt;JsonElement, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) |  |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L43)

## Properties

<a id="Vercel_AI_Tool_ContextSchema_"></a>
<a id="Vercel_AI_Tool_ContextSchema"></a>

### ContextSchema


```csharp
public Func<JsonElement, JsonElement>? ContextSchema { get; set; }
```


Validates and normalizes the context of this tool, from [ToolsContext](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolsContext), before it reaches
an approval function. It returns the validated context, with any defaults applied, and throws when the context is invalid.
Null passes the context through unchanged. Maps to `contextSchema`.

**Value:** [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L145)

<a id="Vercel_AI_Tool_DeferLoading_"></a>
<a id="Vercel_AI_Tool_DeferLoading"></a>

### DeferLoading


```csharp
public bool DeferLoading { get; set; }
```


When true, the tool stays out of the model request until a search tool discovers it. Maps to `deferLoading`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L202)

<a id="Vercel_AI_Tool_Description_"></a>
<a id="Vercel_AI_Tool_Description"></a>

### Description


```csharp
public string? Description { get; }
```


Tool description.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L62)

<a id="Vercel_AI_Tool_DescriptionFactory_"></a>
<a id="Vercel_AI_Tool_DescriptionFactory"></a>

### DescriptionFactory


```csharp
public Func<ToolDescriptionContext, string>? DescriptionFactory { get; set; }
```


Resolves the description per call from the context of the tool and the sandbox, instead of the fixed [Description](#Vercel_AI_Tool_Description).
Maps to a function-valued `description`.

**Value:** [Func&lt;ToolDescriptionContext, string&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L74)

<a id="Vercel_AI_Tool_Execute_"></a>
<a id="Vercel_AI_Tool_Execute"></a>

### Execute


```csharp
public Func<JsonElement, CancellationToken, Task<string>>? Execute { get; }
```


Executes the tool and returns a JSON string. Null means the call is not executed locally, unless [ExecuteWithOptions](#Vercel_AI_Tool_ExecuteWithOptions) is set.

**Value:** [Func&lt;JsonElement, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L95)

<a id="Vercel_AI_Tool_ExecuteStream_"></a>
<a id="Vercel_AI_Tool_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<JsonElement, ToolExecutionOptions, IAsyncEnumerable<string>>? ExecuteStream { get; set; }
```


Executes the tool and streams its outputs, each a JSON string. When it is set, the loop calls it instead of [Execute](#Vercel_AI_Tool_Execute)
and [ExecuteWithOptions](#Vercel_AI_Tool_ExecuteWithOptions). `streamText` emits each output as a preliminary tool result, and the last one is the final result.
Maps to an async-iterable `execute`.

**Value:** [Func&lt;JsonElement, ToolExecutionOptions, IAsyncEnumerable&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L111)

<a id="Vercel_AI_Tool_ExecuteWithOptions_"></a>
<a id="Vercel_AI_Tool_ExecuteWithOptions"></a>

### ExecuteWithOptions


```csharp
public Func<JsonElement, ToolExecutionOptions, Task<string>>? ExecuteWithOptions { get; set; }
```


Executes the tool with the options of the call, such as the messages of the step. When it is set, the loop calls it
instead of [Execute](#Vercel_AI_Tool_Execute). Maps to `execute(input, { toolCallId, messages, abortSignal })`.

**Value:** [Func&lt;JsonElement, ToolExecutionOptions, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L104)

<a id="Vercel_AI_Tool_ExperimentalToolCaller_"></a>
<a id="Vercel_AI_Tool_ExperimentalToolCaller"></a>

### ExperimentalToolCaller


```csharp
public ToolCallerDefinition? ExperimentalToolCaller { get; }
```


Marks this tool as a tool caller that other tools can be routed through, see [ExperimentalToolCallers](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ExperimentalToolCallers).
Maps to `experimental_toolCaller`. Set it with [ToolCaller(Tool, ToolCallerDefinition)](/api/Vercel.AI.ProviderUtils/ToolCallerUtils/#Vercel_AI_ProviderUtils_ToolCallerUtils_ToolCaller_Vercel_AI_Tool_Vercel_AI_ProviderUtils_ToolCallerDefinition_).

**Value:** [ToolCallerDefinition](/api/Vercel.AI.ProviderUtils/ToolCallerDefinition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L197)

<a id="Vercel_AI_Tool_InputExamples_"></a>
<a id="Vercel_AI_Tool_InputExamples"></a>

### InputExamples


```csharp
public IReadOnlyList<ToolInputExample>? InputExamples { get; set; }
```


Example inputs of the tool. Providers that support them send them natively. [AddToolInputExamplesMiddleware](/api/Vercel.AI/AddToolInputExamplesMiddleware/) appends them
to the description for providers that do not. Maps to `inputExamples`.

**Value:** [IReadOnlyList&lt;ToolInputExample&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L68)

<a id="Vercel_AI_Tool_InputSchema_"></a>
<a id="Vercel_AI_Tool_InputSchema"></a>

### InputSchema


```csharp
public JsonElement InputSchema { get; }
```


JSON Schema for the arguments. Undefined for a provider-defined tool declared without one.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L89)

<a id="Vercel_AI_Tool_InputTransform_"></a>
<a id="Vercel_AI_Tool_InputTransform"></a>

### InputTransform


```csharp
public Func<JsonElement, JsonElement>? InputTransform { get; set; }
```


Transforms the input of a call after it matches [InputSchema](#Vercel_AI_Tool_InputSchema), as a Zod `.transform` on the input schema does.
It returns the schema output, which the tool, the callbacks, and the approval check see, and throws when the input is invalid.
Null passes the input through unchanged.

**Value:** [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L170)

<a id="Vercel_AI_Tool_IsDynamic_"></a>
<a id="Vercel_AI_Tool_IsDynamic"></a>

### IsDynamic


```csharp
public bool IsDynamic { get; set; }
```


True for a tool whose input type is not known at compile time, such as an MCP tool. Parsed calls of the tool are dynamic. Maps to `dynamicTool`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L86)

<a id="Vercel_AI_Tool_IsProviderDefined_"></a>
<a id="Vercel_AI_Tool_IsProviderDefined"></a>

### IsProviderDefined


```csharp
public bool IsProviderDefined { get; }
```


Whether this is a provider tool. [IsProviderExecuted](#Vercel_AI_Tool_IsProviderExecuted) says who executes it. Maps to `{ type: 'provider', id, args }`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L256)

<a id="Vercel_AI_Tool_IsProviderExecuted_"></a>
<a id="Vercel_AI_Tool_IsProviderExecuted"></a>

### IsProviderExecuted


```csharp
public bool IsProviderExecuted { get; set; }
```


For a provider-defined tool: whether the provider executes it, such as web search. False for one the application
executes, such as a shell tool. The SDK's tool factories set it. Set it on a tool that you declare with
[ProviderDefined(string, string, JsonElement)](#Vercel_AI_Tool_ProviderDefined_System_String_System_String_System_Text_Json_JsonElement_) when the provider executes it.
Maps to `isProviderExecuted`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L264)

<a id="Vercel_AI_Tool_Meta_"></a>
<a id="Vercel_AI_Tool_Meta"></a>

### Meta


```csharp
public IReadOnlyDictionary<string, JsonElement>? Meta { get; set; }
```


The `_meta` of an MCP tool definition, such as its MCP App metadata. Maps to the `_meta` of `Tool & { _meta?: ToolMeta }`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L83)

<a id="Vercel_AI_Tool_Metadata_"></a>
<a id="Vercel_AI_Tool_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, JsonElement>? Metadata { get; set; }
```


Metadata of the tool, such as the name of the client that created it. Parsed calls of the tool carry it as tool metadata, apart from provider metadata.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L80)

<a id="Vercel_AI_Tool_Name_"></a>
<a id="Vercel_AI_Tool_Name"></a>

### Name


```csharp
public string Name { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L59)

<a id="Vercel_AI_Tool_NeedsApproval_"></a>
<a id="Vercel_AI_Tool_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call to this tool needs approval before it runs. The step then holds a [GeneratedToolApprovalRequest](/api/Vercel.AI.Provider/GeneratedToolApprovalRequest/)
and the loop ends there, until the caller sends a response. [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) takes precedence.
Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead. Maps to `needsApproval: true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L128)

<a id="Vercel_AI_Tool_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_Tool_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<JsonElement, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call, from its input, whether it needs approval. When it is set, it is used instead of
[NeedsApproval](#Vercel_AI_Tool_NeedsApproval). Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead. Maps to the function form of `needsApproval`.

**Value:** [Func&lt;JsonElement, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L134)

<a id="Vercel_AI_Tool_OnInputAvailable_"></a>
<a id="Vercel_AI_Tool_OnInputAvailable"></a>

### OnInputAvailable


```csharp
public Func<ToolInputAvailableOptions, Task>? OnInputAvailable { get; set; }
```


Called when the tool input is complete and the call can start, even when the tool has no executor. A call that failed
validation does not reach it. Maps to `onInputAvailable`.

**Value:** [Func&lt;ToolInputAvailableOptions, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L163)

<a id="Vercel_AI_Tool_OnInputDelta_"></a>
<a id="Vercel_AI_Tool_OnInputDelta"></a>

### OnInputDelta


```csharp
public Func<ToolInputDeltaOptions, Task>? OnInputDelta { get; set; }
```


Called when a fragment of the streamed tool input is available. Only `streamText` calls it.
Maps to `onInputDelta`.

**Value:** [Func&lt;ToolInputDeltaOptions, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L157)

<a id="Vercel_AI_Tool_OnInputStart_"></a>
<a id="Vercel_AI_Tool_OnInputStart"></a>

### OnInputStart


```csharp
public Func<ToolExecutionOptions, Task>? OnInputStart { get; set; }
```


Called when the model starts generating the tool input. In `streamText` it runs on the `tool-input-start` part.
Maps to `onInputStart`.

**Value:** [Func&lt;ToolExecutionOptions, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L151)

<a id="Vercel_AI_Tool_OutputSchema_"></a>
<a id="Vercel_AI_Tool_OutputSchema"></a>

### OutputSchema


```csharp
public JsonElement? OutputSchema { get; set; }
```


JSON Schema for the output. `ValidateUIMessages` validates the output of a finished call with it. Maps to `outputSchema`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L92)

<a id="Vercel_AI_Tool_ProviderOptions_"></a>
<a id="Vercel_AI_Tool_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider options of the tool, keyed by provider name, such as `{ "openai": { "omitFromRequestTools": true } }`.
Maps to the tool's `providerOptions`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L176)

<a id="Vercel_AI_Tool_ProviderToolArgs_"></a>
<a id="Vercel_AI_Tool_ProviderToolArgs"></a>

### ProviderToolArgs


```csharp
public JsonElement ProviderToolArgs { get; }
```


Arguments of a provider-defined tool. Undefined for a function tool.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L236)

<a id="Vercel_AI_Tool_ProviderToolId_"></a>
<a id="Vercel_AI_Tool_ProviderToolId"></a>

### ProviderToolId


```csharp
public string? ProviderToolId { get; }
```


Provider-defined tool id (`<provider>.<tool>`), or null for a function tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L233)

<a id="Vercel_AI_Tool_RedactArgs_"></a>
<a id="Vercel_AI_Tool_RedactArgs"></a>

### RedactArgs


```csharp
public Func<JsonElement, JsonElement>? RedactArgs { get; set; }
```


For a provider-defined tool: the provider-owned telemetry view of [ProviderToolArgs](#Vercel_AI_Tool_ProviderToolArgs), which hides credentials.
Maps to the `redactArgs` option of a provider tool factory.

**Value:** [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L191)

<a id="Vercel_AI_Tool_Strict_"></a>
<a id="Vercel_AI_Tool_Strict"></a>

### Strict


```csharp
public bool? Strict { get; }
```


Responses strict mode. Null means unset, which Responses sends as false.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L98)

<a id="Vercel_AI_Tool_SupportsDeferredResults_"></a>
<a id="Vercel_AI_Tool_SupportsDeferredResults"></a>

### SupportsDeferredResults


```csharp
public bool SupportsDeferredResults { get; set; }
```


For a provider-defined tool: whether the provider may return the result of a call in a later step, such as code execution in programmatic tool calling.
The loop then continues until the result arrives. Maps to `supportsDeferredResults`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L185)

<a id="Vercel_AI_Tool_Title_"></a>
<a id="Vercel_AI_Tool_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


Display title of the tool. Parsed calls of the tool carry it. Deprecated upstream: use the provider metadata of the tool for source-specific display metadata.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L77)

<a id="Vercel_AI_Tool_ToModelOutput_"></a>
<a id="Vercel_AI_Tool_ToModelOutput"></a>

### ToModelOutput


```csharp
public Func<ToolModelOutputCall, ToolModelOutput>? ToModelOutput { get; set; }
```


Converts the JSON output of the tool into the result sent to the model. Null sends the output as it is.
Maps to `toModelOutput`.

**Value:** [Func&lt;ToolModelOutputCall, ToolModelOutput&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L121)

## Methods

<a id="Vercel_AI_Tool_DynamicTool_"></a>
<a id="Vercel_AI_Tool_DynamicTool_System_String_System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_String___"></a>

### `DynamicTool(string, string?, string, Func<JsonElement, CancellationToken, Task<string>>?)`


```csharp
public static Tool DynamicTool(string name, string? description, string jsonSchema, Func<JsonElement, CancellationToken, Task<string>>? execute)
```


Creates a dynamic tool from a JSON schema string. Maps to `dynamicTool`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `jsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `execute` | [Func&lt;JsonElement, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) |  |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L305)

<a id="Vercel_AI_Tool_Function_"></a>
<a id="Vercel_AI_Tool_Function_System_String_System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_String___System_Nullable_System_Boolean__"></a>

### `Function(string, string?, string, Func<JsonElement, CancellationToken, Task<string>>?, bool?)`


```csharp
public static Tool Function(string name, string? description, string jsonSchema, Func<JsonElement, CancellationToken, Task<string>>? execute, bool? strict = null)
```


Creates a tool from a JSON schema string.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `jsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `execute` | [Func&lt;JsonElement, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) |  |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L318)

<a id="Vercel_AI_Tool_Function__1_System_String_System_String_System_Nullable_System_Boolean__System_Func___0_Vercel_AI_GenerateText_ToolNeedsApprovalOptions_System_Threading_Tasks_Task_System_Boolean___System_Text_Json_JsonSerializerOptions_"></a>

### `Function<TInput>(string, string?, bool?, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>?, JsonSerializerOptions?)`


```csharp
public static Tool Function<TInput>(string name, string? description, bool? strict = null, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a typed tool without an executor or an output schema, such as one whose calls the application answers.

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool description. |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | Responses strict mode. |
| `needsApproval` | [Func&lt;TInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Decides for each call, from its input, whether it needs approval. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and convert the input. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L151)

<a id="Vercel_AI_Tool_Function__2_System_String_System_String_System_Func___0_System_Threading_CancellationToken_System_Threading_Tasks_Task___1___System_Nullable_System_Boolean__System_Func___0_Vercel_AI_GenerateText_ToolNeedsApprovalOptions_System_Threading_Tasks_Task_System_Boolean___System_Text_Json_JsonSerializerOptions_"></a>

### `Function<TInput, TOutput>(string, string?, Func<TInput, CancellationToken, Task<TOutput>>, bool?, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>?, JsonSerializerOptions?)`


```csharp
public static Tool Function<TInput, TOutput>(string name, string? description, Func<TInput, CancellationToken, Task<TOutput>> execute, bool? strict = null, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a tool whose input schema comes from `TInput`. The input of a call is deserialized before
`execute` runs, and its result is serialized to JSON. Maps to `tool()`.
[OutputSchema](#Vercel_AI_Tool_OutputSchema) stays unset; set it with [FromType&lt;T&gt;(JsonSerializerOptions)](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_FromType__1_System_Text_Json_JsonSerializerOptions_) to declare one.

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool description. |
| `execute` | [Func&lt;TInput, CancellationToken, Task&lt;TOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Runs the tool. |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | Responses strict mode. |
| `needsApproval` | [Func&lt;TInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Decides for each call, from its input, whether it needs approval. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and convert the input and the result. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L27)

<a id="Vercel_AI_Tool_Function__2_System_String_System_String_System_Func___0_Vercel_AI_ToolExecutionOptions_System_Collections_Generic_IAsyncEnumerable___1___System_Nullable_System_Boolean__System_Func___0_Vercel_AI_GenerateText_ToolNeedsApprovalOptions_System_Threading_Tasks_Task_System_Boolean___System_Text_Json_JsonSerializerOptions_"></a>

### `Function<TInput, TOutput>(string, string?, Func<TInput, ToolExecutionOptions, IAsyncEnumerable<TOutput>>, bool?, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>?, JsonSerializerOptions?)`


```csharp
public static Tool Function<TInput, TOutput>(string name, string? description, Func<TInput, ToolExecutionOptions, IAsyncEnumerable<TOutput>> execute, bool? strict = null, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a typed tool that streams its results. Each one but the last is a preliminary result. See [ExecuteStream](#Vercel_AI_Tool_ExecuteStream).

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool description. |
| `execute` | [Func&lt;TInput, ToolExecutionOptions, IAsyncEnumerable&lt;TOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Runs the tool. |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | Responses strict mode. |
| `needsApproval` | [Func&lt;TInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Decides for each call, from its input, whether it needs approval. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and convert the input and the results. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L98)

<a id="Vercel_AI_Tool_Function__2_System_String_System_String_System_Func___0_Vercel_AI_ToolExecutionOptions_System_Threading_Tasks_Task___1___System_Nullable_System_Boolean__System_Func___0_Vercel_AI_GenerateText_ToolNeedsApprovalOptions_System_Threading_Tasks_Task_System_Boolean___System_Text_Json_JsonSerializerOptions_"></a>

### `Function<TInput, TOutput>(string, string?, Func<TInput, ToolExecutionOptions, Task<TOutput>>, bool?, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>?, JsonSerializerOptions?)`


```csharp
public static Tool Function<TInput, TOutput>(string name, string? description, Func<TInput, ToolExecutionOptions, Task<TOutput>> execute, bool? strict = null, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a typed tool that receives the options of the call, such as its messages. See [ExecuteWithOptions](#Vercel_AI_Tool_ExecuteWithOptions).

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool description. |
| `execute` | [Func&lt;TInput, ToolExecutionOptions, Task&lt;TOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Runs the tool. |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | Responses strict mode. |
| `needsApproval` | [Func&lt;TInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Decides for each call, from its input, whether it needs approval. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and convert the input and the result. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L65)

<a id="Vercel_AI_Tool_Function__2_System_String_System_String_System_Nullable_System_Boolean__System_Func___0_Vercel_AI_GenerateText_ToolNeedsApprovalOptions_System_Threading_Tasks_Task_System_Boolean___System_Text_Json_JsonSerializerOptions_"></a>

### `Function<TInput, TOutput>(string, string?, bool?, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>?, JsonSerializerOptions?)`


```csharp
public static Tool Function<TInput, TOutput>(string name, string? description, bool? strict = null, Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null, JsonSerializerOptions? serializerOptions = null)
```


Creates a typed tool that the caller runs, so it has no executor. [OutputSchema](#Vercel_AI_Tool_OutputSchema) comes from
`TOutput`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool description. |
| `strict` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) | Responses strict mode. |
| `needsApproval` | [Func&lt;TInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3) | Decides for each call, from its input, whether it needs approval. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schemas and convert the input. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypedTool.cs#L130)

<a id="Vercel_AI_Tool_ProviderDefined_"></a>
<a id="Vercel_AI_Tool_ProviderDefined_System_String_System_String_System_Text_Json_JsonElement_"></a>

### ProviderDefined(string, string, JsonElement)


```csharp
public static Tool ProviderDefined(string id, string name, JsonElement args)
```


Declares a provider-defined tool, without an [Execute](#Vercel_AI_Tool_Execute). Set [IsProviderExecuted](#Vercel_AI_Tool_IsProviderExecuted) when the
provider executes it. `args` must be a JSON object. Maps to [ProviderDefined(string, string, JsonElement, Func&lt;JsonElement, JsonElement&gt;)](/api/Vercel.AI.Provider/LanguageModelTool/#Vercel_AI_Provider_LanguageModelTool_ProviderDefined_System_String_System_String_System_Text_Json_JsonElement_System_Func_System_Text_Json_JsonElement_System_Text_Json_JsonElement__).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `args` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L270)

<a id="Vercel_AI_Tool_ProviderDefined_System_String_System_String_System_Text_Json_JsonElement_System_Text_Json_JsonElement_"></a>

### ProviderDefined(string, string, JsonElement, JsonElement)


```csharp
public static Tool ProviderDefined(string id, string name, JsonElement args, JsonElement inputSchema)
```


Declares a provider-defined tool with an input schema. The input of a call the provider ran is parsed with the
schema, so a property the schema does not declare is dropped, as a Zod object does. Maps to a provider tool's `inputSchema`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `args` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `inputSchema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [Tool](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L279)
