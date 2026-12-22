---
title: "TogetherAIRerankingModelOptions"
description: "Together AI reranking options. Assign it to ProviderOptions as it is. Maps to TogetherAIRerankingModelOptions of togetherai-reranking-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIRerankingModelOptions"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIRerankingModelOptions"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIRerankingModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Together AI reranking options. Assign it to `ProviderOptions` as it is. Maps to
`TogetherAIRerankingModelOptions` of `togetherai-reranking-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIRerankingModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIRerankingModelOptions_Entries_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIRerankingModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIRerankingModelOptions.cs#L18)

<a id="Vercel_AI_TogetherAI_TogetherAIRerankingModelOptions_RankFields_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIRerankingModelOptions_RankFields"></a>

### RankFields


```csharp
public IReadOnlyList<string>? RankFields { get; set; }
```


Keys of a JSON document to rank by. All keys are used when not set.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIRerankingModelOptions.cs#L22)
