---
title: "OpenAIVideoReadToolOptions"
description: "Options of VideoRead(OpenAIVideoReadToolOptions). Maps to OpenAIVideoReadArgs and the factory options of videoRead; named like the other *ToolOptions of this..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoReadToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoReadToolOptions
```


Options of [VideoRead(OpenAIVideoReadToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_VideoRead_Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_). Maps to `OpenAIVideoReadArgs` and the factory options of `videoRead`; named like the other `*ToolOptions` of this port, which also carry `execute`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L162)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute"></a>

### Execute


```csharp
public Func<OpenAIVideoReadInput, ToolExecutionOptions, Task<OpenAIVideoReadOutput>>? Execute { get; set; }
```


Fulfills the calls of client execution. Maps to `execute`.

**Value:** [Func&lt;OpenAIVideoReadInput, ToolExecutionOptions, Task&lt;OpenAIVideoReadOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L171)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_ExecuteStream_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<OpenAIVideoReadInput, ToolExecutionOptions, IAsyncEnumerable<OpenAIVideoReadOutput>>? ExecuteStream { get; set; }
```


Like [Execute](#Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute), but streams its outputs. `streamText` emits each one as a preliminary tool result, and the
last one is the final result. When it is set, it is used instead of [Execute](#Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute). Maps to an async-iterable
`execute`.

**Value:** [Func&lt;OpenAIVideoReadInput, ToolExecutionOptions, IAsyncEnumerable&lt;OpenAIVideoReadOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L182)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execution"></a>

### Execution


```csharp
public string? Execution { get; set; }
```


Where to read the video source. `server` (default): OpenAI reads an uploaded Files API video. `client`: the
model emits `metadata` and `read` calls that [Execute](#Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_Execute) fulfills locally.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L168)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L189)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<OpenAIVideoReadInput, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAIVideoReadToolOptions_NeedsApproval). Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [Func&lt;OpenAIVideoReadInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L192)
