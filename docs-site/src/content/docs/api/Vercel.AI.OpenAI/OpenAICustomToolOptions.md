---
title: "OpenAICustomToolOptions"
description: "Options of CustomTool(OpenAICustomToolOptions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAICustomToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAICustomToolOptions
```


Options of [CustomTool(OpenAICustomToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_CustomTool_Vercel_AI_OpenAI_OpenAICustomToolOptions_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L394)

## Properties

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Async_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Async"></a>

### Async


```csharp
public bool? Async { get; set; }
```


Whether the model can continue generating after calling this tool without waiting for its result. Maps to `async`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L409)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Description_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Description of the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L400)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute"></a>

### Execute


```csharp
public Func<string, ToolExecutionOptions, Task<string>>? Execute { get; set; }
```


Runs a call with the raw string input and returns its output. Maps to `execute`.

**Value:** [Func&lt;string, ToolExecutionOptions, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L412)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_ExecuteStream_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<string, ToolExecutionOptions, IAsyncEnumerable<string>>? ExecuteStream { get; set; }
```


Like [Execute](#Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute), but streams its outputs. `streamText` emits each one as a preliminary tool result, and the
last one is the final result. When it is set, it is used instead of [Execute](#Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute). Maps to an async-iterable
`execute`.

**Value:** [Func&lt;string, ToolExecutionOptions, IAsyncEnumerable&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L419)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Format_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Format"></a>

### Format


```csharp
public OpenAIResponsesCustomToolFormat? Format { get; set; }
```


The format of the input: [Text()](/api/Vercel.AI.OpenAI/OpenAIResponsesCustomToolFormat/#Vercel_AI_OpenAI_OpenAIResponsesCustomToolFormat_Text) or
[Grammar(string, string)](/api/Vercel.AI.OpenAI/OpenAIResponsesCustomToolFormat/#Vercel_AI_OpenAI_OpenAIResponsesCustomToolFormat_Grammar_System_String_System_String_). Without it the input is unconstrained text. Maps to `format`.

**Value:** [OpenAIResponsesCustomToolFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesCustomToolFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L406)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Name_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L397)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L422)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<string, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval). Maps to the function form of `needsApproval`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [Func&lt;string, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L425)
