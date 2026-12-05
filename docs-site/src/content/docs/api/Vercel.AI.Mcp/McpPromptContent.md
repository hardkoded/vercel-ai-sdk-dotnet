---
title: "McpPromptContent"
description: "The content of a prompt message: text, image, audio, resource link or embedded resource. Maps to the content of PromptMessage."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpPromptContent"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpPromptContent"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpPromptContent
```


The content of a prompt message: text, image, audio, resource link or embedded resource. Maps to the content of `PromptMessage`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L246)

## Constructors

<a id="Vercel_AI_Mcp_McpPromptContent__ctor_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent__ctor_System_String_"></a>

### McpPromptContent(string)


```csharp
public McpPromptContent(string type)
```


Creates prompt content.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L249)

## Properties

<a id="Vercel_AI_Mcp_McpPromptContent_Data_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Data"></a>

### Data


```csharp
public string? Data { get; set; }
```


The base64 data of `image` or `audio` content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L261)

<a id="Vercel_AI_Mcp_McpPromptContent_MimeType_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The MIME type of the content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L264)

<a id="Vercel_AI_Mcp_McpPromptContent_Name_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


The name of `resource_link` content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L270)

<a id="Vercel_AI_Mcp_McpPromptContent_Resource_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Resource"></a>

### Resource


```csharp
public McpResourceContents? Resource { get; set; }
```


The embedded resource of `resource` content.

**Value:** [McpResourceContents](/api/Vercel.AI.Mcp/McpResourceContents/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L273)

<a id="Vercel_AI_Mcp_McpPromptContent_Text_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


The text of `text` content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L258)

<a id="Vercel_AI_Mcp_McpPromptContent_Type_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Type"></a>

### Type


```csharp
public string Type { get; }
```


The content type: `text`, `image`, `audio`, `resource_link` or `resource`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L255)

<a id="Vercel_AI_Mcp_McpPromptContent_Uri_"></a>
<a id="Vercel_AI_Mcp_McpPromptContent_Uri"></a>

### Uri


```csharp
public string? Uri { get; set; }
```


The URI of `resource_link` content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L267)
