---
title: "OpenAIComputerToolOptions"
description: "Options of Computer(OpenAIComputerToolOptions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIComputerToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIComputerToolOptions
```


Options of [Computer(OpenAIComputerToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_Computer_Vercel_AI_OpenAI_OpenAIComputerToolOptions_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L362)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_Execute"></a>

### Execute


```csharp
public Func<OpenAIComputerInput, ToolExecutionOptions, Task<OpenAIComputerOutput>>? Execute { get; set; }
```


Runs the actions of a call and returns a screenshot. Maps to `execute`.

**Value:** [Func&lt;OpenAIComputerInput, ToolExecutionOptions, Task&lt;OpenAIComputerOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L365)

<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_ExecuteStream_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<OpenAIComputerInput, ToolExecutionOptions, IAsyncEnumerable<OpenAIComputerOutput>>? ExecuteStream { get; set; }
```


Like [Execute](#Vercel_AI_OpenAI_OpenAIComputerToolOptions_Execute), but streams its outputs. `streamText` emits each one as a preliminary tool result, and the
last one is the final result. When it is set, it is used instead of [Execute](#Vercel_AI_OpenAI_OpenAIComputerToolOptions_Execute). Maps to an async-iterable
`execute`.

**Value:** [Func&lt;OpenAIComputerInput, ToolExecutionOptions, IAsyncEnumerable&lt;OpenAIComputerOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L376)

<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L383)

<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<OpenAIComputerInput, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAIComputerToolOptions_NeedsApproval). Maps to the function form of `needsApproval`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [Func&lt;OpenAIComputerInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L386)
