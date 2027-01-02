---
title: "OutputSpec"
description: "Structured output selector. Maps to Output."
editUrl: false
prev: false
next: false
sidebar:
  label: "OutputSpec"
  hidden: true
---

<a id="Vercel_AI_OutputSpec"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public abstract class OutputSpec
```


Structured output selector. Maps to `Output`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [OutputSpec&lt;TOutput&gt;](/api/Vercel.AI/OutputSpec-1/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L838)

## Properties

<a id="Vercel_AI_OutputSpec_IsJson_"></a>
<a id="Vercel_AI_OutputSpec_IsJson"></a>

### IsJson


```csharp
public virtual bool IsJson { get; }
```


Whether the model is asked for JSON. Text output is not. An output that derives from [OutputSpec](./) overrides it to get partial outputs and element streams.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1050)

<a id="Vercel_AI_OutputSpec_Name_"></a>
<a id="Vercel_AI_OutputSpec_Name"></a>

### Name


```csharp
public virtual string Name { get; }
```


The name of the output mode: `text`, `object`, `array`, `choice` or `json`. Error
messages use it. An output that derives from [OutputSpec](./) is named after its type unless it
overrides this. Maps to `name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1041)

## Methods

<a id="Vercel_AI_OutputSpec_Array_"></a>
<a id="Vercel_AI_OutputSpec_Array_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Text_Json_JsonElement__"></a>

### `Array(string, int?, int?, string?, string?, Func<JsonElement, JsonElement>?)`


```csharp
public static OutputSpec Array(string elementJsonSchema, int? minItems = null, int? maxItems = null, string? name = null, string? description = null, Func<JsonElement, JsonElement>? transform = null)
```


Array output with the element schema as a string. Maps to `Output.array`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `elementJsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `transform` | [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [OutputSpec](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | `minItems` or `maxItems` is negative, or `minItems` is greater than `maxItems`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L944)

<a id="Vercel_AI_OutputSpec_Array_System_Text_Json_JsonElement_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Text_Json_JsonElement__"></a>

### `Array(JsonElement, int?, int?, string?, string?, Func<JsonElement, JsonElement>?)`


```csharp
public static OutputSpec Array(JsonElement elementSchema, int? minItems = null, int? maxItems = null, string? name = null, string? description = null, Func<JsonElement, JsonElement>? transform = null)
```


Array output. Each element is validated against `elementSchema`. The model answers with
`{ "elements": [...] }` and the output is the array of elements. Maps to `Output.array`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `elementSchema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `transform` | [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [OutputSpec](./)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | `minItems` or `maxItems` is negative, or `minItems` is greater than `maxItems`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L930)

<a id="Vercel_AI_OutputSpec_Array__1_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_"></a>

### `Array<TElement>(string, int?, int?, string?, string?)`


```csharp
public static OutputSpec<IReadOnlyList<TElement>> Array<TElement>(string elementJsonSchema, int? minItems = null, int? maxItems = null, string? name = null, string? description = null)
```


Array output with the element schema as a string, deserialized to `TElement`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TElement` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `elementJsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;IReadOnlyList&lt;TElement&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1023)

<a id="Vercel_AI_OutputSpec_Array__1_System_Text_Json_JsonElement_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_"></a>

### `Array<TElement>(JsonElement, int?, int?, string?, string?)`


```csharp
public static OutputSpec<IReadOnlyList<TElement>> Array<TElement>(JsonElement elementSchema, int? minItems = null, int? maxItems = null, string? name = null, string? description = null)
```


Array output whose elements are deserialized to `TElement`. Maps to `Output.array`
with an inferred element type.

**Type parameters**

| Name | Description |
| --- | --- |
| `TElement` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `elementSchema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;IReadOnlyList&lt;TElement&gt;&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1009)

<a id="Vercel_AI_OutputSpec_Array__1_System_Text_Json_JsonSerializerOptions_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_"></a>

### `Array<TElement>(JsonSerializerOptions?, int?, int?, string?, string?)`


```csharp
public static OutputSpec<IReadOnlyList<TElement>> Array<TElement>(JsonSerializerOptions? serializerOptions = null, int? minItems = null, int? maxItems = null, string? name = null, string? description = null)
```


Array output whose element schema comes from `TElement`, with [FromType&lt;T&gt;(JsonSerializerOptions)](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_FromType__1_System_Text_Json_JsonSerializerOptions_),
deserialized to `TElement`. Maps to `Output.array`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TElement` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and deserialize the elements. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Smallest number of elements. |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) | Largest number of elements. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Name of the output, sent to the model. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Description of the output, sent to the model. |

**Returns:** `OutputSpec&lt;IReadOnlyList&lt;TElement&gt;&gt;`

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | `minItems` or `maxItems` is negative, or `minItems` is greater than `maxItems`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L904)

<a id="Vercel_AI_OutputSpec_Choice_"></a>
<a id="Vercel_AI_OutputSpec_Choice_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_String_"></a>

### `Choice(IReadOnlyList<string>, string?, string?)`


```csharp
public static OutputSpec<string> Choice(IReadOnlyList<string> options, string? name = null, string? description = null)
```


Choice output. The model answers with `{ "result": option }` and the output is the option. Maps to `Output.choice`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L967)

<a id="Vercel_AI_OutputSpec_CreateElementStreamTransform_"></a>
<a id="Vercel_AI_OutputSpec_CreateElementStreamTransform"></a>

### CreateElementStreamTransform()


```csharp
public virtual Func<EnrichedStreamPart, IEnumerable<JsonElement>>? CreateElementStreamTransform()
```


Creates a stateful function from a chunk to the elements that are new, or null for an output without elements. Maps to `createElementStreamTransform`.

**Returns:** [Func&lt;EnrichedStreamPart, IEnumerable&lt;JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1073)

<a id="Vercel_AI_OutputSpec_Json_"></a>
<a id="Vercel_AI_OutputSpec_Json_System_String_System_String_"></a>

### Json(string?, string?)


```csharp
public static OutputSpec<JsonElement> Json(string? name = null, string? description = null)
```


Unstructured JSON output. The output is the parsed JSON value. Maps to `Output.json`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;JsonElement&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L977)

<a id="Vercel_AI_OutputSpec_Object_"></a>
<a id="Vercel_AI_OutputSpec_Object_System_String_System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Text_Json_JsonElement__"></a>

### `Object(string, string?, string?, Func<JsonElement, JsonElement>?)`


```csharp
public static OutputSpec Object(string jsonSchema, string? name = null, string? description = null, Func<JsonElement, JsonElement>? transform = null)
```


JSON object output validated against a schema string.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `jsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `transform` | [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [OutputSpec](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L861)

<a id="Vercel_AI_OutputSpec_Object_System_Text_Json_JsonElement_System_String_System_String_System_Func_System_Text_Json_JsonElement_System_Text_Json_JsonElement__"></a>

### `Object(JsonElement, string?, string?, Func<JsonElement, JsonElement>?)`


```csharp
public static OutputSpec Object(JsonElement schema, string? name = null, string? description = null, Func<JsonElement, JsonElement>? transform = null)
```


JSON object output validated against `schema`. `transform` runs on the
validated value and its result is the output, like a schema that transforms its parsed value.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `schema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `transform` | [Func&lt;JsonElement, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [OutputSpec](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L850)

<a id="Vercel_AI_OutputSpec_Object__1_System_String_System_String_System_String_"></a>

### `Object<TOutput>(string, string?, string?)`


```csharp
public static OutputSpec<TOutput> Object<TOutput>(string jsonSchema, string? name = null, string? description = null)
```


JSON object output from a schema string, deserialized to `TOutput`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `jsonSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;TOutput&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L996)

<a id="Vercel_AI_OutputSpec_Object__1_System_Text_Json_JsonElement_System_String_System_String_"></a>

### `Object<TOutput>(JsonElement, string?, string?)`


```csharp
public static OutputSpec<TOutput> Object<TOutput>(JsonElement schema, string? name = null, string? description = null)
```


JSON object output deserialized to `TOutput`. Maps to `Output.object` with an
inferred output type.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `schema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `OutputSpec&lt;TOutput&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L986)

<a id="Vercel_AI_OutputSpec_Object__1_System_Text_Json_JsonSerializerOptions_System_String_System_String_"></a>

### `Object<TOutput>(JsonSerializerOptions?, string?, string?)`


```csharp
public static OutputSpec<TOutput> Object<TOutput>(JsonSerializerOptions? serializerOptions = null, string? name = null, string? description = null)
```


JSON object output whose schema comes from `TOutput`, with [FromType&lt;T&gt;(JsonSerializerOptions)](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_FromType__1_System_Text_Json_JsonSerializerOptions_),
deserialized to `TOutput`. Maps to `Output.object`.

**Type parameters**

| Name | Description |
| --- | --- |
| `TOutput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that shape the schema and deserialize the output. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Name of the output, sent to the model. |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Description of the output, sent to the model. |

**Returns:** `OutputSpec&lt;TOutput&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L881)

<a id="Vercel_AI_OutputSpec_ParseCompleteOutput_"></a>
<a id="Vercel_AI_OutputSpec_ParseCompleteOutput_System_String_"></a>

### ParseCompleteOutput(string?)


```csharp
public virtual JsonElement ParseCompleteOutput(string? text)
```


Parses the complete text into the output. Invalid JSON throws [JsonParseException](/api/Vercel.AI.ProviderUtils/JsonParseException/), a mismatch throws [TypeValidationException](/api/Vercel.AI.ProviderUtils/TypeValidationException/). Maps to `parseCompleteOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1053)

<a id="Vercel_AI_OutputSpec_ParsePartialOutput_"></a>
<a id="Vercel_AI_OutputSpec_ParsePartialOutput_System_String_"></a>

### ParsePartialOutput(string)


```csharp
public virtual JsonElement? ParsePartialOutput(string text)
```


Parses the text so far into a partial output. Null means undefined: there is no partial output yet. Maps to `parsePartialOutput`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L1059)

<a id="Vercel_AI_OutputSpec_Text_"></a>
<a id="Vercel_AI_OutputSpec_Text"></a>

### Text()


```csharp
public static OutputSpec<string> Text()
```


Plain text output. The output type is [string](https://learn.microsoft.com/dotnet/api/system.string). Maps to `Output.text`.

**Returns:** `OutputSpec&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L841)
