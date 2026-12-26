---
title: "ResponsesSourceDocumentProviderMetadata"
description: "The openai entry of the provider metadata of a document source. Maps to ResponsesSourceDocumentProviderMetadata. The type is file_search, file_citation, cont..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesSourceDocumentProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesSourceDocumentProviderMetadata
```


The `openai` entry of the provider metadata of a document source. Maps to `ResponsesSourceDocumentProviderMetadata`.
The `type` is `file_search`, `file_citation`, `container_file_citation` or `file_path`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L413)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_ContainerId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_ContainerId"></a>

### ContainerId


```csharp
public string? ContainerId { get; init; }
```


The container id. Set for `container_file_citation`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L425)

<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_FileId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_FileId"></a>

### FileId


```csharp
public string FileId { get; init; }
```


The file id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L419)

<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_Index_"></a>
<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_Index"></a>

### Index


```csharp
public int? Index { get; init; }
```


The index. Set for `file_citation` and `file_path`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L422)

<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_Type_"></a>
<a id="Vercel_AI_OpenAI_ResponsesSourceDocumentProviderMetadata_Type"></a>

### Type


```csharp
public string Type { get; init; }
```


The kind of source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L416)
