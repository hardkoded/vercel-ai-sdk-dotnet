---
title: "McpResource"
description: "A resource the server can read. Maps to Resource."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpResource"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpResource"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpResource
```


A resource the server can read. Maps to `Resource`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L11)

## Constructors

<a id="Vercel_AI_Mcp_McpResource__ctor_"></a>
<a id="Vercel_AI_Mcp_McpResource__ctor_System_String_System_String_"></a>

### McpResource(string, string)


```csharp
public McpResource(string uri, string name)
```


Creates a resource.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L14)

## Properties

<a id="Vercel_AI_Mcp_McpResource_Description_"></a>
<a id="Vercel_AI_Mcp_McpResource_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The description of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L30)

<a id="Vercel_AI_Mcp_McpResource_MimeType_"></a>
<a id="Vercel_AI_Mcp_McpResource_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The MIME type of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L33)

<a id="Vercel_AI_Mcp_McpResource_Name_"></a>
<a id="Vercel_AI_Mcp_McpResource_Name"></a>

### Name


```csharp
public string Name { get; }
```


The name of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L24)

<a id="Vercel_AI_Mcp_McpResource_Size_"></a>
<a id="Vercel_AI_Mcp_McpResource_Size"></a>

### Size


```csharp
public long? Size { get; set; }
```


The size of the resource in bytes.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L36)

<a id="Vercel_AI_Mcp_McpResource_Title_"></a>
<a id="Vercel_AI_Mcp_McpResource_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The title of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L27)

<a id="Vercel_AI_Mcp_McpResource_Uri_"></a>
<a id="Vercel_AI_Mcp_McpResource_Uri"></a>

### Uri


```csharp
public string Uri { get; }
```


The URI of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L21)
