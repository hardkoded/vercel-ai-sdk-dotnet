---
title: "MiniMaxCacheControlOptions"
description: "Cache options for M3.1 and later models system messages and text parts. Maps to MiniMaxCacheControlOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxCacheControlOptions"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public sealed class MiniMaxCacheControlOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Cache options for M3.1 and later models system messages and text parts. Maps to `MiniMaxCacheControlOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L128)

## Properties

<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_CacheControl_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_CacheControl"></a>

### CacheControl


```csharp
public bool CacheControl { get; set; }
```


Marks a stable prompt prefix for caching with `{ type: 'ephemeral' }`. A cache hit is not guaranteed.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L134)

<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_Entries_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L131)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxCacheControlOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options as provider options under `minimax`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxLanguageModelOptions.cs#L137)
