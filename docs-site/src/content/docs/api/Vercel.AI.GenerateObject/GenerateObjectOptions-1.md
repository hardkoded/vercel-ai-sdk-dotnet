---
title: "GenerateObjectOptions<T>"
description: "Options for GenerateObjectAsync<T>(GenerateObjectOptions<T>, CancellationToken). Maps to generateObject."
editUrl: false
prev: false
next: false
sidebar:
  label: "GenerateObjectOptions<T>"
  hidden: true
---

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1"></a>

Namespace: [Vercel.AI.GenerateObject](/api/Vercel.AI.GenerateObject/)


```csharp
public sealed class GenerateObjectOptions<T>
```


Options for [GenerateObjectAsync&lt;T&gt;(GenerateObjectOptions&lt;T&gt;, CancellationToken)](/api/Vercel.AI/IAiClient/#Vercel_AI_IAiClient_GenerateObjectAsync__1_Vercel_AI_GenerateObject_GenerateObjectOptions___0__System_Threading_CancellationToken_). Maps to `generateObject`.

**Type parameters**

| Name | Description |
| --- | --- |
| `T` |  |

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L56)

## Properties

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_EnumValues_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_EnumValues"></a>

### EnumValues


```csharp
public IReadOnlyList<string>? EnumValues { get; set; }
```


The enum values the model should use. Only for [Enum](/api/Vercel.AI.GenerateObject/StreamObjectOutput/#Vercel_AI_GenerateObject_StreamObjectOutput_Enum). Maps to `enum`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L97)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ExperimentalRepairText_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ExperimentalRepairText"></a>

### ExperimentalRepairText


```csharp
public Func<GenerateObjectRepairContext, CancellationToken, Task<string?>>? ExperimentalRepairText { get; set; }
```


Deprecated alias of [RepairText](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_RepairText). Maps to `experimental_repairText`.

**Value:** [Func&lt;GenerateObjectRepairContext, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L152)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ExperimentalTelemetry_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ExperimentalTelemetry"></a>

### ExperimentalTelemetry


```csharp
public TelemetryOptions? ExperimentalTelemetry { get; set; }
```


Deprecated alias of [Telemetry](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_Telemetry). Maps to `experimental_telemetry`.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L162)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_FrequencyPenalty_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_FrequencyPenalty"></a>

### FrequencyPenalty


```csharp
public double? FrequencyPenalty { get; set; }
```


Frequency penalty.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L124)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Headers_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string?>? Headers { get; set; }
```


Extra headers forwarded to the model.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L139)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Instructions_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Instructions"></a>

### Instructions


```csharp
public Instructions? Instructions { get; set; }
```


Instructions supplied before the prompt.

**Value:** [Instructions](/api/Vercel.AI.Prompt/Instructions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L68)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_MaxOutputTokens_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_MaxOutputTokens"></a>

### MaxOutputTokens


```csharp
public int? MaxOutputTokens { get; set; }
```


Maximum output tokens.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L109)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_MaxRetries_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Retries for provider calls made by this request.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L133)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Messages_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Messages"></a>

### Messages


```csharp
public IReadOnlyList<ModelMessage>? Messages { get; set; }
```


Full prompt messages.

**Value:** [IReadOnlyList&lt;ModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L74)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Model_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Model"></a>

### Model


```csharp
public ILanguageModel? Model { get; set; }
```


Explicit language model. Wins over [ModelId](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_ModelId).

**Value:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L62)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ModelId_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; set; }
```


Gateway model id such as `openai/gpt-4.1-mini`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L59)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnFinish_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnFinish"></a>

### OnFinish


```csharp
public Func<GenerateObjectEndEvent<T>, CancellationToken, Task>? OnFinish { get; set; }
```


Called after the object is parsed and validated.

**Value:** [Func&lt;GenerateObjectEndEvent&lt;T&gt;, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L174)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStart_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStart"></a>

### OnStart


```csharp
public Func<GenerateObjectStartEvent, CancellationToken, Task>? OnStart { get; set; }
```


Called before generation begins.

**Value:** [Func&lt;GenerateObjectStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L165)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStepEnd_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStepEnd"></a>

### OnStepEnd


```csharp
public Func<GenerateObjectStepEndEvent, CancellationToken, Task>? OnStepEnd { get; set; }
```


Called with the raw model result before the selected text is parsed.

**Value:** [Func&lt;GenerateObjectStepEndEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L171)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStepStart_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_OnStepStart"></a>

### OnStepStart


```csharp
public Func<GenerateObjectStepStartEvent, CancellationToken, Task>? OnStepStart { get; set; }
```


Called immediately before the model call.

**Value:** [Func&lt;GenerateObjectStepStartEvent, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L168)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Output_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Output"></a>

### Output


```csharp
public StreamObjectOutput Output { get; set; }
```


The type of the output. Default: [Object](/api/Vercel.AI.GenerateObject/StreamObjectOutput/#Vercel_AI_GenerateObject_StreamObjectOutput_Object). Maps to the `output` option.

**Value:** [StreamObjectOutput](/api/Vercel.AI.GenerateObject/StreamObjectOutput/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L79)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_PresencePenalty_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_PresencePenalty"></a>

### PresencePenalty


```csharp
public double? PresencePenalty { get; set; }
```


Presence penalty.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L121)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Prompt_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; set; }
```


A single user prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L71)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ProviderOptions_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider-specific options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L142)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Reasoning_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Reasoning"></a>

### Reasoning


```csharp
public string? Reasoning { get; set; }
```


Reasoning effort.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L130)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_RepairText_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_RepairText"></a>

### RepairText


```csharp
public Func<GenerateObjectRepairContext, CancellationToken, Task<string?>>? RepairText { get; set; }
```


Attempts to repair text that failed JSON parsing or schema validation.

**Value:** [Func&lt;GenerateObjectRepairContext, CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L145)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Schema_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Schema"></a>

### Schema


```csharp
public string? Schema { get; set; }
```


JSON Schema for the generated object. For [Array](/api/Vercel.AI.GenerateObject/StreamObjectOutput/#Vercel_AI_GenerateObject_StreamObjectOutput_Array) it is the schema of one element.
Not supported for the enum and no-schema outputs. When null, the schema comes from `T`
(for an array, from its element type) with `JsonSchemas.FromType<T>`, and
[SerializerOptions](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_SerializerOptions) default to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L87)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SchemaDescription_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SchemaDescription"></a>

### SchemaDescription


```csharp
public string? SchemaDescription { get; set; }
```


Optional schema description forwarded to the provider.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L103)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SchemaName_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SchemaName"></a>

### SchemaName


```csharp
public string? SchemaName { get; set; }
```


Optional schema name forwarded to the provider.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L100)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Seed_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Seed"></a>

### Seed


```csharp
public int? Seed { get; set; }
```


Random seed.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L127)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SerializerOptions_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_SerializerOptions"></a>

### SerializerOptions


```csharp
public JsonSerializerOptions? SerializerOptions { get; set; }
```


Serializer settings used to shape the schema, when [Schema](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_Schema) is null, and to materialize `T`.

**Value:** [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L106)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_System_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_System"></a>

### System


```csharp
public string? System { get; set; }
```


System prompt. [Instructions](#Vercel_AI_GenerateObject_GenerateObjectOptions_1_Instructions) wins when both are set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L65)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Telemetry_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Telemetry"></a>

### Telemetry


```csharp
public TelemetryOptions? Telemetry { get; set; }
```


Telemetry configuration. Maps to `telemetry`.

**Value:** [TelemetryOptions](/api/Vercel.AI/TelemetryOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L159)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Temperature_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Temperature.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L112)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Timeout_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Timeout"></a>

### Timeout


```csharp
public TimeoutConfiguration? Timeout { get; set; }
```


Total or per-step timeout.

**Value:** [TimeoutConfiguration](/api/Vercel.AI.Prompt/TimeoutConfiguration/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L136)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_TopK_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_TopK"></a>

### TopK


```csharp
public double? TopK { get; set; }
```


Top-k sampling.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L118)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_TopP_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_TopP"></a>

### TopP


```csharp
public double? TopP { get; set; }
```


Top-p sampling.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L115)

<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Transform_"></a>
<a id="Vercel_AI_GenerateObject_GenerateObjectOptions_1_Transform"></a>

### Transform


```csharp
public Func<JsonElement, JsonElement>? Transform { get; set; }
```


Transforms the value after schema validation, like a zod schema with `.transform()`. It runs after
validation only, so it cannot make an invalid value valid the way `z.preprocess()` does. For
[Array](/api/Vercel.AI.GenerateObject/StreamObjectOutput/#Vercel_AI_GenerateObject_StreamObjectOutput_Array) it runs once per element. The schema sent to the model is unchanged.

**Value:** [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateObject/GenerateObject.cs#L94)
