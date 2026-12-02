---
title: "McpEventSignature"
description: "Standard Webhooks v1 signing of MCP event deliveries. Maps to mcp-event-signature.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSignature"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSignature"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class McpEventSignature
```


Standard Webhooks v1 signing of MCP event deliveries. Maps to `mcp-event-signature.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventSignature.cs#L14)

## Methods

<a id="Vercel_AI_Mcp_McpEventSignature_CreateMcpEventSecret_"></a>
<a id="Vercel_AI_Mcp_McpEventSignature_CreateMcpEventSecret"></a>

### CreateMcpEventSecret()


```csharp
public static string CreateMcpEventSecret()
```


Creates a signing secret: `whsec_` and 32 random bytes in base64. Maps to `createMCPEventSecret`.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventSignature.cs#L29)

<a id="Vercel_AI_Mcp_McpEventSignature_DecodeMcpEventSecret_"></a>
<a id="Vercel_AI_Mcp_McpEventSignature_DecodeMcpEventSecret_System_String_"></a>

### DecodeMcpEventSecret(string)


```csharp
public static byte[] DecodeMcpEventSecret(string secret)
```


Decodes a signing secret into its 24 to 64 random bytes. Maps to `decodeMCPEventSecret`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `secret` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventSignature.cs#L38)

<a id="Vercel_AI_Mcp_McpEventSignature_VerifyMcpEventSignature_"></a>
<a id="Vercel_AI_Mcp_McpEventSignature_VerifyMcpEventSignature_System_Net_Http_Headers_HttpHeaders_System_Byte___System_String_System_Nullable_System_DateTimeOffset__"></a>

### VerifyMcpEventSignature(HttpHeaders, byte[], string, DateTimeOffset?)


```csharp
public static bool VerifyMcpEventSignature(HttpHeaders headers, byte[] body, string secret, DateTimeOffset? now = null)
```


Authenticates the exact body bytes of a delivery. Maps to `verifyMCPEventSignature`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `headers` | [HttpHeaders](https://learn.microsoft.com/dotnet/api/system.net.http.headers.httpheaders) |  |
| `body` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) |  |
| `secret` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `now` | [DateTimeOffset?](https://learn.microsoft.com/dotnet/api/system.datetimeoffset) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventSignature.cs#L65)
