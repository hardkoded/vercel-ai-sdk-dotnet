---
title: "OpenAIToolSearchToolOptions"
description: "Options of ToolSearch(OpenAIToolSearchToolOptions)."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIToolSearchToolOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIToolSearchToolOptions
```


Options of [ToolSearch(OpenAIToolSearchToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_ToolSearch_Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L429)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Description_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Description of the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L435)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute"></a>

### Execute


```csharp
public Func<OpenAIToolSearchInput, ToolExecutionOptions, Task<OpenAIToolSearchOutput>>? Execute { get; set; }
```


Looks up the tools of a client-executed search ([Execution](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution) is `client`). Maps to `execute`.

**Value:** [Func&lt;OpenAIToolSearchInput, ToolExecutionOptions, Task&lt;OpenAIToolSearchOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L441)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_ExecuteStream_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_ExecuteStream"></a>

### ExecuteStream


```csharp
public Func<OpenAIToolSearchInput, ToolExecutionOptions, IAsyncEnumerable<OpenAIToolSearchOutput>>? ExecuteStream { get; set; }
```


Like [Execute](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute), but streams its outputs. `streamText` emits each one as a preliminary tool result, and the
last one is the final result. When it is set, it is used instead of [Execute](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute). Maps to an async-iterable
`execute`.

**Value:** [Func&lt;OpenAIToolSearchInput, ToolExecutionOptions, IAsyncEnumerable&lt;OpenAIToolSearchOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L452)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution"></a>

### Execution


```csharp
public string? Execution { get; set; }
```


Where the search runs: `server` or `client`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L432)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L459)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<OpenAIToolSearchInput, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval). Maps to the function form of `needsApproval`. Deprecated upstream: set [ToolApproval](/api/Vercel.AI/GenerateTextOptions/#Vercel_AI_GenerateTextOptions_ToolApproval) instead.

**Value:** [Func&lt;OpenAIToolSearchInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L462)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Parameters_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Parameters"></a>

### Parameters


```csharp
public JsonObject? Parameters { get; set; }
```


JSON schema of the search arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L438)
