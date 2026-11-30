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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L24)
