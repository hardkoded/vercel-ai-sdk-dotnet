---
title: "ToolInputExample"
description: "One example input of a tool. Maps to { input: JSONObject } in inputExamples."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolInputExample"
  hidden: true
---

<a id="Vercel_AI_ToolInputExample"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ToolInputExample
```


One example input of a tool. Maps to `{ input: JSONObject }` in `inputExamples`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L15)

## Constructors

<a id="Vercel_AI_ToolInputExample__ctor_"></a>
<a id="Vercel_AI_ToolInputExample__ctor_System_Text_Json_JsonElement_"></a>

### ToolInputExample(JsonElement)


```csharp
public ToolInputExample(JsonElement input)
```


Creates an example.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L18)

## Properties

<a id="Vercel_AI_ToolInputExample_Input_"></a>
<a id="Vercel_AI_ToolInputExample_Input"></a>

### Input


```csharp
public JsonElement Input { get; }
```


The example input, a JSON object.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L35)

## Methods

<a id="Vercel_AI_ToolInputExample_Create_"></a>
<a id="Vercel_AI_ToolInputExample_Create__1___0_System_Text_Json_JsonSerializerOptions_"></a>

### `Create<TInput>(TInput, JsonSerializerOptions?)`


```csharp
public static ToolInputExample Create<TInput>(TInput input, JsonSerializerOptions? serializerOptions = null)
```


Creates an example from a typed input.

**Type parameters**

| Name | Description |
| --- | --- |
| `TInput` |  |

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | `TInput` | The example input, which serializes to a JSON object. |
| `serializerOptions` | [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) | Options that serialize the input. Defaults to [TypeOptions](/api/Vercel.AI.ProviderUtils/JsonSchemas/#Vercel_AI_ProviderUtils_JsonSchemas_TypeOptions). |

**Returns:** [ToolInputExample](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L26)
