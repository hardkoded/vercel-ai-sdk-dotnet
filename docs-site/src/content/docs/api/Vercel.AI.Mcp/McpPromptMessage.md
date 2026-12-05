---
title: "McpPromptMessage"
description: "A message of a prompt. Maps to PromptMessage."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpPromptMessage"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpPromptMessage"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpPromptMessage
```


A message of a prompt. Maps to `PromptMessage`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L305)

## Constructors

<a id="Vercel_AI_Mcp_McpPromptMessage__ctor_"></a>
<a id="Vercel_AI_Mcp_McpPromptMessage__ctor_System_String_Vercel_AI_Mcp_McpPromptContent_"></a>

### McpPromptMessage(string, McpPromptContent)


```csharp
public McpPromptMessage(string role, McpPromptContent content)
```


Creates a prompt message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `role` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `content` | [McpPromptContent](/api/Vercel.AI.Mcp/McpPromptContent/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L308)

## Properties

<a id="Vercel_AI_Mcp_McpPromptMessage_Content_"></a>
<a id="Vercel_AI_Mcp_McpPromptMessage_Content"></a>

### Content


```csharp
public McpPromptContent Content { get; }
```


The content of the message.

**Value:** [McpPromptContent](/api/Vercel.AI.Mcp/McpPromptContent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L318)

<a id="Vercel_AI_Mcp_McpPromptMessage_Role_"></a>
<a id="Vercel_AI_Mcp_McpPromptMessage_Role"></a>

### Role


```csharp
public string Role { get; }
```


The role: `user` or `assistant`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L315)
