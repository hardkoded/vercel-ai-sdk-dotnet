---
title: "McpApps"
description: "Helpers for MCP Apps. Maps to mcp-apps.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpApps"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpApps"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class McpApps
```


Helpers for MCP Apps. Maps to `mcp-apps.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L534)

## Fields

<a id="Vercel_AI_Mcp_McpApps_ExtensionName"></a>

### ExtensionName


```csharp
public const string ExtensionName = "io.modelcontextprotocol/ui"
```


MCP capability extension name used by hosts that can render MCP Apps. Maps to `MCP_APP_EXTENSION_NAME`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L537)

<a id="Vercel_AI_Mcp_McpApps_LegacyResourceUriMetaKey"></a>

### LegacyResourceUriMetaKey


```csharp
public const string LegacyResourceUriMetaKey = "ui/resourceUri"
```


Deprecated flat metadata key for app resource URIs. Hosts still check it for compatibility with older MCP Apps servers.
Maps to `MCP_APP_LEGACY_RESOURCE_URI_META_KEY`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L546)

<a id="Vercel_AI_Mcp_McpApps_MimeType"></a>

### MimeType


```csharp
public const string MimeType = "text/html;profile=mcp-app"
```


MIME type for HTML resources that are meant to be rendered as MCP Apps. Maps to `MCP_APP_MIME_TYPE`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L540)

## Properties

<a id="Vercel_AI_Mcp_McpApps_ClientCapabilities_"></a>
<a id="Vercel_AI_Mcp_McpApps_ClientCapabilities"></a>

### ClientCapabilities


```csharp
public static McpClientCapabilities ClientCapabilities { get; }
```


Client capabilities to pass to [Capabilities](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_Capabilities) when the host supports MCP Apps. Maps to `mcpAppClientCapabilities`.

**Value:** [McpClientCapabilities](/api/Vercel.AI.Mcp/McpClientCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L549)

## Methods

<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceFromReadResult_"></a>
<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceFromReadResult_System_String_Vercel_AI_Mcp_McpReadResourceResult_"></a>

### GetMcpAppResourceFromReadResult(string, McpReadResourceResult)


```csharp
public static McpAppResource GetMcpAppResourceFromReadResult(string uri, McpReadResourceResult resource)
```


Extracts app HTML and rendering metadata from a `resources/read` result. Maps to `getMCPAppResourceFromReadResult`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `resource` | [McpReadResourceResult](/api/Vercel.AI.Mcp/McpReadResourceResult/) |  |

**Returns:** [McpAppResource](/api/Vercel.AI.Mcp/McpAppResource/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L719)

<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceUri_"></a>
<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceUri_Vercel_AI_Mcp_McpTool_"></a>

### GetMcpAppResourceUri(McpTool)


```csharp
public static string? GetMcpAppResourceUri(McpTool tool)
```


Returns the `ui://` app resource URI attached to a tool, if present. Maps to `getMCPAppResourceUri`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [McpTool](/api/Vercel.AI.Mcp/McpTool/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L657)

<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceUris_"></a>
<a id="Vercel_AI_Mcp_McpApps_GetMcpAppResourceUris_Vercel_AI_Mcp_McpListToolsResult_"></a>

### GetMcpAppResourceUris(McpListToolsResult)


```csharp
public static IReadOnlyList<string> GetMcpAppResourceUris(McpListToolsResult definitions)
```


Returns the unique MCP App resource URIs referenced by tool definitions. Maps to `getMCPAppResourceUris`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definitions` | [McpListToolsResult](/api/Vercel.AI.Mcp/McpListToolsResult/) |  |

**Returns:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L698)

<a id="Vercel_AI_Mcp_McpApps_GetMcpAppToolMeta_"></a>
<a id="Vercel_AI_Mcp_McpApps_GetMcpAppToolMeta_Vercel_AI_Mcp_McpTool_"></a>

### GetMcpAppToolMeta(McpTool)


```csharp
public static McpAppToolMeta? GetMcpAppToolMeta(McpTool tool)
```


Reads and validates MCP Apps metadata from a tool definition. Maps to `getMCPAppToolMeta`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [McpTool](/api/Vercel.AI.Mcp/McpTool/) |  |

**Returns:** [McpAppToolMeta](/api/Vercel.AI.Mcp/McpAppToolMeta/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L559)

<a id="Vercel_AI_Mcp_McpApps_IsMcpAppTool_"></a>
<a id="Vercel_AI_Mcp_McpApps_IsMcpAppTool_Vercel_AI_Mcp_McpTool_"></a>

### IsMcpAppTool(McpTool)


```csharp
public static bool IsMcpAppTool(McpTool tool)
```


Checks whether a tool has an MCP App resource attached. Maps to `isMCPAppTool`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tool` | [McpTool](/api/Vercel.AI.Mcp/McpTool/) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L661)

<a id="Vercel_AI_Mcp_McpApps_ReadMcpAppResourceAsync_"></a>
<a id="Vercel_AI_Mcp_McpApps_ReadMcpAppResourceAsync_Vercel_AI_Mcp_McpClient_System_String_System_Threading_CancellationToken_"></a>

### ReadMcpAppResourceAsync(McpClient, string, CancellationToken)


```csharp
public static Task<McpAppResource> ReadMcpAppResourceAsync(McpClient client, string uri, CancellationToken cancellationToken = default)
```


Reads a `ui://` resource from an MCP server and normalizes it for rendering. Maps to `readMCPAppResource`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `client` | [McpClient](/api/Vercel.AI.Mcp/McpClient/) |  |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;McpAppResource&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L769)

<a id="Vercel_AI_Mcp_McpApps_SplitMcpAppTools_"></a>
<a id="Vercel_AI_Mcp_McpApps_SplitMcpAppTools_Vercel_AI_Mcp_McpListToolsResult_"></a>

### SplitMcpAppTools(McpListToolsResult)


```csharp
public static (McpListToolsResult ModelVisible, McpListToolsResult AppVisible) SplitMcpAppTools(McpListToolsResult definitions)
```


Splits tool definitions into model-visible tools and app-visible tools. Maps to `splitMCPAppTools`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definitions` | [McpListToolsResult](/api/Vercel.AI.Mcp/McpListToolsResult/) |  |

**Returns:** `(McpListToolsResult ModelVisible, McpListToolsResult AppVisible)`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L664)
