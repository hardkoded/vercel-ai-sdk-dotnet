---
title: "McpTools"
description: "Creates tools from MCP tool definitions. Maps to create-mcp-tools.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpTools"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpTools"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class McpTools
```


Creates tools from MCP tool definitions. Maps to `create-mcp-tools.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/CreateMcpTools.cs#L12)

## Methods

<a id="Vercel_AI_Mcp_McpTools_CreateMcpTools_"></a>
<a id="Vercel_AI_Mcp_McpTools_CreateMcpTools_System_Collections_Generic_IEnumerable_Vercel_AI_Mcp_McpTool__"></a>

### `CreateMcpTools(IEnumerable<McpTool>)`


```csharp
public static IReadOnlyList<Tool> CreateMcpTools(IEnumerable<McpTool> definitions)
```


Creates dynamic tools without execute functions from tool definitions. Throws [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) when a tool
name is duplicated or a definition is invalid. Maps to `createMCPTools`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definitions` | [IEnumerable&lt;McpTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) |  |

**Returns:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/CreateMcpTools.cs#L39)

<a id="Vercel_AI_Mcp_McpTools_CreateMcpTools_System_Text_Json_JsonElement_"></a>

### CreateMcpTools(JsonElement)


```csharp
public static IReadOnlyList<Tool> CreateMcpTools(JsonElement definitions)
```


Validates MCP tool definitions and creates dynamic tools without execute functions. Use it when tool calls are
executed elsewhere, such as in a browser. Throws [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) when the definitions are invalid or a tool
name is duplicated. Maps to `createMCPTools`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definitions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) | The `tools` array of a `tools/list` result, as [ToJson()](/api/Vercel.AI.Mcp/McpListToolsResult/#Vercel_AI_Mcp_McpListToolsResult_ToJson) writes it. |

**Returns:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/CreateMcpTools.cs#L20)
