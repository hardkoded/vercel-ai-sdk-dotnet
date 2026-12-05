---
title: "McpCompletionReference"
description: "A reference to a prompt or a resource template to complete. Maps to ref of CompleteRequestParams."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpCompletionReference"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpCompletionReference"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpCompletionReference
```


A reference to a prompt or a resource template to complete. Maps to `ref` of `CompleteRequestParams`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L358)

## Properties

<a id="Vercel_AI_Mcp_McpCompletionReference_Name_"></a>
<a id="Vercel_AI_Mcp_McpCompletionReference_Name"></a>

### Name


```csharp
public string? Name { get; }
```


The prompt name of a `ref/prompt` reference.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L371)

<a id="Vercel_AI_Mcp_McpCompletionReference_Type_"></a>
<a id="Vercel_AI_Mcp_McpCompletionReference_Type"></a>

### Type


```csharp
public string Type { get; }
```


The type: `ref/prompt` or `ref/resource`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L368)

<a id="Vercel_AI_Mcp_McpCompletionReference_Uri_"></a>
<a id="Vercel_AI_Mcp_McpCompletionReference_Uri"></a>

### Uri


```csharp
public string? Uri { get; }
```


The URI template of a `ref/resource` reference.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L374)

## Methods

<a id="Vercel_AI_Mcp_McpCompletionReference_Prompt_"></a>
<a id="Vercel_AI_Mcp_McpCompletionReference_Prompt_System_String_"></a>

### Prompt(string)


```csharp
public static McpCompletionReference Prompt(string name)
```


Creates a `ref/prompt` reference.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [McpCompletionReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L377)

<a id="Vercel_AI_Mcp_McpCompletionReference_Resource_"></a>
<a id="Vercel_AI_Mcp_McpCompletionReference_Resource_System_String_"></a>

### Resource(string)


```csharp
public static McpCompletionReference Resource(string uri)
```


Creates a `ref/resource` reference.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [McpCompletionReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L381)
