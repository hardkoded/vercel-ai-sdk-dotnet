---
title: "McpPrompt"
description: "A prompt the server offers. Maps to Prompt."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpPrompt"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpPrompt"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpPrompt
```


A prompt the server offers. Maps to `Prompt`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L167)

## Constructors

<a id="Vercel_AI_Mcp_McpPrompt__ctor_"></a>
<a id="Vercel_AI_Mcp_McpPrompt__ctor_System_String_"></a>

### McpPrompt(string)


```csharp
public McpPrompt(string name)
```


Creates a prompt.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L170)

## Properties

<a id="Vercel_AI_Mcp_McpPrompt_Arguments_"></a>
<a id="Vercel_AI_Mcp_McpPrompt_Arguments"></a>

### Arguments


```csharp
public IReadOnlyList<McpPromptArgument>? Arguments { get; set; }
```


The arguments of the prompt.

**Value:** [IReadOnlyList&lt;McpPromptArgument&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L185)

<a id="Vercel_AI_Mcp_McpPrompt_Description_"></a>
<a id="Vercel_AI_Mcp_McpPrompt_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The description of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L182)

<a id="Vercel_AI_Mcp_McpPrompt_Name_"></a>
<a id="Vercel_AI_Mcp_McpPrompt_Name"></a>

### Name


```csharp
public string Name { get; }
```


The name of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L176)

<a id="Vercel_AI_Mcp_McpPrompt_Title_"></a>
<a id="Vercel_AI_Mcp_McpPrompt_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The title of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L179)
