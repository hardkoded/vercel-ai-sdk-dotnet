---
title: "FireworksLanguageModelOptions"
description: "Fireworks language model options. Assign it to ProviderOptions as it is. Maps to FireworksLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "FireworksLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions"></a>

Namespace: [Vercel.AI.Fireworks](/api/Vercel.AI.Fireworks/)


```csharp
public sealed class FireworksLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Fireworks language model options. Assign it to `ProviderOptions` as it is. Maps to `FireworksLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L54)

## Properties

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L57)

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


Routes requests with a shared prompt prefix to the same prompt cache.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L60)

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ReasoningHistory_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ReasoningHistory"></a>

### ReasoningHistory


```csharp
public FireworksReasoningHistory? ReasoningHistory { get; set; }
```


How earlier reasoning is kept.

**Value:** `FireworksReasoningHistory?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L69)

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public FireworksServiceTier? ServiceTier { get; set; }
```


Serving path.

**Value:** `FireworksServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L63)

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_Thinking_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_Thinking"></a>

### Thinking


```csharp
public FireworksThinkingOptions? Thinking { get; set; }
```


Thinking settings.

**Value:** [FireworksThinkingOptions](/api/Vercel.AI.Fireworks/FireworksThinkingOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L66)

## Methods

<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fireworks_FireworksLanguageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fireworks`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksLanguageModelOptions.cs#L72)
