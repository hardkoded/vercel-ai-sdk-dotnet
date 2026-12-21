---
title: "McpResourceContents"
description: "One entry of the contents of a resources/read result. Maps to the resource contents of ReadResourceResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpResourceContents"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpResourceContents"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpResourceContents
```


One entry of the `contents` of a `resources/read` result. Maps to the resource contents of `ReadResourceResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L452)

## Constructors

<a id="Vercel_AI_Mcp_McpResourceContents__ctor_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents__ctor_System_String_"></a>

### McpResourceContents(string)


```csharp
public McpResourceContents(string uri)
```


Creates resource contents.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L455)

## Properties

<a id="Vercel_AI_Mcp_McpResourceContents_Blob_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents_Blob"></a>

### Blob


```csharp
public string? Blob { get; set; }
```


The base64 data of a blob resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L470)

<a id="Vercel_AI_Mcp_McpResourceContents_Meta_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents_Meta"></a>

### Meta


```csharp
public IReadOnlyDictionary<string, JsonElement>? Meta { get; set; }
```


The `_meta` of the resource.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L473)

<a id="Vercel_AI_Mcp_McpResourceContents_MimeType_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The MIME type, if known.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L464)

<a id="Vercel_AI_Mcp_McpResourceContents_Text_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


The text of a text resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L467)

<a id="Vercel_AI_Mcp_McpResourceContents_Uri_"></a>
<a id="Vercel_AI_Mcp_McpResourceContents_Uri"></a>

### Uri


```csharp
public string Uri { get; }
```


The URI of the resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L461)
