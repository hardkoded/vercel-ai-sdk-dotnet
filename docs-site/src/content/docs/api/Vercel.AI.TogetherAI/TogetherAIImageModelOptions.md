---
title: "TogetherAIImageModelOptions"
description: "Together AI image options. Assign it to ProviderOptions as it is. Maps to TogetherAIImageModelOptions of togetherai-image-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Together AI image options. Assign it to `ProviderOptions` as it is. Maps to `TogetherAIImageModelOptions` of
`togetherai-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Other keys, sent as they are. A typed property wins over a key of the same name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L18)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_DisableSafetyChecker_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_DisableSafetyChecker"></a>

### DisableSafetyChecker


```csharp
public bool? DisableSafetyChecker { get; set; }
```


Disables the safety checker. Maps to `disable_safety_checker`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L34)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Entries_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L21)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Guidance_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Guidance"></a>

### Guidance


```csharp
public double? Guidance { get; set; }
```


Guidance scale.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L28)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


What to avoid. Maps to `negative_prompt`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L31)

<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Steps_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageModelOptions_Steps"></a>

### Steps


```csharp
public double? Steps { get; set; }
```


Number of generation steps.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIImageModelOptions.cs#L25)
