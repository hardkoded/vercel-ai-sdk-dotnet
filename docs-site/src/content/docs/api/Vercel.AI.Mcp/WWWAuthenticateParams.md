---
title: "WWWAuthenticateParams"
description: "The parameters of a WWW-Authenticate: Bearer challenge that OAuth reads."
editUrl: false
prev: false
next: false
sidebar:
  label: "WWWAuthenticateParams"
  hidden: true
---

<a id="Vercel_AI_Mcp_WWWAuthenticateParams"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class WWWAuthenticateParams
```


The parameters of a `WWW-Authenticate: Bearer` challenge that OAuth reads.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L165)

## Properties

<a id="Vercel_AI_Mcp_WWWAuthenticateParams_ResourceMetadataUrl_"></a>
<a id="Vercel_AI_Mcp_WWWAuthenticateParams_ResourceMetadataUrl"></a>

### ResourceMetadataUrl


```csharp
public Uri? ResourceMetadataUrl { get; set; }
```


The `resource_metadata` URL.

**Value:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L168)

<a id="Vercel_AI_Mcp_WWWAuthenticateParams_Scope_"></a>
<a id="Vercel_AI_Mcp_WWWAuthenticateParams_Scope"></a>

### Scope


```csharp
public string? Scope { get; set; }
```


The `scope` value.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L171)
