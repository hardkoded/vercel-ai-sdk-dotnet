---
title: "GeneratedToolResult"
description: "A tool result: one the provider produced itself, such as a web or file search, or one the generation loop produced by running a client tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "GeneratedToolResult"
  hidden: true
---

<a id="Vercel_AI_Provider_GeneratedToolResult"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class GeneratedToolResult : GeneratedContent
```


A tool result: one the provider produced itself, such as a web or file search, or one the generation loop produced by running a client tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GeneratedContent](/api/Vercel.AI.Provider/GeneratedContent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L529)

## Constructors

<a id="Vercel_AI_Provider_GeneratedToolResult__ctor_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult__ctor_System_String_System_String_System_String_System_Boolean_"></a>

### GeneratedToolResult(string, string, string, bool)


```csharp
public GeneratedToolResult(string toolCallId, string toolName, string resultJson, bool isError = false)
```


Creates a provider-executed tool result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `resultJson` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `isError` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L532)

## Properties

<a id="Vercel_AI_Provider_GeneratedToolResult_Dynamic_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_Dynamic"></a>

### Dynamic


```csharp
public bool Dynamic { get; init; }
```


True when the tool is dynamic. Maps to the result's `dynamic`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L600)

<a id="Vercel_AI_Provider_GeneratedToolResult_Error_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_Error"></a>

### Error


```csharp
public Exception? Error { get; init; }
```


The exception the tool threw, when the generation loop ran a client tool that failed.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L594)

<a id="Vercel_AI_Provider_GeneratedToolResult_InputJson_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_InputJson"></a>

### InputJson


```csharp
public string? InputJson { get; init; }
```


The JSON input of the tool call this result answers. Maps to the result's `input`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L612)

<a id="Vercel_AI_Provider_GeneratedToolResult_IsError_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_IsError"></a>

### IsError


```csharp
public bool IsError { get; }
```


Whether the tool failed.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L591)

<a id="Vercel_AI_Provider_GeneratedToolResult_Preliminary_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_Preliminary"></a>

### Preliminary


```csharp
public bool? Preliminary { get; init; }
```


True when the result is preliminary: the tool streamed it before its final result. Maps to the result's `preliminary`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L609)

<a id="Vercel_AI_Provider_GeneratedToolResult_ProviderExecuted_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ProviderExecuted"></a>

### ProviderExecuted


```csharp
public bool ProviderExecuted { get; init; }
```


False when the generation loop ran a client tool. A provider's own result is provider-executed. Maps to the result's `providerExecuted`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L606)

<a id="Vercel_AI_Provider_GeneratedToolResult_ProviderMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; init; }
```


Provider-specific metadata for this result, keyed by provider name.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L597)

<a id="Vercel_AI_Provider_GeneratedToolResult_ResultJson_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ResultJson"></a>

### ResultJson


```csharp
public string ResultJson { get; }
```


JSON result.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L588)

<a id="Vercel_AI_Provider_GeneratedToolResult_ToolCallId_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; }
```


Matching tool call id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L582)

<a id="Vercel_AI_Provider_GeneratedToolResult_ToolMetadata_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ToolMetadata"></a>

### ToolMetadata


```csharp
public IReadOnlyDictionary<string, JsonElement>? ToolMetadata { get; init; }
```


Metadata of the tool, apart from provider metadata. Maps to the result's `toolMetadata`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L603)

<a id="Vercel_AI_Provider_GeneratedToolResult_ToolName_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L585)

## Methods

<a id="Vercel_AI_Provider_GeneratedToolResult_Create_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_Create__1_System_String_System_String___0_System_Boolean_System_Text_Json_JsonSerializerOptions_System_Nullable_System_Text_Json_JsonElement__"></a>

### `Create<TResult>(string, string, TResult, bool, JsonSerializerOptions?, JsonElement?)`


```csharp
public static GeneratedToolResult Create<TResult>(string toolCallId, string toolName, TResult result, bool isError = false, JsonSerializerOptions? serializerOptions = null, JsonElement? providerMetadata = null)
```


Creates a provider-executed tool result from a typed result.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Matching tool call id. |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Tool name. |
| `result` | `TResult` | The result, serialized to [ResultJson](#Vercel_AI_Provider_GeneratedToolResult_ResultJson). |
| `isError` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Whether the tool failed. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that serialize the result. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) | Provider-specific metadata of the result. |

**Returns:** [GeneratedToolResult](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L553)

<a id="Vercel_AI_Provider_GeneratedToolResult_GetResult_"></a>
<a id="Vercel_AI_Provider_GeneratedToolResult_GetResult__1_System_Text_Json_JsonSerializerOptions_"></a>

### `GetResult<TResult>(JsonSerializerOptions?)`


```csharp
public TResult? GetResult<TResult>(JsonSerializerOptions? serializerOptions = null)
```


Deserializes [ResultJson](#Vercel_AI_Provider_GeneratedToolResult_ResultJson). A [string](https://learn.microsoft.com/dotnet/api/system.string) also reads a result that is plain text.

**Type parameters**

| Name | Description |
| --- | --- |
| `TResult` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that deserialize the result. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** `TResult`

**Exceptions**

| Type | Condition |
| --- | --- |
| [JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception) | The result is not JSON or does not match `TResult`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L576)
