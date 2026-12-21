---
title: "PerplexityDecisionModelOptions"
description: "Call-level options of Perplexity decision models. Assign it to ProviderOptions as it is. Maps to PerplexityDecisionModelOptions of perplexity-decision-model-..."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityDecisionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityDecisionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Call-level options of Perplexity decision models. Assign it to `ProviderOptions` as it is. Maps to
`PerplexityDecisionModelOptions` of `perplexity-decision-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityDecisionModelOptions.cs#L23)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_Entries_"></a>
<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityDecisionModelOptions.cs#L26)

<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_MaxStaleness_"></a>
<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_MaxStaleness"></a>

### MaxStaleness


```csharp
public long? MaxStaleness { get; set; }
```


The maximum age in seconds of a fetched page. It does not filter search results.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityDecisionModelOptions.cs#L32)

<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_Mode_"></a>
<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_Mode"></a>

### Mode


```csharp
public PerplexityDecisionMode? Mode { get; set; }
```


Searches the web before answering the questions.

**Value:** `PerplexityDecisionMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityDecisionModelOptions.cs#L29)

## Methods

<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Perplexity_PerplexityDecisionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `perplexity` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | [MaxStaleness](#Vercel_AI_Perplexity_PerplexityDecisionModelOptions_MaxStaleness) is negative. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityDecisionModelOptions.cs#L36)
