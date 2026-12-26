---
title: "MetaResponsesProviderMetadata"
description: "Maps to MetaResponsesProviderMetadata: { meta: OpenResponsesProviderMetadata }."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaResponsesProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaResponsesProviderMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaResponsesProviderMetadata
```


Maps to `MetaResponsesProviderMetadata`: `{ meta: OpenResponsesProviderMetadata }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L12)

## Properties

<a id="Vercel_AI_Meta_MetaResponsesProviderMetadata_Meta_"></a>
<a id="Vercel_AI_Meta_MetaResponsesProviderMetadata_Meta"></a>

### Meta


```csharp
public OpenResponsesProviderMetadata Meta { get; init; }
```


The `meta` entry.

**Value:** [OpenResponsesProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L15)

## Methods

<a id="Vercel_AI_Meta_MetaResponsesProviderMetadata_From_"></a>
<a id="Vercel_AI_Meta_MetaResponsesProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static MetaResponsesProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a result's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MetaResponsesProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L18)
