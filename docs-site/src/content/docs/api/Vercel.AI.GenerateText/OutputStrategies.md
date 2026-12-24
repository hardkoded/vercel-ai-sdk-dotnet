---
title: "OutputStrategies"
description: "Array output schema wrapping. Maps to the array branch of getOutputStrategy."
editUrl: false
prev: false
next: false
sidebar:
  label: "OutputStrategies"
  hidden: true
---

<a id="Vercel_AI_GenerateText_OutputStrategies"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public static class OutputStrategies
```


Array output schema wrapping. Maps to the array branch of `getOutputStrategy`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ArrayOutputStrategy.cs#L11)

## Methods

<a id="Vercel_AI_GenerateText_OutputStrategies_WrapArrayOutputSchema_"></a>
<a id="Vercel_AI_GenerateText_OutputStrategies_WrapArrayOutputSchema_System_Text_Json_JsonElement_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a>

### WrapArrayOutputSchema(JsonElement, int?, int?)


```csharp
public static JsonElement WrapArrayOutputSchema(JsonElement elementSchema, int? minItems = null, int? maxItems = null)
```


Wraps an element schema in `{ elements: array }` and lifts root `definitions` or `$defs`
so root-relative references stay valid. A reference to another part of the element schema, such as
`#/properties/first`, is rewritten to the place the element schema moves to.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `elementSchema` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `minItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `maxItems` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/ArrayOutputStrategy.cs#L18)
