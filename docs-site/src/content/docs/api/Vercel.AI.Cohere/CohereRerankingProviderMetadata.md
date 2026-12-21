---
title: "CohereRerankingProviderMetadata"
description: "Typed view of providerMetadata.cohere of a rerank result (upstream CohereRerankingProviderMetadata)."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRerankingProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRerankingProviderMetadata"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereRerankingProviderMetadata
```


Typed view of `providerMetadata.cohere` of a rerank result (upstream `CohereRerankingProviderMetadata`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1038)

## Properties

<a id="Vercel_AI_Cohere_CohereRerankingProviderMetadata_RelevantSpans_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingProviderMetadata_RelevantSpans"></a>

### RelevantSpans


```csharp
public IReadOnlyList<CohereRelevantSpansEntry> RelevantSpans { get; init; }
```


Relevant spans per ranked document, in ranking order. Set only when the `relevantSpans` option is set.

**Value:** [IReadOnlyList&lt;CohereRelevantSpansEntry&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1041)

## Methods

<a id="Vercel_AI_Cohere_CohereRerankingProviderMetadata_From_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static CohereRerankingProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the Cohere entry of a rerank `providerMetadata`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [CohereRerankingProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereProvider.cs#L1046)
