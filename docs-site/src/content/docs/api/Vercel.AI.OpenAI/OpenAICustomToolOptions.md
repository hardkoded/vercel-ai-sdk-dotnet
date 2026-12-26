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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L350)

## Properties

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Async_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Async"></a>

### Async


```csharp
public bool? Async { get; set; }
```


Whether the model can continue generating after calling this tool without waiting for its result. Maps to `async`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L365)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Description_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Description of the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L356)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Execute"></a>

### Execute


```csharp
public Func<string, ToolExecutionOptions, Task<string>>? Execute { get; set; }
```


Runs a call with the raw string input and returns its output. Maps to `execute`.

**Value:** [Func&lt;string, ToolExecutionOptions, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L368)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_GrammarDefinition_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_GrammarDefinition"></a>

### GrammarDefinition


```csharp
public string? GrammarDefinition { get; set; }
```


Grammar definition, used with [GrammarSyntax](#Vercel_AI_OpenAI_OpenAICustomToolOptions_GrammarSyntax).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L362)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_GrammarSyntax_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_GrammarSyntax"></a>

### GrammarSyntax


```csharp
public string? GrammarSyntax { get; set; }
```


Grammar syntax of the input: `regex` or `lark`. Without it the input is unconstrained text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L359)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Name_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L353)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L371)

<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<string, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAICustomToolOptions_NeedsApproval). Maps to the function form of `needsApproval`.

**Value:** [Func&lt;string, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L374)
