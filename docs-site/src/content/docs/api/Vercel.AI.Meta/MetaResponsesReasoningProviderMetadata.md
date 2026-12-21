---
title: "MetaResponsesReasoningProviderMetadata"
description: "Maps to MetaResponsesReasoningProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaResponsesReasoningProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaResponsesReasoningProviderMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaResponsesReasoningProviderMetadata
```


Maps to `MetaResponsesReasoningProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L24)

## Properties

<a id="Vercel_AI_Meta_MetaResponsesReasoningProviderMetadata_Meta_"></a>
<a id="Vercel_AI_Meta_MetaResponsesReasoningProviderMetadata_Meta"></a>

### Meta


```csharp
public ResponsesReasoningProviderMetadata Meta { get; init; }
```


The `meta` entry.

**Value:** [ResponsesReasoningProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesReasoningProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L27)

## Methods

<a id="Vercel_AI_Meta_MetaResponsesReasoningProviderMetadata_From_"></a>
<a id="Vercel_AI_Meta_MetaResponsesReasoningProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static MetaResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [MetaResponsesReasoningProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaResponsesProviderMetadata.cs#L30)
