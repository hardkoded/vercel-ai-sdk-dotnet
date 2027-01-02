---
title: "BatchContentPart"
description: "One content part inside a batch text result."
editUrl: false
prev: false
next: false
sidebar:
  label: "BatchContentPart"
  hidden: true
---

<a id="Vercel_AI_Operations_BatchContentPart"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class BatchContentPart
```


One content part inside a batch text result.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L360)

## Constructors

<a id="Vercel_AI_Operations_BatchContentPart__ctor_"></a>
<a id="Vercel_AI_Operations_BatchContentPart__ctor_System_String_"></a>

### BatchContentPart(string)


```csharp
public BatchContentPart(string type)
```


Creates a part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L363)

## Properties

<a id="Vercel_AI_Operations_BatchContentPart_ApprovalId_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_ApprovalId"></a>

### ApprovalId


```csharp
public string? ApprovalId { get; set; }
```


Approval id of a `tool-approval-request` part. Its [ToolCallId](#Vercel_AI_Operations_BatchContentPart_ToolCallId) must name a `tool-call`
part of the same result.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L381)

<a id="Vercel_AI_Operations_BatchContentPart_Citations_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Citations"></a>

### Citations


```csharp
public IReadOnlyList<Citation>? Citations { get; set; }
```


Citations of a text part.

**Value:** [IReadOnlyList&lt;Citation&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L411)

<a id="Vercel_AI_Operations_BatchContentPart_Dynamic_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Dynamic"></a>

### Dynamic


```csharp
public bool? Dynamic { get; set; }
```


True for a dynamic tool.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L393)

<a id="Vercel_AI_Operations_BatchContentPart_FileBytes_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_FileBytes"></a>

### FileBytes


```csharp
public byte[]? FileBytes { get; set; }
```


Downloaded file bytes.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L405)

<a id="Vercel_AI_Operations_BatchContentPart_FileUrl_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_FileUrl"></a>

### FileUrl


```csharp
public string? FileUrl { get; set; }
```


File URL before download.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L408)

<a id="Vercel_AI_Operations_BatchContentPart_Filename_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Filename"></a>

### Filename


```csharp
public string? Filename { get; set; }
```


File name of a `document` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L426)

<a id="Vercel_AI_Operations_BatchContentPart_IsError_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_IsError"></a>

### IsError


```csharp
public bool? IsError { get; set; }
```


True when a tool result is an error.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L396)

<a id="Vercel_AI_Operations_BatchContentPart_Kind_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Kind"></a>

### Kind


```csharp
public string? Kind { get; set; }
```


Kind of a `custom` part, such as `anthropic.fallback`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L429)

<a id="Vercel_AI_Operations_BatchContentPart_MediaType_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; set; }
```


File media type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L402)

<a id="Vercel_AI_Operations_BatchContentPart_Output_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Output"></a>

### Output


```csharp
public JsonElement? Output { get; set; }
```


Tool output.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L387)

<a id="Vercel_AI_Operations_BatchContentPart_ProviderExecuted_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_ProviderExecuted"></a>

### ProviderExecuted


```csharp
public bool? ProviderExecuted { get; set; }
```


True when the provider executed the tool.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L390)

<a id="Vercel_AI_Operations_BatchContentPart_ProviderMetadata_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_ProviderMetadata"></a>

### ProviderMetadata


```csharp
public JsonElement? ProviderMetadata { get; set; }
```


Provider metadata.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L399)

<a id="Vercel_AI_Operations_BatchContentPart_SourceId_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_SourceId"></a>

### SourceId


```csharp
public string? SourceId { get; set; }
```


Source id of a `source` part.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L414)

<a id="Vercel_AI_Operations_BatchContentPart_SourceType_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_SourceType"></a>

### SourceType


```csharp
public string? SourceType { get; set; }
```


`url` or `document` for a `source` part.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L417)

<a id="Vercel_AI_Operations_BatchContentPart_Text_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


Text, or the input of a `tool-call` part as JSON text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L372)

<a id="Vercel_AI_Operations_BatchContentPart_Title_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


Title of a `source` part.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L423)

<a id="Vercel_AI_Operations_BatchContentPart_ToolCallId_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_ToolCallId"></a>

### ToolCallId


```csharp
public string? ToolCallId { get; set; }
```


Tool call id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L375)

<a id="Vercel_AI_Operations_BatchContentPart_ToolName_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_ToolName"></a>

### ToolName


```csharp
public string? ToolName { get; set; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L384)

<a id="Vercel_AI_Operations_BatchContentPart_Type_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Type"></a>

### Type


```csharp
public string Type { get; }
```


Part type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L369)

<a id="Vercel_AI_Operations_BatchContentPart_Url_"></a>
<a id="Vercel_AI_Operations_BatchContentPart_Url"></a>

### Url


```csharp
public string? Url { get; set; }
```


URL of a `url` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Batch.cs#L420)
