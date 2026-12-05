---
title: "McpPromptArgument"
description: "An argument of a prompt. Maps to PromptArgument."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpPromptArgument"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpPromptArgument"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpPromptArgument
```


An argument of a prompt. Maps to `PromptArgument`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L148)

## Constructors

<a id="Vercel_AI_Mcp_McpPromptArgument__ctor_"></a>
<a id="Vercel_AI_Mcp_McpPromptArgument__ctor_System_String_"></a>

### McpPromptArgument(string)


```csharp
public McpPromptArgument(string name)
```


Creates a prompt argument.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L151)

## Properties

<a id="Vercel_AI_Mcp_McpPromptArgument_Description_"></a>
<a id="Vercel_AI_Mcp_McpPromptArgument_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The description of the argument.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L160)

<a id="Vercel_AI_Mcp_McpPromptArgument_Name_"></a>
<a id="Vercel_AI_Mcp_McpPromptArgument_Name"></a>

### Name


```csharp
public string Name { get; }
```


The name of the argument.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L157)

<a id="Vercel_AI_Mcp_McpPromptArgument_Required_"></a>
<a id="Vercel_AI_Mcp_McpPromptArgument_Required"></a>

### Required


```csharp
public bool? Required { get; set; }
```


Whether the argument is required.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L163)
