---
title: "OpenAIDecisionModelOptions"
description: "OpenAI decision options. Assign it to ProviderOptions as it is. Maps to OpenAIDecisionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIDecisionModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIDecisionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI decision options. Assign it to `ProviderOptions` as it is. Maps to `OpenAIDecisionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModelOptions.cs#L18)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


The key of the prompt cache.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModelOptions.cs#L24)

<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


An opaque end-user identifier for safety monitoring, up to 128 characters.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModelOptions.cs#L21)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIDecisionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | [SafetyIdentifier](#Vercel_AI_OpenAI_OpenAIDecisionModelOptions_SafetyIdentifier) is too long. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Decision/OpenAIDecisionModelOptions.cs#L28)
