---
title: "PreparedTool"
description: "A tool after PrepareTools(IReadOnlyDictionary<string, PromptTool>, IReadOnlyList<string>, IReadOnlyDictionary<string, object>, ISandboxSession)."
editUrl: false
prev: false
next: false
sidebar:
  label: "PreparedTool"
  hidden: true
---

<a id="Vercel_AI_Prompt_PreparedTool"></a>

Namespace: [Vercel.AI.Prompt](/api/Vercel.AI.Prompt/)


```csharp
public sealed class PreparedTool
```


A tool after [PrepareTools(IReadOnlyDictionary&lt;string, PromptTool&gt;, IReadOnlyList&lt;string&gt;, IReadOnlyDictionary&lt;string, object&gt;, ISandboxSession)](/api/Vercel.AI.Prompt/PromptTools/#Vercel_AI_Prompt_PromptTools_PrepareTools_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Prompt_PromptTool__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Object__Vercel_AI_ProviderUtils_ISandboxSession_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L68)

## Constructors

<a id="Vercel_AI_Prompt_PreparedTool__ctor_"></a>
<a id="Vercel_AI_Prompt_PreparedTool__ctor_System_String_System_String_"></a>

### PreparedTool(string, string)


```csharp
public PreparedTool(string type, string name)
```


Creates a prepared tool.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L71)

## Properties

<a id="Vercel_AI_Prompt_PreparedTool_Args_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Args"></a>

### Args


```csharp
public JsonElement? Args { get; set; }
```


Provider tool arguments.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L105)

<a id="Vercel_AI_Prompt_PreparedTool_Description_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Resolved description.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L84)

<a id="Vercel_AI_Prompt_PreparedTool_Id_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


Provider tool id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L102)

<a id="Vercel_AI_Prompt_PreparedTool_InputExamples_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_InputExamples"></a>

### InputExamples


```csharp
public JsonElement? InputExamples { get; set; }
```


Input examples.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L99)

<a id="Vercel_AI_Prompt_PreparedTool_InputSchema_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_InputSchema"></a>

### InputSchema


```csharp
public JsonElement? InputSchema { get; set; }
```


Input schema for function tools.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L87)

<a id="Vercel_AI_Prompt_PreparedTool_Name_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Name"></a>

### Name


```csharp
public string Name { get; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L81)

<a id="Vercel_AI_Prompt_PreparedTool_ProviderOptions_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider options.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L93)

<a id="Vercel_AI_Prompt_PreparedTool_Strict_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Strict"></a>

### Strict


```csharp
public bool? Strict { get; set; }
```


Strict mode.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L90)

<a id="Vercel_AI_Prompt_PreparedTool_Type_"></a>
<a id="Vercel_AI_Prompt_PreparedTool_Type"></a>

### Type


```csharp
public string Type { get; }
```


`function` or `provider`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prompt/PrepareTools.cs#L78)
