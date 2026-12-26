---
title: "MetaResponsesTextProviderMetadata"
description: "Maps to MetaResponsesTextProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaResponsesTextProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaResponsesTextProviderMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaResponsesTextProviderMetadata
```


Maps to `MetaResponsesTextProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L39)

## Properties

<a id="Vercel_AI_Meta_MetaResponsesTextProviderMetadata_Meta_"></a>
<a id="Vercel_AI_Meta_MetaResponsesTextProviderMetadata_Meta"></a>

### Meta


```csharp
public OpenResponsesTextProviderMetadata Meta { get; init; }
```


The `meta` entry.

**Value:** [OpenResponsesTextProviderMetadata](/api/Vercel.AI.OpenResponses/OpenResponsesTextProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L42)

## Methods

<a id="Vercel_AI_Meta_MetaResponsesTextProviderMetadata_From_"></a>
<a id="Vercel_AI_Meta_MetaResponsesTextProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static MetaResponsesTextProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MetaResponsesTextProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L45)
