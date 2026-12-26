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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L378)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Description_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Description of the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L384)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execute"></a>

### Execute


```csharp
public Func<OpenAIToolSearchInput, ToolExecutionOptions, Task<OpenAIToolSearchOutput>>? Execute { get; set; }
```


Looks up the tools of a client-executed search ([Execution](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution) is `client`). Maps to `execute`.

**Value:** [Func&lt;OpenAIToolSearchInput, ToolExecutionOptions, Task&lt;OpenAIToolSearchOutput&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L390)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Execution"></a>

### Execution


```csharp
public string? Execution { get; set; }
```


Where the search runs: `server` or `client`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L381)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval"></a>

### NeedsApproval


```csharp
public bool NeedsApproval { get; set; }
```


When true, a call needs approval before it runs. Maps to `needsApproval: true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L397)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApprovalFunction_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApprovalFunction"></a>

### NeedsApprovalFunction


```csharp
public Func<OpenAIToolSearchInput, ToolNeedsApprovalOptions, Task<bool>>? NeedsApprovalFunction { get; set; }
```


Decides for each call whether it needs approval. Used instead of [NeedsApproval](#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_NeedsApproval). Maps to the function form of `needsApproval`.

**Value:** [Func&lt;OpenAIToolSearchInput, ToolNeedsApprovalOptions, Task&lt;bool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L400)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Parameters_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Parameters"></a>

### Parameters


```csharp
public JsonObject? Parameters { get; set; }
```


JSON schema of the search arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAITools.cs#L387)
