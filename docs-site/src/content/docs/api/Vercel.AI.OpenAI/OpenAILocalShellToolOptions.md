---
title: "OpenAILocalShellToolOptions"
description: "Options of LocalShell(OpenAILocalShellToolOptions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILocalShellToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILocalShellToolOptions
```


Options of [LocalShell(OpenAILocalShellToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_LocalShell_Vercel_AI_OpenAI_OpenAILocalShellToolOptions_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L330)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_Execute"></a>

### Execute


```csharp
public Func<OpenAILocalShellInput, ToolExecutionOptions, Task<OpenAILocalShellOutput>>? Execute { get; set; }
```


Runs the command of a call and returns its output. Maps to `execute`.

**Value:** [Func&lt;OpenAILocalShellInput, ToolExecutionOptions, Task&lt;OpenAILocalShellOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L333)

<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_ExecuteStream_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<OpenAILocalShellInput, ToolExecutionOptions, IAsyncEnumerable<OpenAILocalShellOutput>>? ExecuteStream { get; set; }
```


Like [Execute](#Vercel_AI_OpenAI_OpenAILocalShellToolOptions_Execute), but streams its outputs. `streamText` emits each one as a preliminary tool result, and the
last one is the final result. When it is set, it is used instead of [Execute](#Vercel_AI_OpenAI_OpenAILocalShellToolOptions_Execute). Maps to an async-iterable
`execute`.

**Value:** [Func&lt;OpenAILocalShellInput, ToolExecutionOptions, IAsyncEnumerable&lt;OpenAILocalShellOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L344)

<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L351)

<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAILocalShellToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<OpenAILocalShellInput, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAILocalShellToolOptions_NeedsApproval). Maps to the function form of `needsApproval`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [Func&lt;OpenAILocalShellInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L354)
