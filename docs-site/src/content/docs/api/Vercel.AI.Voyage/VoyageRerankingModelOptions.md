---
title: "VoyageRerankingModelOptions"
description: "Voyage reranking options. Assign it to ProviderOptions as it is. Maps to VoyageRerankingModelOptions of voyage-reranking-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "VoyageRerankingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions"></a>

Namespace: [Vercel.AI.Voyage](/api/Vercel.AI.Voyage/)


```csharp
public sealed class VoyageRerankingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Voyage reranking options. Assign it to `ProviderOptions` as it is. Maps to `VoyageRerankingModelOptions` of
`voyage-reranking-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageRerankingModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_Entries_"></a>
<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageRerankingModelOptions.cs#L18)

<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_ReturnDocuments_"></a>
<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_ReturnDocuments"></a>

### ReturnDocuments


```csharp
public bool? ReturnDocuments { get; set; }
```


Whether the response includes the documents.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageRerankingModelOptions.cs#L22)

<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_Truncation_"></a>
<a id="Vercel_AI_Voyage_VoyageRerankingModelOptions_Truncation"></a>

### Truncation


```csharp
public bool? Truncation { get; set; }
```


Whether over-length inputs are truncated.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageRerankingModelOptions.cs#L25)
