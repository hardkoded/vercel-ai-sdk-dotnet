---
title: "McpListToolsResult"
description: "A page of tool definitions. Maps to ListToolsResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpListToolsResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpListToolsResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpListToolsResult
```


A page of tool definitions. Maps to `ListToolsResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L232)

## Constructors

<a id="Vercel_AI_Mcp_McpListToolsResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpListToolsResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpTool__System_String_"></a>

### `McpListToolsResult(IReadOnlyList<McpTool>, string?)`


```csharp
public McpListToolsResult(IReadOnlyList<McpTool> tools, string? nextCursor = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tools` | [IReadOnlyList&lt;McpTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `nextCursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L235)

## Properties

<a id="Vercel_AI_Mcp_McpListToolsResult_NextCursor_"></a>
<a id="Vercel_AI_Mcp_McpListToolsResult_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; }
```


The cursor of the next page, if any.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L245)

<a id="Vercel_AI_Mcp_McpListToolsResult_Tools_"></a>
<a id="Vercel_AI_Mcp_McpListToolsResult_Tools"></a>

### Tools


```csharp
public IReadOnlyList<McpTool> Tools { get; }
```


The tool definitions.

**Value:** [IReadOnlyList&lt;McpTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L242)

## Methods

<a id="Vercel_AI_Mcp_McpListToolsResult_FromJson_"></a>
<a id="Vercel_AI_Mcp_McpListToolsResult_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static McpListToolsResult FromJson(JsonElement result)
```


Parses and validates a `tools/list` result, or a cached copy of one from [ToJson()](#Vercel_AI_Mcp_McpListToolsResult_ToJson).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `result` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [McpListToolsResult](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L248)

<a id="Vercel_AI_Mcp_McpListToolsResult_ToJson_"></a>
<a id="Vercel_AI_Mcp_McpListToolsResult_ToJson"></a>

### ToJson()


```csharp
public string ToJson()
```


Serializes the definitions, so they can be cached and restored with [FromJson(JsonElement)](#Vercel_AI_Mcp_McpListToolsResult_FromJson_System_Text_Json_JsonElement_).

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L271)
