---
title: "OAuthMetadata"
description: "OAuth 2.0 authorization server metadata (RFC 8414). Maps to OAuthMetadataSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthMetadata"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthMetadata"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OAuthMetadata : AuthorizationServerMetadata
```


OAuth 2.0 authorization server metadata (RFC 8414). Maps to `OAuthMetadataSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L423)

## Properties

<a id="Vercel_AI_Mcp_OAuthMetadata_TokenEndpointAuthSigningAlgValuesSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthMetadata_TokenEndpointAuthSigningAlgValuesSupported"></a>

### TokenEndpointAuthSigningAlgValuesSupported


```csharp
public IReadOnlyList<string>? TokenEndpointAuthSigningAlgValuesSupported { get; set; }
```


Signing algorithms for token endpoint client authentication.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L426)

## Methods

<a id="Vercel_AI_Mcp_OAuthMetadata_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthMetadata_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthMetadata FromJson(JsonElement element)
```


Reads OAuth authorization server metadata. Unknown properties are ignored.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L429)
