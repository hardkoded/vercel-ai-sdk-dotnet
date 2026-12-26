---
title: "McpAppFingerprint"
description: "SHA-256 fingerprint of an MCP app resource."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpAppFingerprint"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpAppFingerprint"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class McpAppFingerprint
```


SHA-256 fingerprint of an MCP app resource.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpProtocol.cs#L794)

## Methods

<a id="Vercel_AI_Mcp_McpAppFingerprint_DetectMcpAppResourceDrift_"></a>
<a id="Vercel_AI_Mcp_McpAppFingerprint_DetectMcpAppResourceDrift_System_String_System_String_"></a>

### DetectMcpAppResourceDrift(string, string)


```csharp
public static bool DetectMcpAppResourceDrift(string current, string baseline)
```


True when the current fingerprint differs from the baseline. Maps to `detectMCPAppResourceDrift`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `current` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseline` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpProtocol.cs#L825)

<a id="Vercel_AI_Mcp_McpAppFingerprint_FingerprintMcpAppResource_"></a>
<a id="Vercel_AI_Mcp_McpAppFingerprint_FingerprintMcpAppResource_Vercel_AI_Mcp_McpAppResource_"></a>

### FingerprintMcpAppResource(McpAppResource)


```csharp
public static string FingerprintMcpAppResource(McpAppResource resource)
```


Stable base64url SHA-256 digest over the `html`, `csp`, and `permissions` of an MCP App resource.
Capture a baseline on first load and compare later reads with [DetectMcpAppResourceDrift(string, string)](#Vercel_AI_Mcp_McpAppFingerprint_DetectMcpAppResourceDrift_System_String_System_String_).
Maps to `fingerprintMCPAppResource`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `resource` | [McpAppResource](/api/Vercel.AI.Mcp/McpAppResource/) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpProtocol.cs#L801)
