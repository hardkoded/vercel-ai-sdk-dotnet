---
title: "GeneratedToolCall"
description: "A function tool call."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedToolCall"
  hidden: true
---

<a id="Vercel_AI_Provider_GeneratedToolCall"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class GeneratedToolCall : GeneratedContent
```


A function tool call.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

**Derived:** [GoogleToolCall](/api/Vercel.AI.Google/GoogleToolCall/), [HuggingFaceToolCall](/api/Vercel.AI.HuggingFace/HuggingFaceToolCall/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L225)

## Constructors

<a id="Vercel_AI_Provider_GeneratedToolCall__ctor_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall__ctor_System_String_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### GeneratedToolCall(string, string, string, JsonElement?)


```csharp
public GeneratedToolCall(string toolCallId, string toolName, string argumentsJson, JsonElement? providerMetadata = null)
```


Creates a tool call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `argumentsJson` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L228)

## Properties

<a id="Vercel_AI_Provider_GeneratedToolCall_ArgumentsJson_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ArgumentsJson"></a>

### ArgumentsJson


```csharp
public string ArgumentsJson { get; }
```


JSON object arguments. A stream transform that replaces the call changes the input the tool runs with, like upstream's in-place mutation of the chunk.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L284)

<a id="Vercel_AI_Provider_GeneratedToolCall_Dynamic_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_Dynamic"></a>

### Dynamic


```csharp
public bool Dynamic { get; init; }
```


True when the tool is not known up front, such as a provider-executed MCP tool. Maps to the call's `dynamic`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L296)

<a id="Vercel_AI_Provider_GeneratedToolCall_Error_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_Error"></a>

### Error


```csharp
public Exception? Error { get; init; }
```


Why the call is [Invalid](#Vercel_AI_Provider_GeneratedToolCall_Invalid). Maps to `error`.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L305)

<a id="Vercel_AI_Provider_GeneratedToolCall_InputSchemaInput_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_InputSchemaInput"></a>

### InputSchemaInput


```csharp
public JsonElement? InputSchemaInput { get; init; }
```


The input of the call before its input schema transformed it. Maps to `getToolCallInputSchemaInput` and `setToolCallInputSchemaInput`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L314)

<a id="Vercel_AI_Provider_GeneratedToolCall_Invalid_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_Invalid"></a>

### Invalid


```csharp
public bool Invalid { get; init; }
```


True when the call failed to parse: its tool is unknown, its input did not parse, or the input did not match the tool's
input schema. Such a call is [Dynamic](#Vercel_AI_Provider_GeneratedToolCall_Dynamic) and is never executed. Maps to `invalid`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L302)

<a id="Vercel_AI_Provider_GeneratedToolCall_ProviderExecuted_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ProviderExecuted"></a>

### ProviderExecuted


```csharp
public bool ProviderExecuted { get; init; }
```


True when the provider executed the tool, so the caller has nothing to run.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L293)

<a id="Vercel_AI_Provider_GeneratedToolCall_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; }
```


Provider-specific metadata for this call, such as a thought signature.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L287)

<a id="Vercel_AI_Provider_GeneratedToolCall_Title_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_Title"></a>

### Title


```csharp
public string? Title { get; init; }
```


Display title of the tool, when the tool has one. Maps to `title`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L308)

<a id="Vercel_AI_Provider_GeneratedToolCall_ToolCallId_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; }
```


Provider id for this call.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L278)

<a id="Vercel_AI_Provider_GeneratedToolCall_ToolMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ToolMetadata"></a>

### ToolMetadata


```csharp
public IReadOnlyDictionary<string, JsonElement>? ToolMetadata { get; init; }
```


Metadata of the tool, kept apart from [ProviderMetadata](#Vercel_AI_Provider_GeneratedToolCall_ProviderMetadata). Maps to `toolMetadata`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L311)

<a id="Vercel_AI_Provider_GeneratedToolCall_ToolName_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L281)

## Methods

<a id="Vercel_AI_Provider_GeneratedToolCall_Create_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_Create__1_System_String_System_String___0_System_Nullable_System_Text_Json_JsonElement__System_Text_Json_JsonSerializerOptions_System_Boolean_"></a>

### `Create<TInput>(string, string, TInput, JsonElement?, JsonSerializerOptions?, bool)`


```csharp
public static GeneratedToolCall Create<TInput>(string toolCallId, string toolName, TInput input, JsonElement? providerMetadata = null, JsonSerializerOptions? serializerOptions = null, bool providerExecuted = false)
```


Creates a tool call from a typed input.

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Provider id for this call. |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `input` | `TInput` | The input, serialized to [ArgumentsJson](#Vercel_AI_Provider_GeneratedToolCall_ArgumentsJson). |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) | Provider-specific metadata for this call. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that serialize the input. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |
| `providerExecuted` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | True when the provider executed the tool. |

**Returns:** [GeneratedToolCall](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L249)

<a id="Vercel_AI_Provider_GeneratedToolCall_GetInput_"></a>
<a id="Vercel_AI_Provider_GeneratedToolCall_GetInput__1_System_Text_Json_JsonSerializerOptions_"></a>

### `GetInput<TInput>(JsonSerializerOptions?)`


```csharp
public TInput? GetInput<TInput>(JsonSerializerOptions? serializerOptions = null)
```


Deserializes [ArgumentsJson](#Vercel_AI_Provider_GeneratedToolCall_ArgumentsJson).

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that deserialize the input. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** `TInput`

**Exceptions**

| Type | Condition |
| --- | --- |
| [JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception) | The arguments are not JSON or do not match `TInput`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L272)
