---
title: "McpResourceTemplate"
description: "A resource template. Maps to ResourceTemplate."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpResourceTemplate"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpResourceTemplate"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpResourceTemplate
```


A resource template. Maps to `ResourceTemplate`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L81)

## Constructors

<a id="Vercel_AI_Mcp_McpResourceTemplate__ctor_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate__ctor_System_String_System_String_"></a>

### McpResourceTemplate(string, string)


```csharp
public McpResourceTemplate(string uriTemplate, string name)
```


Creates a resource template.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uriTemplate` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L84)

## Properties

<a id="Vercel_AI_Mcp_McpResourceTemplate_Description_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The description of the template.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L100)

<a id="Vercel_AI_Mcp_McpResourceTemplate_MimeType_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The MIME type of the matching resources.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L103)

<a id="Vercel_AI_Mcp_McpResourceTemplate_Name_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate_Name"></a>

### Name


```csharp
public string Name { get; }
```


The name of the template.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L94)

<a id="Vercel_AI_Mcp_McpResourceTemplate_Title_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The title of the template.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L97)

<a id="Vercel_AI_Mcp_McpResourceTemplate_UriTemplate_"></a>
<a id="Vercel_AI_Mcp_McpResourceTemplate_UriTemplate"></a>

### UriTemplate


```csharp
public string UriTemplate { get; }
```


The RFC 6570 URI template.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L91)
