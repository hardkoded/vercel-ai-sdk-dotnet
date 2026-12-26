---
title: "MetaResponsesSourceDocumentProviderMetadata"
description: "Maps to MetaResponsesSourceDocumentProviderMetadata, which upstream deprecates: Meta does not emit document source provider metadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaResponsesSourceDocumentProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaResponsesSourceDocumentProviderMetadata
```


Maps to `MetaResponsesSourceDocumentProviderMetadata`, which upstream deprecates: Meta does not emit document
source provider metadata.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L56)

## Properties

<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_Meta_"></a>
<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_Meta"></a>

### Meta


```csharp
public ResponsesSourceDocumentProviderMetadata Meta { get; init; }
```


The `meta` entry.

**Value:** [ResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesSourceDocumentProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L59)

## Methods

<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_From_"></a>
<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static MetaResponsesSourceDocumentProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a source's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MetaResponsesSourceDocumentProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L62)
