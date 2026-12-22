---
title: "ParallelDecisionModelOptions"
description: "Provider options of a Parallel decision model, under providerOptions.parallel. Maps to ParallelDecisionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ParallelDecisionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Parallel_ParallelDecisionModelOptions"></a>

Namespace: [Vercel.AI.Parallel](/api/Vercel.AI.Parallel/)


```csharp
public sealed class ParallelDecisionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a Parallel decision model, under `providerOptions.parallel`. Maps to `ParallelDecisionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Parallel/ParallelDecisionModelOptions.cs#L12)

## Properties

<a id="Vercel_AI_Parallel_ParallelDecisionModelOptions_Entries_"></a>
<a id="Vercel_AI_Parallel_ParallelDecisionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Parallel/ParallelDecisionModelOptions.cs#L15)

<a id="Vercel_AI_Parallel_ParallelDecisionModelOptions_IncludeExcerpts_"></a>
<a id="Vercel_AI_Parallel_ParallelDecisionModelOptions_IncludeExcerpts"></a>

### IncludeExcerpts


```csharp
public bool? IncludeExcerpts { get; init; }
```


Include evidence excerpts in citations. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Parallel/ParallelDecisionModelOptions.cs#L19)
