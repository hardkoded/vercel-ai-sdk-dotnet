---
title: "MetaResponsesSourceDocumentProviderMetadata"
description: "Maps to MetaResponsesSourceDocumentProviderMetadata."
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


Maps to `MetaResponsesSourceDocumentProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L50)

## Properties

<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_Meta_"></a>
<a id="Vercel_AI_Meta_MetaResponsesSourceDocumentProviderMetadata_Meta"></a>

### Meta


```csharp
public ResponsesSourceDocumentProviderMetadata Meta { get; init; }
```


The `meta` entry.

**Value:** [ResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesSourceDocumentProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L53)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L56)
