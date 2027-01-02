---
title: "JsonValues"
description: "Small JSON helpers shared by providers."
editUrl: false
prev: false
next: false
sidebar:
  label: "JsonValues"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_JsonValues"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public static class JsonValues
```


Small JSON helpers shared by providers.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L11)

## Properties

<a id="Vercel_AI_ProviderUtils_JsonValues_Options_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_Options"></a>

### Options


```csharp
public static JsonSerializerOptions Options { get; }
```


Serializer options used for provider bodies.

**Value:** [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L14)

## Methods

<a id="Vercel_AI_ProviderUtils_JsonValues_EmptyObject_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_EmptyObject"></a>

### EmptyObject()


```csharp
public static JsonElement EmptyObject()
```


An empty JSON object.

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L41)

<a id="Vercel_AI_ProviderUtils_JsonValues_ExtractErrorMessage_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_ExtractErrorMessage_System_String_System_Int32_"></a>

### ExtractErrorMessage(string?, int)


```csharp
public static string ExtractErrorMessage(string? body, int statusCode)
```


Best-effort error message from a provider JSON body.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `body` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L92)

<a id="Vercel_AI_ProviderUtils_JsonValues_GenerateId_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_GenerateId_System_String_"></a>

### GenerateId(string)


```csharp
public static string GenerateId(string prefix)
```


Creates a new id. Maps to `generateId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prefix` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L429)

<a id="Vercel_AI_ProviderUtils_JsonValues_GetInt_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_GetInt_System_Text_Json_JsonElement_System_String_"></a>

### GetInt(JsonElement, string)


```csharp
public static int? GetInt(JsonElement element, string name)
```


Reads an integer property, or null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L64)

<a id="Vercel_AI_ProviderUtils_JsonValues_GetNumber_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_GetNumber_System_Text_Json_JsonElement_System_String_"></a>

### GetNumber(JsonElement, string)


```csharp
public static double? GetNumber(JsonElement element, string name)
```


Reads a number property as `z.number()` accepts it, a fraction included, or null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L83)

<a id="Vercel_AI_ProviderUtils_JsonValues_GetString_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_GetString_System_Text_Json_JsonElement_System_String_"></a>

### GetString(JsonElement, string)


```csharp
public static string? GetString(JsonElement element, string name)
```


Reads a string property, or null.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L50)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonArray_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonArray_System_Object_"></a>

### IsJsonArray(object?)


```csharp
public static bool IsJsonArray(object? value)
```


True when `value` is a JSON array whose items are JSON values.
Maps to `isJSONArray`. An array is not a JSON object here, unlike the JavaScript guard, under which
`typeof []` is `object`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L266)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonArray_System_Text_Json_JsonElement_"></a>

### IsJsonArray(JsonElement)


```csharp
public static bool IsJsonArray(JsonElement value)
```


True when `value` is a JSON array. Maps to `isJSONArray`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L298)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonObject_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonObject_System_Object_"></a>

### IsJsonObject(object?)


```csharp
public static bool IsJsonObject(object? value)
```


True when `value` is a JSON object whose values are JSON values.
Maps to `isJSONObject`. Like the JavaScript guard, under which `typeof []` is `object`,
an empty array or an array whose items are all JSON values is accepted ([JsonArray](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonarray) and
[IEnumerable&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) of [object](https://learn.microsoft.com/dotnet/api/system.object)). A [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) is checked by kind, so
an array element is not an object.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L310)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonObject_System_Text_Json_JsonElement_"></a>

### IsJsonObject(JsonElement)


```csharp
public static bool IsJsonObject(JsonElement value)
```


True when `value` is a JSON object. Maps to `isJSONObject`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L372)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonValue_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonValue_System_Object_"></a>

### IsJsonValue(object?)


```csharp
public static bool IsJsonValue(object? value)
```


True when `value` is a JSON value: null, a string, a number, a boolean, an array of JSON
values, or an object whose values are JSON values. Maps to `isJSONValue`. A [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) is
a JSON value unless it is [Undefined](https://learn.microsoft.com/dotnet/api/system.text.json.jsonvaluekind#system-text-json-jsonvaluekind-undefined).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L177)

<a id="Vercel_AI_ProviderUtils_JsonValues_IsJsonValue_System_Text_Json_JsonElement_"></a>

### IsJsonValue(JsonElement)


```csharp
public static bool IsJsonValue(JsonElement value)
```


True when `value` is a JSON value. Maps to `isJSONValue`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L256)

<a id="Vercel_AI_ProviderUtils_JsonValues_ParseOrEmpty_"></a>
<a id="Vercel_AI_ProviderUtils_JsonValues_ParseOrEmpty_System_String_"></a>

### ParseOrEmpty(string?)


```csharp
public static JsonElement ParseOrEmpty(string? json)
```


Parses a JSON object or returns an empty object.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/JsonValues.cs#L27)
