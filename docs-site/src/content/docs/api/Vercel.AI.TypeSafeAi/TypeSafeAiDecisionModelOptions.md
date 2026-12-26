---
title: "TypeSafeAiDecisionModelOptions"
description: "Provider options of a TypeSafe decision model, sent under providerOptions.typesafe. Assign it to ProviderOptions as it is. Maps to TypeSafeAiDecisionModelOpt..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TypeSafeAiDecisionModelOptions"
  hidden: true
---

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions"></a>

Namespace: [Vercel.AI.TypeSafeAi](/api/Vercel.AI.TypeSafeAi/)


```csharp
public sealed class TypeSafeAiDecisionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a TypeSafe decision model, sent under `providerOptions.typesafe`. Assign it to
`ProviderOptions` as it is. Maps to `TypeSafeAiDecisionModelOptions` of
`typesafe-ai-decision-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L17)

## Properties

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_Entries_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L20)

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_LongContext_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_LongContext"></a>

### LongContext


```csharp
public bool? LongContext { get; set; }
```


Enables TypeSafe's experimental long context mode, raising both the per-request and per-question context limits
to 262k tokens. Long context is slower and less accurate than the default limits. Defaults to false.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L26)

## Methods

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiDecisionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `typesafe`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L29)
