---
title: "CohereRerankingModelOptions"
description: "Cohere reranking options. Assign it to ProviderOptions as it is. Maps to CohereRerankingModelOptions of cohere-reranking-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereRerankingModelOptions"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereRerankingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cohere reranking options. Assign it to `ProviderOptions` as it is. Maps to `CohereRerankingModelOptions` of
`cohere-reranking-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L27)

## Properties

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_Entries_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L30)

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_MaxTokensPerDoc_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_MaxTokensPerDoc"></a>

### MaxTokensPerDoc


```csharp
public int? MaxTokensPerDoc { get; set; }
```


The maximum number of tokens of a document.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L33)

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_Priority_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_Priority"></a>

### Priority


```csharp
public int? Priority { get; set; }
```


Request priority. Lower values are handled first.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L36)

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_RelevantSpans_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_RelevantSpans"></a>

### RelevantSpans


```csharp
public CohereRelevantSpansOptions? RelevantSpans { get; set; }
```


Returns the most relevant spans of each document. An empty object uses the defaults.

**Value:** [CohereRelevantSpansOptions](/api/Vercel.AI.Cohere/CohereRelevantSpansOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L39)

## Methods

<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cohere_CohereRerankingModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `cohere`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereRerankingModelOptions.cs#L42)
